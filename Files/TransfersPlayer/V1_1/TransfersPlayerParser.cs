using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.TransfersPlayer.V1_1;

/// <summary>Parser for transfersplayer 1.1.</summary>
public sealed class TransfersPlayerParser : ChppParser<TransfersPlayerData>
{
    /// <inheritdoc/>
    public override string FileName => "transfersplayer";

    /// <inheritdoc/>
    public override string Version => "1.1";

    /// <inheritdoc/>
    protected override TransfersPlayerData Map(XElement root)
    {
        var transfers = root.Child("Transfers");
        var player = transfers.Child("Player");
        return new TransfersPlayerData
        {
            StartDate = transfers.OptDate("StartDate"),
            EndDate = transfers.OptDate("EndDate"),
            Player = new TransfersPlayerPlayer(player.Long("PlayerID"), player.OptStr("PlayerName"), player.OptLong("TeamId")),
            Transfers = transfers.Items("Transfer", t => new TransfersPlayerTransfer
            {
                TransferId = t.Long("TransferID"),
                Deadline = t.OptDate("Deadline"),
                Buyer = Team(t.OptChild("Buyer"), "BuyerTeamID", "BuyerTeamName"),
                Seller = Team(t.OptChild("Seller"), "SellerTeamID", "SellerTeamName"),
                Price = t.OptDecimal("Price"),
                Tsi = t.OptInt("TSI")
            })
        };
    }

    private static TransfersPlayerTeam? Team(XElement? element, string id, string name) =>
        element?.OptLong(id) is { } teamId ? new TransfersPlayerTeam(teamId, element.OptStr(name)) : null;
}
