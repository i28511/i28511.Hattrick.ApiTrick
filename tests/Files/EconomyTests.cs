using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.Economy;
using i28511.Hattrick.ApiTrick.Files.Economy.V1_4;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using i28511.Hattrick.ApiTrick.Enums;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class EconomyTests
{
    private const string Sample = "economy-1.4";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<EconomyParser, EconomyData>(Sample);

        data.TeamId.Should().Be(1000002);
        data.TeamName.Should().Be("Example FC");
        data.Cash.Should().Be(12121549m);
        data.ExpectedCash.Should().Be(14120994m);
        data.SponsorsPopularity.Should().Be(0);
        data.SupportersPopularity.Should().Be(SupportersPopularity.Satisfied);
        data.FanClubSize.Should().Be(2717);
        data.CurrentWeek.IncomeSpectators.Should().Be(4286230m);
        data.CurrentWeek.IncomeSponsorBonuses.Should().Be(250000m);
        data.CurrentWeek.IncomeSum.Should().Be(5776230m);
        data.CurrentWeek.CostsYouth.Should().Be(200000m);
        data.CurrentWeek.CostsSum.Should().Be(3776785m);
        data.CurrentWeek.WeeksTotal.Should().Be(1999445m);
        data.LastWeek.IncomeSoldPlayersCommission.Should().Be(440000m);
        data.LastWeek.IncomeTemporary.Should().Be(600m);
        data.LastWeek.IncomeSponsorBonuses.Should().BeNull();
        data.LastWeek.CostsPlayers.Should().Be(2557540m);
        data.LastWeek.WeeksTotal.Should().Be(-746488m);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<EconomyParser, EconomyData>(Sample, "SponsorsPopularity", "ExpectedWeeksTotal", "LastCostsSum", "Cash");

        data.SponsorsPopularity.Should().BeNull();
        data.Cash.Should().BeNull();
        data.CurrentWeek.WeeksTotal.Should().BeNull();
        data.LastWeek.CostsSum.Should().BeNull();
    }

    [Fact]
    public void UnavailablePopularity_IsNull()
    {
        var document = Samples.Load(Sample);
        foreach (var name in new[] { "SponsorsPopularity", "SupportersPopularity" })
        {
            var e = document.Descendants(name).Single();
            e.SetAttributeValue("Available", "False");
            e.Value = "";
        }

        var data = new EconomyParser().Parse(document);

        data.SponsorsPopularity.Should().BeNull();
        data.SupportersPopularity.Should().BeNull();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddEconomyFile());
        var provider = sp.GetRequiredService<IEconomyProvider>();

        await provider.GetEconomyAsync(new GetEconomyRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, TeamId = 1000002 });
        chpp.Last.Query.Should().Contain("file", "economy").And.Contain("version", "1.4").And.Contain("teamID", "1000002");

        await provider.GetEconomyAsync(new GetEconomyRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });
        chpp.Last.Query.Should().NotContainKey("teamID");
    }
}
