using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.TransferSearch.V1_1;

/// <summary>Parser for transfersearch 1.1.</summary>
public sealed class TransferSearchParser : ChppParser<TransferSearchData>
{
    /// <inheritdoc/>
    public override string FileName => "transfersearch";

    /// <inheritdoc/>
    public override string Version => "1.1";

    /// <inheritdoc/>
    protected override TransferSearchData Map(XElement root)
    {
        var search = root.Child("TransferSearch");
        return new TransferSearchData
        {
            ItemCount = search.OptInt("ItemCount"),
            PageSize = search.OptInt("PageSize"),
            PageIndex = search.OptInt("PageIndex"),
            Results = search.List("TransferResults", "TransferResult", MapResult)
        };
    }

    private static TransferSearchResult MapResult(XElement r) => new()
    {
        PlayerId = r.Long("PlayerId"),
        FirstName = r.OptStr("FirstName"),
        NickName = r.OptStr("NickName"),
        LastName = r.OptStr("LastName"),
        NativeCountryId = r.OptInt("NativeCountryID"),
        AskingPrice = r.OptDecimal("AskingPrice"),
        Deadline = r.OptDate("Deadline"),
        HighestBid = r.OptDecimal("HighestBid"),
        BidderTeam = r.OptChild("BidderTeam") is { } b && b.OptLong("TeamID") is { } bidderId
            ? new TransferSearchTeam(bidderId, b.OptStr("TeamName"))
            : null,
        Details = r.OptChild("Details") is { } d ? MapDetails(d) : null
    };

    private static TransferSearchDetails MapDetails(XElement d) => new()
    {
        Age = d.OptInt("Age"),
        AgeDays = d.OptInt("AgeDays"),
        Salary = d.OptDecimal("Salary"),
        Tsi = d.OptInt("TSI"),
        PlayerForm = d.OptInt("PlayerForm"),
        Experience = d.OptInt("Experience"),
        Leadership = d.OptInt("Leadership"),
        Specialty = d.OptEnum<SpecialtyType>("Specialty"),
        Cards = d.OptInt("Cards"),
        InjuryLevel = d.OptInt("InjuryLevel") is { } injury and >= 0 ? injury : null,
        StaminaSkill = d.OptInt("StaminaSkill"),
        KeeperSkill = d.OptInt("KeeperSkill"),
        PlaymakerSkill = d.OptInt("PlaymakerSkill"),
        ScorerSkill = d.OptInt("ScorerSkill"),
        PassingSkill = d.OptInt("PassingSkill"),
        WingerSkill = d.OptInt("WingerSkill"),
        DefenderSkill = d.OptInt("DefenderSkill"),
        SetPiecesSkill = d.OptInt("SetPiecesSkill"),
        SellerTeam = d.OptChild("SellerTeam") is { } s && s.OptLong("TeamID") is { } sellerId
            ? new TransferSearchSellerTeam(sellerId, s.OptStr("TeamName"), s.OptInt("LeagueId"))
            : null
    };
}
