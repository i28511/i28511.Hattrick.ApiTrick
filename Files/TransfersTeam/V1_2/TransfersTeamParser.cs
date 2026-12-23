using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.TransfersTeam.V1_2;

/// <summary>Parser for transfersteam 1.2.</summary>
public sealed class TransfersTeamParser : ChppParser<TransfersTeamData>
{
    /// <inheritdoc/>
    public override string FileName => "transfersteam";

    /// <inheritdoc/>
    public override string Version => "1.2";

    /// <inheritdoc/>
    protected override TransfersTeamData Map(XElement root)
    {
        var team = root.Child("Team");
        var stats = root.OptChild("Stats");
        var transfers = root.OptChild("Transfers");
        return new TransfersTeamData
        {
            Team = new TransfersTeamTeam(team.Long("TeamID"), team.OptStr("TeamName"), team.OptDate("ActivatedDate")),
            Stats = stats is null
                ? null
                : new TransfersTeamStats
                {
                    TotalSumOfBuys = stats.OptDecimal("TotalSumOfBuys"),
                    TotalSumOfSales = stats.OptDecimal("TotalSumOfSales"),
                    NumberOfBuys = stats.OptInt("NumberOfBuys"),
                    NumberOfSales = stats.OptInt("NumberOfSales")
                },
            PageIndex = transfers?.OptInt("PageIndex"),
            Pages = transfers?.OptInt("Pages"),
            StartDate = transfers?.OptDate("StartDate"),
            EndDate = transfers?.OptDate("EndDate"),
            Transfers = transfers?.Items("Transfer", MapTransfer) ?? []
        };
    }

    private static TransfersTeamTransfer MapTransfer(XElement t) => new()
    {
        TransferId = t.Long("TransferID"),
        Deadline = t.OptDate("Deadline"),
        TransferType = t.OptStr("TransferType"),
        Price = t.OptDecimal("Price"),
        Player = t.OptChild("Player") is { } p && p.OptLong("PlayerID") is { } playerId
            ? new TransfersTeamPlayer(playerId, p.OptStr("PlayerName"), p.OptInt("TSI"))
            : null,
        Buyer = Team(t.OptChild("Buyer"), "BuyerTeamID", "BuyerTeamName"),
        Seller = Team(t.OptChild("Seller"), "SellerTeamID", "SellerTeamName")
    };

    private static TransfersTeamOtherTeam? Team(XElement? element, string id, string name) =>
        element?.OptLong(id) is { } teamId ? new TransfersTeamOtherTeam(teamId, element.OptStr(name)) : null;
}
