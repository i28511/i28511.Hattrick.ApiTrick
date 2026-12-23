using System.Reflection;
using System.Text.RegularExpressions;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.MatchOrders;
using i28511.Hattrick.ApiTrick.Files.Players;
using i28511.Hattrick.ApiTrick.Files.TeamDetails;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Core;

/// <summary>The README only cites types and methods that exist, and its examples work.</summary>
public class ReadmeTests
{
    private static readonly string Readme = File.ReadAllText(FindReadme());

    private static readonly Type[] Types = typeof(HattrickApiClient).Assembly.GetExportedTypes();

    private static string FindReadme()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var path = Path.Combine(dir.FullName, "README.md");
            if (File.Exists(path) && File.Exists(Path.Combine(dir.FullName, "i28511.Hattrick.ApiTrick.csproj")))
            {
                return path;
            }
        }

        throw new FileNotFoundException("README.md of the library not found.");
    }

    [Fact]
    public void RegistrationMethods_Exist()
    {
        var methods = Types.SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Static)).Select(m => m.Name).ToHashSet();
        var cited = Regex.Matches(Readme, @"\b(Add\w+File|AddAllReadProviders|AddHattrickApiTrick)\(").Select(m => m.Groups[1].Value).Distinct().ToList();

        cited.Should().HaveCountGreaterThan(56);
        cited.Should().OnlyContain(name => methods.Contains(name));
    }

    [Fact]
    public void ProviderInterfacesAndWriteMethods_Exist()
    {
        var providers = Types.Where(t => t.IsInterface && t.Name.EndsWith("Provider")).ToDictionary(t => t.Name);

        foreach (Match row in Regex.Matches(Readme, @"`(I\w+Provider)\.(\w+Async)`"))
        {
            providers.Should().ContainKey(row.Groups[1].Value);
            providers[row.Groups[1].Value].GetMethod(row.Groups[2].Value).Should().NotBeNull(row.Value);
        }

        var asyncNames = providers.Values.SelectMany(t => t.GetMethods()).Select(m => m.Name).ToHashSet();
        Regex.Matches(Readme, @"`(\w+Async)`").Select(m => m.Groups[1].Value).Should().OnlyContain(n => asyncNames.Contains(n));
    }

    [Fact]
    public void CitedTypes_Exist()
    {
        var names = Types.Select(t => t.Name).ToHashSet();
        string[] cited =
        [
            "ChppWriteActions", "HattrickApiException", "InsufficientPermissionException", "MatchOrdersLineupInput",
            "SetMatchOrderRequest", "PredictRatingsRequest", "GetTeamDetailsRequest", "GetPlayersRequest", "HattrickApiOptions"
        ];
        foreach (var name in cited)
        {
            Readme.Should().Contain(name);
            names.Should().Contain(name);
        }
    }

    [Fact]
    public void CatalogTable_MatchesTheRegisteredVersions()
    {
        foreach (var (file, version) in Catalog.ReadFiles)
        {
            Readme.Should().Contain($"| {file} ({version}) |");
        }
    }

    [Fact]
    public async Task UsageExample_Works()
    {
        var chpp = new FakeChpp().RespondWithSample("teamdetails-4.0").RespondWithSample("players-2.8");
        using var serviceProvider = chpp.BuildServices(b => b.AddAllReadProviders());
        var token = (Token: TestToken.Token, TokenSecret: TestToken.Secret);

        // Same code as the README "Usage" section.
        var teams = serviceProvider.GetRequiredService<ITeamDetailsProvider>();
        var details = await teams.GetTeamDetailsAsync(new GetTeamDetailsRequest
        {
            AccessToken = token.Token,
            AccessTokenSecret = token.TokenSecret,
            IncludeFlags = true
        });

        var players = serviceProvider.GetRequiredService<IPlayersProvider>();
        var squad = await players.GetPlayersAsync(new GetPlayersRequest
        {
            AccessToken = token.Token,
            AccessTokenSecret = token.TokenSecret
        });

        details.Teams[0].TeamName.Should().Be("Example FC");
        squad.Should().NotBeNull();
    }

    [Fact]
    public async Task WriteExample_Works()
    {
        var chpp = new FakeChpp().RespondWithSample("matchorders-3.1-predictratings");
        using var serviceProvider = chpp.BuildServices(b => b.AddAllReadProviders());
        var token = (Token: TestToken.Token, TokenSecret: TestToken.Secret);
        long matchId = 773231013, keeperId = 1, rightBackId = 2, captainId = 2, setPiecesId = 1;

        // Same code as the README "Write actions" section (prediction part).
        var orders = serviceProvider.GetRequiredService<IMatchOrdersProvider>();
        var lineup = new MatchOrdersLineupInput
        {
            Positions = [new(keeperId), new(rightBackId)],
            CaptainPlayerId = captainId,
            SetPiecesPlayerId = setPiecesId,
            Tactic = 0
        };

        var prediction = await orders.PredictRatingsAsync(new PredictRatingsRequest
        {
            AccessToken = token.Token, AccessTokenSecret = token.TokenSecret, MatchId = matchId, Lineup = lineup
        });

        prediction.RatingMidfield.Should().Be(13);
        ChppWriteActions.SetMatchOrder.RequiredScope.Should().NotBeNull();
    }
}
