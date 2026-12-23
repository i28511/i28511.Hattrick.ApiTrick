using System.Net;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.TeamDetails;
using i28511.Hattrick.OAuth.Abstractions;
using i28511.Hattrick.OAuth.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests;

public class HattrickApiClientSigningTests
{
    private static ServiceProvider BuildServices() =>
        new ServiceCollection()
            .AddLogging()
            .AddHattrickApiTrick(o =>
            {
                o.ConsumerKey = "consumer_key";
                o.ConsumerSecret = "consumer_secret";
            })
            .AddTeamDetailsFile()
            .Services
            .BuildServiceProvider();

    [Fact]
    public void TeamDetailsRequest_UsesChppParameterNamesAndInvariantFormatting()
    {
        var request = new GetTeamDetailsRequest
        {
            AccessToken = "access_token",
            AccessTokenSecret = "access_secret",
            TeamId = 123,
            IncludeFlags = true
        };

        var parameters = HattrickApiClient.GetQueryParameters(request)
            .Where(p => p.Value is not null)
            .ToDictionary(p => p.Key, p => p.Value);

        parameters.Should().BeEquivalentTo(new Dictionary<string, string?>
        {
            ["teamID"] = "123",
            ["includeFlags"] = "true"
        });
    }

    [Fact]
    public void ApiClient_ProducesSignedChppRequest()
    {
        using var sp = BuildServices();
        var client = (HattrickApiClient)sp.GetRequiredService<IHattrickApiClient>();

        using var message = client.CreateSignedRequest(
            new GetTeamDetailsRequest
            {
                AccessToken = "access_token",
                AccessTokenSecret = "access_secret",
                TeamId = 123,
                IncludeFlags = true
            },
            version: "3.7");

        message.RequestUri!.GetLeftPart(UriPartial.Path).Should().Be("https://chpp.hattrick.org/chppxml.ashx");
        message.RequestUri.Query.Should().Contain("file=teamdetails")
            .And.Contain("version=3.7")
            .And.Contain("teamID=123")
            .And.Contain("includeFlags=true")
            .And.NotContain("userID");

        var header = message.Headers.Authorization!;
        header.Scheme.Should().Be("OAuth");
        header.Parameter.Should().Contain("oauth_consumer_key=\"consumer_key\"")
            .And.Contain("oauth_token=\"access_token\"")
            .And.Contain("oauth_signature=");
    }

    [Fact]
    public void ApiClient_SignatureIsTheOneTheOAuthPackageComputes()
    {
        using var sp = BuildServices();
        var client = (HattrickApiClient)sp.GetRequiredService<IHattrickApiClient>();
        var generator = sp.GetRequiredService<IOAuthSignatureGenerator>();

        using var message = client.CreateSignedRequest(
            new GetTeamDetailsRequest { AccessToken = "access_token", AccessTokenSecret = "access_secret", TeamId = 123 },
            version: "3.7");

        static Dictionary<string, string> Split(string text, string separator, char trim = ' ') =>
            text.Split(separator, StringSplitOptions.RemoveEmptyEntries)
                .Select(pair => pair.Split('=', 2))
                .ToDictionary(p => Uri.UnescapeDataString(p[0]), p => Uri.UnescapeDataString(p[1].Trim(trim)));

        var oauth = Split(message.Headers.Authorization!.Parameter!, ", ", '"');
        var all = Split(message.RequestUri!.Query.TrimStart('?'), "&");
        foreach (var (key, value) in oauth.Where(p => p.Key != "oauth_signature"))
        {
            all[key] = value;
        }

        var expected = generator.GenerateSignature(
            "GET", message.RequestUri.GetLeftPart(UriPartial.Path), all, "consumer_secret", "access_secret");

        oauth["oauth_signature"].Should().Be(expected);
    }

    [Fact]
    public void MissingConsumerSecret_FailsWithClearError()
    {
        using var sp = new ServiceCollection()
            .AddLogging()
            .AddHattrickApiTrick(o => o.ConsumerKey = "consumer_key")
            .Services
            .BuildServiceProvider();

        var act = () => sp.GetRequiredService<IChppRequestSigner>()
            .CreateRequest("teamdetails", new Dictionary<string, string?>(), new OAuthAccessToken("t", "s"));

        act.Should().Throw<OptionsValidationException>().WithMessage("*ConsumerSecret*");
    }
}
