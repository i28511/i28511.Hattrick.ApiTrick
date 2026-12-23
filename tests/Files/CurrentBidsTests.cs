using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.CurrentBids;
using i28511.Hattrick.ApiTrick.Files.CurrentBids.V1_0;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class CurrentBidsTests
{
    private const string Sample = "currentbids-1.0";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<CurrentBidsParser, CurrentBidsData>(Sample);

        data.TeamId.Should().Be(1000002);
        data.Groups.Should().HaveCount(2);
        data.Groups.Select(g => g.TrackingTypeId).Should().Equal(3, 4);
        var first = data.Groups[0].Items.Should().ContainSingle().Subject;
        first.TransferId.Should().Be(391235524);
        first.PlayerId.Should().Be(486296696);
        first.PlayerName.Should().Be("Clemente Coelho");
        first.HighestBid.Should().BeNull();
        first.Deadline.Should().Be(new DateTime(2026, 12, 25, 21, 0, 0));
        var second = data.Groups[1].Items.Should().ContainSingle().Subject;
        second.PlayerName.Should().Be("Horia Pârâu");
        second.HighestBid!.Amount.Should().Be(1500000m);
        second.HighestBid.TeamId.Should().Be(301893);
        second.HighestBid.TeamName.Should().Be("SCRotbart Stammersdorf");
        second.Deadline.Should().Be(new DateTime(2026, 12, 23, 11, 50, 10));
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<CurrentBidsParser, CurrentBidsData>(Sample, "HighestBid", "Deadline", "PlayerName", "TeamId");

        data.TeamId.Should().BeNull();
        data.Groups.SelectMany(g => g.Items).Should().HaveCount(2)
            .And.OnlyContain(i => i.HighestBid == null && i.Deadline == null && i.PlayerName == null);
        Samples.ParseWithout<CurrentBidsParser, CurrentBidsData>(Sample, "BidItems").Groups.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddCurrentBidsFile());
        var provider = sp.GetRequiredService<ICurrentBidsProvider>();

        await provider.GetCurrentBidsAsync(new GetCurrentBidsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, TeamId = 1000002 });
        chpp.Last.Query.Should().Contain("file", "currentbids").And.Contain("version", "1.0").And.Contain("teamId", "1000002");

        await provider.GetCurrentBidsAsync(new GetCurrentBidsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });
        chpp.Last.Query.Should().Contain("file", "currentbids").And.NotContainKey("teamId");
    }
}
