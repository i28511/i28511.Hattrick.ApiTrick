using System.Net;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.Achievements;
using i28511.Hattrick.ApiTrick.Files.TeamDetails;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using i28511.Hattrick.ApiTrick.Versioning;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Core;

public class HattrickApiClientTests
{
    private static GetTeamDetailsRequest TeamDetails(string? version = null) =>
        new() { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, Version = version };

    [Fact]
    public async Task RegisteredFile_FirstRequestUsesLatestVersion_WithoutExtraSteps()
    {
        var chpp = new FakeChpp().RespondWithSample("teamdetails-4.0");
        using var sp = chpp.BuildServices(b => b.AddTeamDetailsFile());

        var data = await sp.GetRequiredService<ITeamDetailsProvider>().GetTeamDetailsAsync(TeamDetails());

        chpp.Last.Query["file"].Should().Be("teamdetails");
        chpp.Last.Query["version"].Should().Be("4.0");
        data.Teams.Should().NotBeEmpty();
    }

    [Fact]
    public void Registry_IsFilledFromDependencyInjection()
    {
        using var sp = new FakeChpp().BuildServices(b => b.AddTeamDetailsFile().AddAchievementsFile());
        var registry = sp.GetRequiredService<IVersionRegistry>();

        registry.ResolveVersion("teamdetails", null).Should().Be("4.0");
        registry.ResolveVersion("achievements", null).Should().Be("1.4");
    }

    [Fact]
    public async Task UnregisteredFile_FailsNamingTheFile()
    {
        var chpp = new FakeChpp();
        using var sp = chpp.BuildServices(b => b.AddAchievementsFile());
        var client = sp.GetRequiredService<IHattrickApiClient>();

        var act = () => client.ExecuteAsync<TeamDetailsData>(TeamDetails());

        (await act.Should().ThrowAsync<HattrickApiException>()).WithMessage("*teamdetails*");
        chpp.Requests.Should().BeEmpty();
    }

    [Fact]
    public async Task UnsupportedVersion_FailsListingVersions_AndSendsNothing()
    {
        var chpp = new FakeChpp();
        using var sp = chpp.BuildServices(b => b.AddTeamDetailsFile());

        var act = () => sp.GetRequiredService<ITeamDetailsProvider>().GetTeamDetailsAsync(TeamDetails("1.0"));

        (await act.Should().ThrowAsync<HattrickApiException>()).WithMessage("*1.0*Supported versions: 4.0*");
        chpp.Requests.Should().BeEmpty();
    }

    [Fact]
    public async Task Http401_ThrowsApiExceptionWithStatus_WithoutSecrets()
    {
        var chpp = new FakeChpp().RespondWith("<html>401</html>", HttpStatusCode.Unauthorized);
        using var sp = chpp.BuildServices(b => b.AddTeamDetailsFile());

        var act = () => sp.GetRequiredService<ITeamDetailsProvider>().GetTeamDetailsAsync(TeamDetails());

        var ex = (await act.Should().ThrowAsync<HattrickApiException>()).Which;
        ex.HttpStatus.Should().Be(HttpStatusCode.Unauthorized);
        ex.Message.Should().Contain("401").And.Contain("authentication")
            .And.NotContain(TestToken.Token).And.NotContain(TestToken.Secret).And.NotContain("oauth_signature");
    }

    [Fact]
    public async Task Http500_ThrowsApiExceptionWithStatus()
    {
        var chpp = new FakeChpp().RespondWith("oops", HttpStatusCode.InternalServerError);
        using var sp = chpp.BuildServices(b => b.AddTeamDetailsFile());

        var act = () => sp.GetRequiredService<ITeamDetailsProvider>().GetTeamDetailsAsync(TeamDetails());

        (await act.Should().ThrowAsync<HattrickApiException>()).Which.HttpStatus.Should().Be(HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task ChppError_ThrowsWithCodeMessageAndGuid()
    {
        var chpp = new FakeChpp().RespondWithError(51, "Match does not exist");
        using var sp = chpp.BuildServices(b => b.AddTeamDetailsFile());

        var act = () => sp.GetRequiredService<ITeamDetailsProvider>().GetTeamDetailsAsync(TeamDetails());

        var ex = (await act.Should().ThrowAsync<HattrickApiException>()).Which;
        ex.ErrorCode.Should().Be(51);
        ex.Error!.Message.Should().Be("Match does not exist");
        ex.Error.Guid.Should().NotBeNullOrEmpty();
        ex.Message.Should().Contain("51").And.Contain("Match does not exist");
    }

    [Fact]
    public async Task NotXml_ThrowsApiException()
    {
        var chpp = new FakeChpp().RespondWith("<html><body>maintenance");
        using var sp = chpp.BuildServices(b => b.AddTeamDetailsFile());

        var act = () => sp.GetRequiredService<ITeamDetailsProvider>().GetTeamDetailsAsync(TeamDetails());

        (await act.Should().ThrowAsync<HattrickApiException>()).WithMessage("*not valid XML*");
    }

    [Fact]
    public async Task Response_CarriesTheCommonHeader()
    {
        var chpp = new FakeChpp().RespondWithSample("teamdetails-4.0");
        using var sp = chpp.BuildServices(b => b.AddTeamDetailsFile());

        var response = await sp.GetRequiredService<IHattrickApiClient>().ExecuteAsync<TeamDetailsData>(TeamDetails());

        response.FileName.Should().Be("teamdetails.xml");
        response.Version.Should().Be("4.0");
        response.UserId.Should().Be(1000001);
        response.FetchedDate.Should().NotBeNull();
    }

    [Fact]
    public async Task Requests_DoNotStoreTokensOnDisk()
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".hattrick");
        var existedBefore = Directory.Exists(folder);
        var chpp = new FakeChpp().RespondWithSample("teamdetails-4.0").RespondWithSample("teamdetails-4.0");
        using var sp = chpp.BuildServices(b => b.AddTeamDetailsFile());
        var provider = sp.GetRequiredService<ITeamDetailsProvider>();

        await provider.GetTeamDetailsAsync(TeamDetails());
        await provider.GetTeamDetailsAsync(TeamDetails());

        Directory.Exists(folder).Should().Be(existedBefore);
        typeof(HattrickApiClient).Assembly.GetTypes().Should().NotContain(t => t.Name.Contains("TokenCache"));
    }

    [Fact]
    public void Options_OnlyHaveSettingsThatChangeBehaviour()
    {
        typeof(HattrickApiOptions).GetProperties().Select(p => p.Name).Should()
            .BeEquivalentTo("BaseUrl", "ConsumerKey", "ConsumerSecret", "RequestTimeout");

        using var sp = new ServiceCollection().AddLogging()
            .AddHattrickApiTrick(o => { o.ConsumerKey = "k"; o.ConsumerSecret = "s"; }).Services.BuildServiceProvider();
        var options = sp.GetRequiredService<IOptions<HattrickApiOptions>>().Value;
        options.BaseUrl.Should().Be("https://chpp.hattrick.org/chppxml.ashx");
        options.RequestTimeout.Should().Be(TimeSpan.FromSeconds(30));
    }

    [Fact]
    public void UserAgent_HasLibraryVersion()
    {
        ServiceCollectionExtensions.UserAgent.Should().MatchRegex(@"^i28511\.Hattrick\.ApiTrick/\d+\.\d+\.\d+");
    }

    [Theory]
    [InlineData("pt-PT")]
    [InlineData("de-DE")]
    public void Parameters_UseChppFormats_InAnyCulture(string culture)
    {
        var previous = Thread.CurrentThread.CurrentCulture;
        Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(culture);
        try
        {
            HattrickApiClient.FormatValue(new DateOnly(2026, 12, 23)).Should().Be("2026-12-23");
            HattrickApiClient.FormatValue(new DateTime(2026, 12, 23)).Should().Be("2026-12-23");
            HattrickApiClient.FormatValue(new DateTime(2026, 12, 23, 20, 5, 0)).Should().Be("2026-12-23 20:05:00");
            HattrickApiClient.FormatValue(12.5m).Should().Be("12.5");
            HattrickApiClient.FormatValue(true).Should().Be("true");
            HattrickApiClient.FormatValue(DayOfWeek.Friday).Should().Be("5");
        }
        finally
        {
            Thread.CurrentThread.CurrentCulture = previous;
        }
    }
}
