using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.LadderDetails.V1_0;

/// <summary>Parser for ladderdetails 1.0.</summary>
public sealed class LadderDetailsParser : ChppParser<LadderDetailsData>
{
    /// <inheritdoc/>
    public override string FileName => "ladderdetails";

    /// <inheritdoc/>
    public override string Version => "1.0";

    /// <inheritdoc/>
    protected override LadderDetailsData Map(XElement root)
    {
        var ladder = root.Child("Ladder");
        return new LadderDetailsData
        {
            LadderId = ladder.Long("LadderId"),
            Name = ladder.OptStr("Name"),
            NumOfTeams = ladder.OptInt("NumOfTeams"),
            PageSize = ladder.OptInt("PageSize"),
            PageIndex = ladder.OptInt("PageIndex"),
            KingTeamId = ladder.OptLong("KingTeamId"),
            KingTeamName = ladder.OptStr("KingTeamName"),
            KingSince = ladder.OptDate("KingSince"),
            Teams = ladder.Items("Team", t => new LadderDetailsTeam
            {
                TeamId = t.Long("TeamId"),
                TeamName = t.OptStr("TeamName"),
                Position = t.OptInt("Position"),
                Wins = t.OptInt("Wins"),
                Lost = t.OptInt("Lost"),
                WinsInARow = t.OptInt("WinsInARow"),
                LostInARow = t.OptInt("LostInARow")
            })
        };
    }
}
