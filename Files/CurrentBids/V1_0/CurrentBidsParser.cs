using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.CurrentBids.V1_0;

/// <summary>Parser for currentbids 1.0.</summary>
public sealed class CurrentBidsParser : ChppParser<CurrentBidsData>
{
    /// <inheritdoc/>
    public override string FileName => "currentbids";

    /// <inheritdoc/>
    public override string Version => "1.0";

    /// <inheritdoc/>
    protected override CurrentBidsData Map(XElement root) => new()
    {
        TeamId = root.OptLong("TeamId"),
        Groups = root.Items("BidItems", g => new CurrentBidsGroup
        {
            TrackingTypeId = g.OptIntAttr("TrackingTypeID"),
            Items = g.Items("BidItem", b => new CurrentBidsItem
            {
                TransferId = b.Long("TransferId"),
                PlayerId = b.OptLong("PlayerId"),
                PlayerName = b.OptStr("PlayerName"),
                HighestBid = b.OptChild("HighestBid") is { HasElements: true } h
                    ? new CurrentBidsBid { Amount = h.OptDecimal("Amount"), TeamId = h.OptLong("TeamId"), TeamName = h.OptStr("TeamName") }
                    : null,
                Deadline = b.OptDate("Deadline")
            })
        })
    };
}
