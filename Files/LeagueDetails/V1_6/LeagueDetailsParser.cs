using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.LeagueDetails.V1_6;

/// <summary>Parser for leaguedetails 1.6.</summary>
public sealed class LeagueDetailsParser : ChppParser<LeagueDetailsData>
{
    /// <inheritdoc/>
    public override string FileName => "leaguedetails";

    /// <inheritdoc/>
    public override string Version => "1.6";

    /// <inheritdoc/>
    protected override LeagueDetailsData Map(XElement root) => new()
    {
        LeagueId = root.OptLong("LeagueID"),
        LeagueName = root.OptStr("LeagueName"),
        LeagueLevel = root.OptInt("LeagueLevel"),
        MaxLevel = root.OptInt("MaxLevel"),
        LeagueLevelUnitId = root.Long("LeagueLevelUnitID"),
        LeagueLevelUnitName = root.OptStr("LeagueLevelUnitName"),
        CurrentMatchRound = root.OptInt("CurrentMatchRound"),
        Rank = root.OptInt("Rank"),
        Teams = root.Items("Team", MapTeam)
    };

    private static LeagueDetailsTeam MapTeam(XElement t) => new()
    {
        UserId = t.OptLong("UserId") ?? t.OptLong("UserID"),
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
    };
}
