using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.WorldCup.V1_1;

/// <summary>Parser for worldcup 1.1.</summary>
public sealed class WorldCupParser : ChppParser<WorldCupData>
{
    /// <inheritdoc/>
    public override string FileName => "worldcup";

    /// <inheritdoc/>
    public override string Version => "1.1";

    /// <inheritdoc/>
    protected override WorldCupData Map(XElement root) => new()
    {
        CupId = root.OptLong("CupID"),
        Season = root.OptInt("Season"),
        MatchRound = root.OptInt("MatchRound"),
        Scores = root.List("WorldCupScores", "Team", MapGroupTeam),
        Matches = root.List("Matches", "Match", MapMatch),
        Rounds = root.List("Rounds", "Round", r => new WorldCupRound(r.OptInt("MatchRound"), r.OptDate("StartDate")))
    };

    private static WorldCupGroupTeam MapGroupTeam(XElement t) => new()
    {
        TeamId = t.OptLong("TeamID"),
        TeamName = t.OptStr("TeamName"),
        CupSeriesUnitId = t.OptLong("CupSeriesUnitID"),
        CupSeriesUnitName = t.OptStr("CupSeriesUnitName"),
        Position = t.OptInt("Position") ?? t.OptInt("Place"),
        MatchesPlayed = t.OptInt("MatchesPlayed"),
        GoalsFor = t.OptInt("GoalsFor"),
        GoalsAgainst = t.OptInt("GoalsAgainst"),
        Points = t.OptInt("Points")
    };

    private static WorldCupMatch MapMatch(XElement m) => new()
    {
        MatchId = m.OptLong("MatchID"),
        MatchRound = m.OptInt("MatchRound"),
        CupSeriesUnitId = m.OptLong("CupSeriesUnitID"),
        CupSeriesUnitName = m.OptStr("CupSeriesUnitName"),
        HomeTeam = MapTeam(m.OptChild("HomeTeam"), "Home"),
        AwayTeam = MapTeam(m.OptChild("AwayTeam"), "Away"),
        MatchDate = m.OptDate("MatchDate"),
        HomeGoals = m.OptInt("HomeGoals"),
        AwayGoals = m.OptInt("AwayGoals")
    };

    private static WorldCupTeam? MapTeam(XElement? t, string prefix) =>
        t is null ? null : new WorldCupTeam(t.OptLong(prefix + "TeamID"), t.OptStr(prefix + "TeamName"));
}
