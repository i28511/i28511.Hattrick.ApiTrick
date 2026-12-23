using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.TransferSearch;
using i28511.Hattrick.ApiTrick.Files.TransferSearch.V1_1;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class TransferSearchTests
{
    private const string Sample = "transfersearch-1.1";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<TransferSearchParser, TransferSearchData>(Sample);

        data.ItemCount.Should().Be(4);
        data.PageSize.Should().Be(25);
        data.PageIndex.Should().Be(0);
        data.Results.Should().HaveCount(4);

        var first = data.Results[0];
        first.PlayerId.Should().Be(518563848);
        first.FirstName.Should().Be("至 (Itaru)");
        first.NickName.Should().BeNull();
        first.NativeCountryId.Should().Be(25);
        first.AskingPrice.Should().Be(0m);
        first.Deadline.Should().Be(new DateTime(2026, 12, 24, 2, 8, 34));
        first.HighestBid.Should().Be(0m);
        first.BidderTeam.Should().BeNull("the element is empty when nobody bid");
        first.Details!.Age.Should().Be(18);
        first.Details.AgeDays.Should().Be(20);
        first.Details.Salary.Should().Be(2500m);
        first.Details.Tsi.Should().Be(320);
        first.Details.Specialty.Should().Be(SpecialtyType.None);
        first.Details.Cards.Should().Be(0);
        first.Details.InjuryLevel.Should().BeNull("-1 means not injured");
        first.Details.SetPiecesSkill.Should().Be(6);
        first.Details.SellerTeam.Should().Be(new TransferSearchSellerTeam(32063, "Inter de Yokohama", 22));

        data.Results[1].BidderTeam.Should().Be(new TransferSearchTeam(3539910, "Santineta FC"));
        data.Results[1].HighestBid.Should().Be(10000m);
        data.Results[2].Details!.Cards.Should().BeNull("the element is missing for this player");
        data.Results[3].AskingPrice.Should().Be(10m);
        data.Results.Should().OnlyContain(r => r.Details!.SetPiecesSkill >= 5 && r.Details.SetPiecesSkill <= 8);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<TransferSearchParser, TransferSearchData>(Sample, "Details", "BidderTeam", "ItemCount", "Deadline");

        data.ItemCount.Should().BeNull();
        data.Results.Should().HaveCount(4).And.OnlyContain(r => r.Details == null && r.BidderTeam == null && r.Deadline == null);

        Samples.ParseWithout<TransferSearchParser, TransferSearchData>(Sample, "TransferResults").Results.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddTransferSearchFile());

        await sp.GetRequiredService<ITransferSearchProvider>().GetTransferSearchAsync(new GetTransferSearchRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            AgeMin = 17,
            AgeMax = 18,
            SkillType1 = SkillType.SetPieces,
            MinSkillValue1 = 5,
            MaxSkillValue1 = 8,
            NativeCountryId = 25
        });

        chpp.Last.Query.Should().Contain("file", "transfersearch").And.Contain("version", "1.1")
            .And.Contain("ageMin", "17").And.Contain("ageMax", "18")
            .And.Contain("skillType1", "3").And.Contain("minSkillValue1", "5").And.Contain("maxSkillValue1", "8")
            .And.Contain("nativeCountryId", "25")
            .And.NotContainKey("skillType2").And.NotContainKey("priceMax").And.NotContainKey("pageIndex");
    }

    [Fact]
    public async Task Provider_SendsExactQueryNames_ForAllCriteria()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddTransferSearchFile());

        await sp.GetRequiredService<ITransferSearchProvider>().GetTransferSearchAsync(new GetTransferSearchRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            AgeMin = 20,
            AgeDaysMin = 10,
            AgeMax = 21,
            AgeDaysMax = 100,
            SkillType1 = SkillType.Playmaking,
            MinSkillValue1 = 10,
            MaxSkillValue1 = 14,
            SkillType2 = SkillType.Passing,
            MinSkillValue2 = 6,
            MaxSkillValue2 = 9,
            SkillType3 = SkillType.Defending,
            MinSkillValue3 = 4,
            MaxSkillValue3 = 8,
            SkillType4 = SkillType.Stamina,
            MinSkillValue4 = 5,
            MaxSkillValue4 = 7,
            Specialty = SpecialtyType.Technical,
            NativeCountryId = 31,
            TsiMin = 1000,
            TsiMax = 50000,
            PriceMin = 100000m,
            PriceMax = 2500000m,
            PageSize = 50,
            PageIndex = 1
        });

        var expected = new Dictionary<string, string>
        {
            ["ageMin"] = "20", ["ageDaysMin"] = "10", ["ageMax"] = "21", ["ageDaysMax"] = "100",
            ["skillType1"] = "8", ["minSkillValue1"] = "10", ["maxSkillValue1"] = "14",
            ["skillType2"] = "7", ["minSkillValue2"] = "6", ["maxSkillValue2"] = "9",
            ["skillType3"] = "4", ["minSkillValue3"] = "4", ["maxSkillValue3"] = "8",
            ["skillType4"] = "2", ["minSkillValue4"] = "5", ["maxSkillValue4"] = "7",
            ["specialty"] = "1", ["nativeCountryId"] = "31",
            ["tsiMin"] = "1000", ["tsiMax"] = "50000", ["priceMin"] = "100000", ["priceMax"] = "2500000",
            ["pageSize"] = "50", ["pageIndex"] = "1"
        };

        var query = chpp.Last.Query.Where(p => !p.Key.StartsWith("oauth_", StringComparison.Ordinal)
                                               && p.Key is not ("file" or "version"))
            .ToDictionary(p => p.Key, p => p.Value);
        query.Should().Equal(expected);
    }
}
