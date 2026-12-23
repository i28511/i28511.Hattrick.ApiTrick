using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.LeagueFixtures.V1_3;

/// <summary>Parser for leaguefixtures 1.3.</summary>
public sealed class LeagueFixturesParser : ChppParser<LeagueFixturesData>
{
    /// <inheritdoc/>
    public override string FileName => "leaguefixtures";

    /// <inheritdoc/>
    public override string Version => "1.3";

    /// <inheritdoc/>
    protected override LeagueFixturesData Map(XElement root) => new()
    {
        LeagueLevelUnitId = root.Long("LeagueLevelUnitID"),
        LeagueLevelUnitName = root.OptStr("LeagueLevelUnitName"),
        Season = root.OptInt("Season"),
        Matches = root.List("Matches", "Match", MapMatch)
    };

    private static LeagueFixturesMatch MapMatch(XElement m) => new()
    {
        MatchId = m.Long("MatchID"),
        MatchRound = m.OptInt("MatchRound"),
        Status = m.OptStr("Status"),
        HomeTeam = MapTeam(m.OptChild("HomeTeam"), "Home"),
        AwayTeam = MapTeam(m.OptChild("AwayTeam"), "Away"),
        MatchDate = m.OptDate("MatchDate"),
        HomeGoals = m.OptInt("HomeGoals"),
        AwayGoals = m.OptInt("AwayGoals")
    };

    private static LeagueFixturesTeam? MapTeam(XElement? t, string prefix) =>
        t is null ? null : new LeagueFixturesTeam(t.Long(prefix + "TeamID"), t.OptStr(prefix + "TeamName"));
}
