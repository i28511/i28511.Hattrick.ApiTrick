using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.YouthLeagueDetails.V1_1;

/// <summary>Parser for youthleaguedetails 1.1.</summary>
public sealed class YouthLeagueDetailsParser : ChppParser<YouthLeagueDetailsData>
{
    /// <inheritdoc/>
    public override string FileName => "youthleaguedetails";

    /// <inheritdoc/>
    public override string Version => "1.1";

    /// <inheritdoc/>
    protected override YouthLeagueDetailsData Map(XElement root) => new()
    {
        YouthLeagueId = root.Long("YouthLeagueID"),
        YouthLeagueName = root.OptStr("YouthLeagueName"),
        YouthLeagueType = root.OptInt("YouthLeagueType"),
        Season = root.OptInt("Season"),
        LastMatchRound = root.OptInt("LastMatchRound"),
        NrOfTeamsInLeague = root.OptInt("NrOfTeamsInLeague"),
        LeagueSystemId = root.OptInt("LeagueSystemID"),
        Teams = root.List("Teams", "Team", t => new YouthLeagueDetailsTeam
        {
            TeamId = t.Long("TeamID"),
            TeamName = t.OptStr("TeamName"),
            Position = t.OptInt("Position"),
            PositionChange = t.OptInt("PositionChange"),
            Matches = t.OptInt("Matches"),
            GoalsFor = t.OptInt("GoalsFor"),
            GoalsAgainst = t.OptInt("GoalsAgainst"),
            Points = t.OptInt("Points"),
            Won = t.OptInt("Won"),
            Draws = t.OptInt("Draws"),
            Lost = t.OptInt("Lost")
        })
    };
}
