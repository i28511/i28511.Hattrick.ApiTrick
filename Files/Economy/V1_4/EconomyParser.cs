using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.Economy.V1_4;

/// <summary>Parser for economy 1.4.</summary>
public sealed class EconomyParser : ChppParser<EconomyData>
{
    /// <inheritdoc/>
    public override string FileName => "economy";

    /// <inheritdoc/>
    public override string Version => "1.4";

    /// <inheritdoc/>
    protected override EconomyData Map(XElement root)
    {
        var team = root.Child("Team");
        return new EconomyData
        {
            TeamId = team.Long("TeamID"),
            TeamName = team.OptStr("TeamName"),
            Cash = team.OptDecimal("Cash"),
            ExpectedCash = team.OptDecimal("ExpectedCash"),
            SponsorsPopularity = team.OptChild("SponsorsPopularity").IsAvailable() ? team.OptInt("SponsorsPopularity") : null,
            SupportersPopularity = team.OptChild("SupportersPopularity").IsAvailable()
                ? team.OptEnum<SupportersPopularity>("SupportersPopularity")
                : null,
            FanClubSize = team.OptInt("FanClubSize"),
            CurrentWeek = Week(team, "", "ExpectedWeeksTotal"),
            LastWeek = Week(team, "Last", "LastWeeksTotal")
        };
    }

    private static EconomyWeek Week(XElement t, string p, string total) => new()
    {
        IncomeSpectators = t.OptDecimal(p + "IncomeSpectators"),
        IncomeSponsors = t.OptDecimal(p + "IncomeSponsors"),
        IncomeSponsorBonuses = t.OptDecimal(p + "IncomeSponsorBonuses"),
        IncomeFinancial = t.OptDecimal(p + "IncomeFinancial"),
        IncomeSoldPlayers = t.OptDecimal(p + "IncomeSoldPlayers"),
        IncomeSoldPlayersCommission = t.OptDecimal(p + "IncomeSoldPlayersCommission"),
        IncomeTemporary = t.OptDecimal(p + "IncomeTemporary"),
        IncomeSum = t.OptDecimal(p + "IncomeSum"),
        CostsArena = t.OptDecimal(p + "CostsArena"),
        CostsPlayers = t.OptDecimal(p + "CostsPlayers"),
        CostsFinancial = t.OptDecimal(p + "CostsFinancial"),
        CostsStaff = t.OptDecimal(p + "CostsStaff"),
        CostsBoughtPlayers = t.OptDecimal(p + "CostsBoughtPlayers"),
        CostsArenaBuilding = t.OptDecimal(p + "CostsArenaBuilding"),
        CostsTemporary = t.OptDecimal(p + "CostsTemporary"),
        CostsYouth = t.OptDecimal(p + "CostsYouth"),
        CostsSum = t.OptDecimal(p + "CostsSum"),
        WeeksTotal = t.OptDecimal(total)
    };
}
