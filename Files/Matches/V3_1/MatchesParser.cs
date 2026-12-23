using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.Matches.V3_1;

/// <summary>Parser for matches 3.1.</summary>
public sealed class MatchesParser : ChppParser<MatchesData>
{
    /// <inheritdoc/>
    public override string FileName => "matches";

    /// <inheritdoc/>
    public override string Version => "3.1";

    /// <inheritdoc/>
    protected override MatchesData Map(XElement root) => new()
    {
        IsYouth = root.OptBool("IsYouth"),
        Team = MapTeam(root.Child("Team"))
    };

    private static MatchesTeam MapTeam(XElement t) => new()
    {
        TeamId = t.Long("TeamID"),
        TeamName = t.OptStr("TeamName"),
        ShortTeamName = t.OptStr("ShortTeamName"),
        League = t.OptChild("League") is { } l && l.OptInt("LeagueID") is { } leagueId
            ? new MatchesLeague(leagueId, l.OptStr("LeagueName"))
            : null,
        LeagueLevelUnit = t.OptChild("LeagueLevelUnit") is { } u && u.OptLong("LeagueLevelUnitID") is { } unitId
            ? new MatchesLeagueLevelUnit(unitId, u.OptStr("LeagueLevelUnitName"), u.OptInt("LeagueLevel"))
            : null,
        Matches = t.List("MatchList", "Match", MapMatch)
    };

    private static MatchesMatch MapMatch(XElement m) => new()
    {
        MatchId = m.Long("MatchID"),
        HomeTeam = MapMatchTeam(m.Child("HomeTeam"), "Home"),
        AwayTeam = MapMatchTeam(m.Child("AwayTeam"), "Away"),
        MatchDate = m.OptDate("MatchDate"),
        SourceSystem = m.OptSourceSystem(),
        MatchType = m.OptEnum<MatchType>("MatchType"),
        MatchContextId = m.OptLong("MatchContextId"),
        CupLevel = m.OptNonZeroEnum<CupLevel>("CupLevel"),
        CupLevelIndex = m.OptNonZeroEnum<CupLevelIndex>("CupLevelIndex"),
        HomeGoals = m.OptInt("HomeGoals"),
        AwayGoals = m.OptInt("AwayGoals"),
        Status = ParseStatus(m.OptStr("Status")),
        StatusText = m.OptStr("Status"),
        HomeStatement = m.OptStr("HomeStatement"),
        AwayStatement = m.OptStr("AwayStatement"),
        FanMatchExpectation = m.OptInt("FanMatchExpectation"),
        OrdersGiven = m.OptBool("OrdersGiven")
    };

    private static MatchesMatchTeam MapMatchTeam(XElement t, string side) =>
        new(t.Long(side + "TeamID"), t.OptStr(side + "TeamName"), t.OptStr(side + "TeamNameShortName") ?? t.OptStr(side + "TeamShortName"));

    private static MatchStatus? ParseStatus(string? status) => status?.Trim().ToUpperInvariant() switch
    {
        "UPCOMING" => MatchStatus.NotStarted,
        "ONGOING" => MatchStatus.Ongoing,
        "FINISHED" => MatchStatus.Finished,
        _ => null
    };
}
