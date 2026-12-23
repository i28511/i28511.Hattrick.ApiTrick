using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.YouthLeagueFixtures.V1_0;

/// <summary>Parser for youthleaguefixtures 1.0.</summary>
public sealed class YouthLeagueFixturesParser : ChppParser<YouthLeagueFixturesData>
{
    /// <inheritdoc/>
    public override string FileName => "youthleaguefixtures";

    /// <inheritdoc/>
    public override string Version => "1.0";

    /// <inheritdoc/>
    protected override YouthLeagueFixturesData Map(XElement root) => new()
    {
        YouthLeagueId = root.Long("YouthLeagueID"),
        YouthLeagueName = root.OptStr("YouthLeagueName"),
        YouthLeagueType = root.OptInt("YouthLeagueType"),
        Season = root.OptInt("Season"),
        LastMatchRound = root.OptInt("LastMatchRound"),
        NrOfTeamsInLeague = root.OptInt("NrOfTeamsInLeague"),
        Matches = root.List("Matches", "Match", m => new YouthLeagueFixturesMatch
        {
            MatchId = m.Long("MatchID"),
            MatchRound = m.OptInt("MatchRound"),
            Status = m.OptStr("Status"),
            HomeTeamId = m.OptChild("HomeTeam")?.OptLong("HomeTeamID"),
            HomeTeamName = m.OptChild("HomeTeam")?.OptStr("HomeTeamName"),
            AwayTeamId = m.OptChild("AwayTeam")?.OptLong("AwayTeamID"),
            AwayTeamName = m.OptChild("AwayTeam")?.OptStr("AwayTeamName"),
            MatchDate = m.OptDate("MatchDate"),
            HomeGoals = m.OptInt("HomeGoals"),
            AwayGoals = m.OptInt("AwayGoals")
        })
    };
}
