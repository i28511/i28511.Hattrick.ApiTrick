using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.TeamDetails;
using i28511.Hattrick.ApiTrick.Files.YouthPlayerList;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Xunit.Abstractions;

namespace i28511.Hattrick.ApiTrick.Tests.Integration;

/// <summary>
/// Reads the youth players of each of the user's academies with <c>youthTeamID</c>, against the real CHPP server
/// (user secrets i28511-hattrick-oauth-tests). Skipped without them. Only reads.
/// </summary>
public class YouthPlayerListIntegrationTests(ITestOutputHelper output)
{
    [SkippableFact]
    public async Task YouthTeamId_ReadsTheGivenAcademy()
    {
        var config = new ConfigurationBuilder().AddUserSecrets<YouthPlayerListIntegrationTests>().Build();
        string? Secret(string name) => config["HattrickOAuth:" + name];
        Skip.If(new[] { "ConsumerKey", "ConsumerSecret", "AccessToken", "AccessTokenSecret" }.Any(n => string.IsNullOrWhiteSpace(Secret(n))),
            "CHPP credentials are not in the user secrets.");

        var services = new ServiceCollection().AddLogging();
        services.AddHattrickApiTrick(o =>
        {
            o.ConsumerKey = Secret("ConsumerKey")!;
            o.ConsumerSecret = Secret("ConsumerSecret")!;
        }).AddAllReadProviders();
        await using var sp = services.BuildServiceProvider();
        using var scope = sp.CreateScope();
        var token = Secret("AccessToken")!;
        var tokenSecret = Secret("AccessTokenSecret")!;

        var teams = await scope.ServiceProvider.GetRequiredService<ITeamDetailsProvider>()
            .GetTeamDetailsAsync(new GetTeamDetailsRequest { AccessToken = token, AccessTokenSecret = tokenSecret });
        var withAcademy = teams.Teams.Where(t => t.YouthTeamId is > 0).ToList();
        Skip.If(withAcademy.Count == 0, "None of the user's teams has a youth academy.");

        var youth = scope.ServiceProvider.GetRequiredService<IYouthPlayerListProvider>();
        var primary = await youth.GetYouthPlayerListAsync(new GetYouthPlayerListRequest
        {
            AccessToken = token, AccessTokenSecret = tokenSecret, ActionType = GetYouthPlayerListRequest.ListAction
        });
        var primaryIds = primary.Players.Select(p => p.YouthPlayerId).ToHashSet();

        foreach (var team in withAcademy)
        {
            var data = await youth.GetYouthPlayerListAsync(new GetYouthPlayerListRequest
            {
                AccessToken = token, AccessTokenSecret = tokenSecret, ActionType = GetYouthPlayerListRequest.ListAction,
                YouthTeamId = team.YouthTeamId
            });
            var ids = data.Players.Select(p => p.YouthPlayerId).ToHashSet();
            output.WriteLine($"youthTeamID {team.YouthTeamId} (primary: {team.IsPrimaryClub}): {ids.Count} players");

            if (team.IsPrimaryClub == true)
                ids.Should().BeEquivalentTo(primaryIds, "the primary club's academy is the default one");
            else if (ids.Count > 0)
                ids.Should().NotIntersectWith(primaryIds, "an extra club's academy has its own players");

            await Task.Delay(300);
        }

        if (withAcademy.All(t => t.IsPrimaryClub == true))
            output.WriteLine("No extra club with an academy: only the primary academy was checked.");
    }
}
