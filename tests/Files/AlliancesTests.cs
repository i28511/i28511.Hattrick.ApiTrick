using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.Alliances;
using i28511.Hattrick.ApiTrick.Files.Alliances.V1_5;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class AlliancesTests
{
    private const string Sample = "alliances-1.5";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<AlliancesParser, AlliancesData>(Sample);

        data.UserSupporterTier.Should().Be("none");
        data.PageIndex.Should().Be(0);
        data.Pages.Should().Be(1);
        data.Alliances.Should().HaveCount(6);
        data.Alliances[0].AllianceId.Should().Be(120091);
        data.Alliances[0].AllianceName.Should().Be("Federação Máfia de Portugal");
        data.Alliances[0].AllianceDescription.Should().StartWith("Fundada em 7 de Julho de 2024.");
        data.Alliances[1].AllianceId.Should().Be(118726);
        data.Alliances[1].AllianceDescription.Should().BeNull();
        data.Alliances[5].AllianceId.Should().Be(1606);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<AlliancesParser, AlliancesData>(Sample, "PageIndex", "Pages", "AllianceName", "AllianceDescription");

        data.PageIndex.Should().BeNull();
        data.Pages.Should().BeNull();
        data.Alliances.Should().HaveCount(6).And.OnlyContain(a => a.AllianceName == null && a.AllianceDescription == null);

        Samples.ParseWithout<AlliancesParser, AlliancesData>(Sample, "Alliances").Alliances.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddAlliancesFile());

        var data = await sp.GetRequiredService<IAlliancesProvider>().GetAlliancesAsync(new GetAlliancesRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            SearchType = 1,
            SearchFor = "Portugal"
        });

        data.Alliances.Should().HaveCount(6);
        chpp.Last.Query.Should().Contain("file", "alliances").And.Contain("version", "1.5")
            .And.Contain("searchType", "1").And.Contain("searchFor", "Portugal");
        chpp.Last.Query.Should().NotContainKeys("searchLanguageID", "pageIndex");
    }
}
