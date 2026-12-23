using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.LadderList.V1_0;

/// <summary>Parser for ladderlist 1.0.</summary>
public sealed class LadderListParser : ChppParser<LadderListData>
{
    /// <inheritdoc/>
    public override string FileName => "ladderlist";

    /// <inheritdoc/>
    public override string Version => "1.0";

    /// <inheritdoc/>
    protected override LadderListData Map(XElement root) => new()
    {
        Ladders = root.List("Ladders", "Ladder", l => new LadderListLadder
        {
            LadderId = l.Long("LadderId"),
            Name = l.OptStr("Name"),
            Position = l.OptInt("Position"),
            NextMatchDate = l.OptDate("NextMatchDate"),
            Wins = l.OptInt("Wins"),
            Lost = l.OptInt("Lost")
        })
    };
}
