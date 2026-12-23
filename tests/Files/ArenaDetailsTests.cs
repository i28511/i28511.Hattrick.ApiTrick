using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.ArenaDetails;
using i28511.Hattrick.ApiTrick.Files.ArenaDetails.V1_7;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class ArenaDetailsTests
{
    private const string Sample = "arenadetails-1.7";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<ArenaDetailsParser, ArenaDetailsData>(Sample);

        data.ArenaId.Should().Be(1000003);
        data.ArenaName.Should().Be("Example Arena");
        data.ArenaImage.Should().Be("//res.hattrick.org/arenas/default/50000/custom-220-100.jpg");
        data.ArenaFallbackImage.Should().NotBeNull();
        data.Team.Should().Be(new ArenaDetailsRef(1000002, "Example FC"));
        data.League.Should().Be(new ArenaDetailsRef(25, "Portugal"));
        data.Region.Should().Be(new ArenaDetailsRef(666, "Açores"));
        var c = data.CurrentCapacity!;
        c.RebuiltDate.Should().Be(new DateTime(2025, 10, 28, 11, 10, 39));
        c.Terraces.Should().Be(32215);
        c.Basic.Should().Be(12905);
        c.Roof.Should().Be(7865);
        c.Vip.Should().Be(1345);
        c.Total.Should().Be(54330);
        c.ExpansionDate.Should().BeNull();
        data.ExpandedCapacity.Should().BeNull();
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<ArenaDetailsParser, ArenaDetailsData>(Sample, "Region", "RebuiltDate", "ExpandedCapacity", "ArenaImage");

        data.Region.Should().BeNull();
        data.ArenaImage.Should().BeNull();
        data.CurrentCapacity!.RebuiltDate.Should().BeNull();
        data.ExpandedCapacity.Should().BeNull();
    }

    [Fact]
    public void Parses_ExpansionUnderWay()
    {
        var document = Samples.Load(Sample);
        var expanded = document.Descendants("ExpandedCapacity").Single();
        expanded.SetAttributeValue("Available", "True");
        expanded.Add(
            new XElement("ExpansionDate", "2027-01-05 10:00:00"),
            new XElement("Terraces", "1000"),
            new XElement("Basic", "0"),
            new XElement("Roof", "500"),
            new XElement("VIP", "0"),
            new XElement("Total", "1500"));
        document.Descendants("RebuiltDate").Single().SetAttributeValue("Available", "False");

        var data = new ArenaDetailsParser().Parse(document);

        data.ExpandedCapacity!.ExpansionDate.Should().Be(new DateTime(2027, 1, 5, 10, 0, 0));
        data.ExpandedCapacity.Terraces.Should().Be(1000);
        data.ExpandedCapacity.Total.Should().Be(1500);
        data.CurrentCapacity!.RebuiltDate.Should().BeNull();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddArenaDetailsFile());
        var provider = sp.GetRequiredService<IArenaDetailsProvider>();

        await provider.GetArenaDetailsAsync(new GetArenaDetailsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, ArenaId = 1000003 });
        chpp.Last.Query.Should().Contain("file", "arenadetails").And.Contain("version", "1.7").And.Contain("arenaID", "1000003");

        await provider.GetArenaDetailsAsync(new GetArenaDetailsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });
        chpp.Last.Query.Should().Contain("file", "arenadetails").And.NotContainKey("arenaID");
    }
}
