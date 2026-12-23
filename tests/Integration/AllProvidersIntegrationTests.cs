using System.Reflection;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Xunit.Abstractions;

namespace i28511.Hattrick.ApiTrick.Tests.Integration;

/// <summary>
/// Calls every read provider against the real CHPP server with the access token in the user secrets
/// (i28511-hattrick-oauth-tests: HattrickOAuth:ConsumerKey, ConsumerSecret, AccessToken, AccessTokenSecret).
/// Skipped without them. Only reads: no write action is sent.
/// </summary>
public class AllProvidersIntegrationTests
{
    // Parameters of the files that need them (public game IDs); the others read the user's own data.
    private static readonly Dictionary<string, Dictionary<string, object>> Parameters = new()
    {
        ["playerdetails"] = new() { ["PlayerId"] = 475253790L },
        ["playerevents"] = new() { ["PlayerId"] = 475253790L },
        ["trainingevents"] = new() { ["PlayerId"] = 475253790L },
        ["transfersplayer"] = new() { ["PlayerId"] = 475253790L },
        ["transfersearch"] = new()
        {
            ["AgeMin"] = 17, ["AgeMax"] = 18, ["SkillType1"] = 3, ["MinSkillValue1"] = 5, ["MaxSkillValue1"] = 8,
            ["NativeCountryId"] = 25L
        },
        ["nationalplayers"] = new() { ["TeamId"] = 3038L },
        ["matchdetails"] = new() { ["MatchId"] = 776092189L, ["MatchEvents"] = true },
        ["matchlineup"] = new() { ["MatchId"] = 776092189L },
        ["leaguelevels"] = new() { ["LeagueId"] = 25L },
        ["worlddetails"] = new() { ["LeagueId"] = 25L, ["IncludeRegions"] = true },
        ["translations"] = new() { ["LanguageId"] = 11 },
        ["worldcup"] = new() { ["CupId"] = 137L, ["Season"] = 84 },
        ["nationalteamdetails"] = new() { ["TeamId"] = 3038L },
        ["search"] = new() { ["SearchType"] = 4, ["SearchString"] = "Porto", ["SearchLeagueId"] = 25L },
        ["alliances"] = new() { ["SearchType"] = 1, ["SearchFor"] = "Portugal" },
        ["alliancedetails"] = new() { ["AllianceId"] = 120091L },
        ["ladderdetails"] = new() { ["LadderId"] = 1258067L },
        ["tournamentdetails"] = new() { ["TournamentId"] = 3686738L },
        ["tournamentleaguetables"] = new() { ["TournamentId"] = 3686738L },
        ["tournamentfixtures"] = new() { ["TournamentId"] = 3686738L },
        ["cupmatches"] = new() { ["CupId"] = 663L },
        ["youthplayerdetails"] = new() { ["YouthPlayerId"] = 428140355L },
        ["hofplayers"] = new() { ["TeamId"] = 83901L },
    };

    private readonly ITestOutputHelper _output;

    public AllProvidersIntegrationTests(ITestOutputHelper output) => _output = output;

    [SkippableFact]
    public async Task EveryReadProvider_WorksAgainstTheRealServer()
    {
        var config = new ConfigurationBuilder().AddUserSecrets<AllProvidersIntegrationTests>().Build();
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

        var requestTypes = typeof(HattrickApiClient).Assembly.GetTypes()
            .Where(t => t is { IsAbstract: false, Name: var n } && n.StartsWith("Get") && n.EndsWith("Request") && typeof(HattrickRequest).IsAssignableFrom(t))
            .ToList();
        var failures = new List<string>();

        foreach (var (file, version) in Catalog.ReadFiles)
        {
            var requestType = requestTypes.Single(t => FileNameOf(t) == file);
            var folder = requestType.Name[3..^"Request".Length];
            var providerType = requestType.Assembly.GetType($"{requestType.Namespace}.I{folder}Provider")!;
            var method = providerType.GetMethod($"Get{folder}Async")!;
            var request = CreateRequest(requestType, Secret("AccessToken")!, Secret("AccessTokenSecret")!, Parameters.GetValueOrDefault(file));

            try
            {
                var task = (Task)method.Invoke(scope.ServiceProvider.GetRequiredService(providerType), [request, CancellationToken.None])!;
                await task;
                var data = task.GetType().GetProperty("Result")!.GetValue(task);
                data.Should().NotBeNull();
                _output.WriteLine($"ok   {file} {version}");
            }
            catch (Exception ex)
            {
                failures.Add($"{file} {version}: {ex.GetType().Name}: {ex.Message}");
                _output.WriteLine($"FAIL {file} {version}: {ex.Message}");
            }

            await Task.Delay(300);
        }

        failures.Should().BeEmpty();
    }

    private static string FileNameOf(Type type) =>
        (string)type.GetProperty("FileName", BindingFlags.Instance | BindingFlags.NonPublic)!
            .GetValue(System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(type))!;

    private static object CreateRequest(Type type, string token, string secret, Dictionary<string, object>? values)
    {
        var request = Activator.CreateInstance(type)!;
        type.GetProperty(nameof(HattrickRequest.AccessToken))!.SetValue(request, token);
        type.GetProperty(nameof(HattrickRequest.AccessTokenSecret))!.SetValue(request, secret);
        foreach (var (name, value) in values ?? [])
        {
            var property = type.GetProperty(name) ?? throw new InvalidOperationException($"{type.Name} has no {name}");
            var target = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
            property.SetValue(request, target.IsEnum ? Enum.ToObject(target, value) : Convert.ChangeType(value, target));
        }

        return request;
    }
}
