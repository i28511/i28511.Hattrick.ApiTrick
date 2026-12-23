using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.Live;
using i28511.Hattrick.ApiTrick.Files.Matches;
using i28511.Hattrick.ApiTrick.Files.MatchOrders;
using i28511.Hattrick.ApiTrick.Files.Training;
using i28511.Hattrick.OAuth.Abstractions;
using i28511.Hattrick.OAuth.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Integration;

/// <summary>
/// Write actions against the real CHPP server. They only run with <c>HATTRICK_ALLOW_WRITE=1</c> and the
/// credentials in the user secrets, and only use actions that change nothing in the end:
/// setTraining with the current values, addMatch followed by deleteMatch on the live list, and predictratings.
/// </summary>
public class WriteActionsIntegrationTests
{
    private static (ServiceProvider Services, string Token, string Secret) Setup()
    {
        Skip.IfNot(Environment.GetEnvironmentVariable("HATTRICK_ALLOW_WRITE") == "1",
            "Write actions against Hattrick run only with HATTRICK_ALLOW_WRITE=1.");

        var config = new ConfigurationBuilder().AddUserSecrets<WriteActionsIntegrationTests>().Build();
        string? Secret(string name) => config["HattrickOAuth:" + name];
        Skip.If(new[] { "ConsumerKey", "ConsumerSecret", "AccessToken", "AccessTokenSecret" }.Any(n => string.IsNullOrWhiteSpace(Secret(n))),
            "CHPP credentials are not in the user secrets.");

        var services = new ServiceCollection().AddLogging();
        services.AddHattrickApiTrick(o =>
        {
            o.ConsumerKey = Secret("ConsumerKey")!;
            o.ConsumerSecret = Secret("ConsumerSecret")!;
        }).AddAllReadProviders();
        return (services.BuildServiceProvider(), Secret("AccessToken")!, Secret("AccessTokenSecret")!);
    }

    [SkippableFact]
    public async Task SetTraining_WithTheCurrentValues_ChangesNothing()
    {
        var (sp, token, secret) = Setup();
        await using var _ = sp;
        using var scope = sp.CreateScope();

        var check = await scope.ServiceProvider.GetRequiredService<IOAuthService>()
            .CheckTokenAsync(new OAuthAccessToken(token, secret));
        Skip.IfNot(check.ExtendedPermissions.Contains(OAuthScope.SetTraining),
            "The access token has no set_training permission: run tools/ChppAuth start --scopes all.");

        var training = scope.ServiceProvider.GetRequiredService<ITrainingProvider>();
        var before = await training.GetTrainingAsync(new GetTrainingRequest { AccessToken = token, AccessTokenSecret = secret });

        TrainingData after;
        try
        {
            after = await training.SetTrainingAsync(new SetTrainingRequest
            {
                AccessToken = token,
                AccessTokenSecret = secret,
                TrainingType = before.TrainingType,
                TrainingLevel = before.TrainingLevel,
                StaminaTrainingPart = before.StaminaTrainingPart
            });
        }
        catch (HattrickApiException ex) when (ex.ErrorCode == 6)
        {
            // CHPP error 6: setTraining is reserved for Supporters, whatever the token's permissions.
            throw new SkipException("setTraining requires the user to be a Supporter (CHPP error 6).");
        }

        after.TrainingType.Should().Be(before.TrainingType);
        after.TrainingLevel.Should().Be(before.TrainingLevel);
        after.StaminaTrainingPart.Should().Be(before.StaminaTrainingPart);
    }

    [SkippableFact]
    public async Task LiveAddMatch_ThenDeleteMatch()
    {
        var (sp, token, secret) = Setup();
        await using var _ = sp;
        using var scope = sp.CreateScope();
        const long matchId = 776092189;

        var live = scope.ServiceProvider.GetRequiredService<ILiveProvider>();
        var added = await live.AddMatchAsync(new AddLiveMatchRequest { AccessToken = token, AccessTokenSecret = secret, MatchId = matchId });
        var removed = await live.DeleteMatchAsync(new DeleteLiveMatchRequest { AccessToken = token, AccessTokenSecret = secret, MatchId = matchId });

        added.Should().NotBeNull();
        removed.Should().NotBeNull();
    }

    [SkippableFact]
    public async Task PredictRatings_OfTheSavedOrders()
    {
        var (sp, token, secret) = Setup();
        await using var _ = sp;
        using var scope = sp.CreateScope();

        var matches = await scope.ServiceProvider.GetRequiredService<IMatchesProvider>()
            .GetMatchesAsync(new GetMatchesRequest { AccessToken = token, AccessTokenSecret = secret });
        var upcoming = matches.Team.Matches.FirstOrDefault(m => m.StatusText == "UPCOMING");
        Skip.If(upcoming is null, "The team has no upcoming match.");

        var prediction = await scope.ServiceProvider.GetRequiredService<IMatchOrdersProvider>()
            .PredictRatingsAsync(new PredictRatingsRequest { AccessToken = token, AccessTokenSecret = secret, MatchId = upcoming!.MatchId });

        prediction.MatchId.Should().Be(upcoming.MatchId);
    }
}
