using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;
using i28511.Hattrick.ApiTrick.Files.Matches;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.MatchesArchive.V1_6;

/// <summary>Parser for matchesarchive 1.6.</summary>
public sealed class MatchesArchiveParser : ChppParser<MatchesArchiveData>
{
    /// <inheritdoc/>
    public override string FileName => "matchesarchive";

    /// <inheritdoc/>
    public override string Version => "1.6";

    /// <inheritdoc/>
    protected override MatchesArchiveData Map(XElement root) => new()
    {
        IsYouth = root.OptBool("IsYouth"),
        Team = MapTeam(root.Child("Team"))
    };

    private static MatchesArchiveTeam MapTeam(XElement t) => new()
    {
        TeamId = t.Long("TeamID"),
        TeamName = t.OptStr("TeamName"),
        FirstMatchDate = t.OptDate("FirstMatchDate"),
        LastMatchDate = t.OptDate("LastMatchDate"),
        Matches = t.List("MatchList", "Match", MapMatch)
    };

    private static MatchesArchiveMatch MapMatch(XElement m) => new()
    {
        MatchId = m.Long("MatchID"),
        HomeTeam = MapMatchTeam(m.Child("HomeTeam"), "Home"),
        AwayTeam = MapMatchTeam(m.Child("AwayTeam"), "Away"),
        MatchDate = m.OptDate("MatchDate"),
        MatchType = m.OptEnum<MatchType>("MatchType"),
        MatchContextId = m.OptLong("MatchContextId"),
        SourceSystem = m.OptSourceSystem(),
        MatchRule = m.OptEnum<MatchRuleType>("MatchRuleId"),
        CupId = m.OptLong("CupId"),
        CupLevel = m.OptNonZeroEnum<CupLevel>("CupLevel"),
        CupLevelIndex = m.OptNonZeroEnum<CupLevelIndex>("CupLevelIndex"),
        HomeGoals = m.OptInt("HomeGoals"),
        AwayGoals = m.OptInt("AwayGoals")
    };

    private static MatchesArchiveMatchTeam MapMatchTeam(XElement t, string side) =>
        new(t.Long(side + "TeamID"), t.OptStr(side + "TeamName"));
}
