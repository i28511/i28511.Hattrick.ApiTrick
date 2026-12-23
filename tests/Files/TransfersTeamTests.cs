using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.TransfersTeam;
using i28511.Hattrick.ApiTrick.Files.TransfersTeam.V1_2;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class TransfersTeamTests
{
    private const string Sample = "transfersteam-1.2";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<TransfersTeamParser, TransfersTeamData>(Sample);

        data.Team.Should().Be(new TransfersTeamTeam(1000002, "Example FC", new DateTime(2020, 8, 31, 2, 39, 0)));
        data.Stats!.TotalSumOfBuys.Should().Be(411914180m);
        data.Stats.TotalSumOfSales.Should().Be(431277800m);
        data.Stats.NumberOfBuys.Should().Be(64);
        data.Stats.NumberOfSales.Should().Be(91);
        data.PageIndex.Should().Be(1);
        data.Pages.Should().Be(7);
        data.StartDate.Should().Be(new DateTime(2026, 1, 4, 23, 8, 0));
        data.EndDate.Should().Be(new DateTime(2026, 12, 7, 22, 43, 0));
        data.Transfers.Should().HaveCount(25);
        data.Transfers.Count(t => t.TransferType == "S").Should().Be(17);
        data.Transfers.Count(t => t.TransferType == "B").Should().Be(8);

        var first = data.Transfers[0];
        first.TransferId.Should().Be(390956001);
        first.Deadline.Should().Be(new DateTime(2026, 12, 7, 22, 43, 0));
        first.Price.Should().Be(1330000m);
        first.Player.Should().Be(new TransfersTeamPlayer(447401386, "Horia Pârâu", 4940));
        first.Buyer.Should().Be(new TransfersTeamOtherTeam(772217, "Eso a ti ..."));
        first.Seller!.TeamId.Should().Be(1000002);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<TransfersTeamParser, TransfersTeamData>(Sample, "Stats", "Player", "Buyer", "TransferType", "Pages");

        data.Stats.Should().BeNull();
        data.Pages.Should().BeNull();
        data.Transfers.Should().HaveCount(25).And.OnlyContain(t => t.Player == null && t.Buyer == null && t.TransferType == null && t.Seller != null);

        Samples.ParseWithout<TransfersTeamParser, TransfersTeamData>(Sample, "Transfers").Transfers.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddTransfersTeamFile());

        await sp.GetRequiredService<ITransfersTeamProvider>().GetTransfersTeamAsync(new GetTransfersTeamRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            PageIndex = 2
        });

        chpp.Last.Query.Should().Contain("file", "transfersteam").And.Contain("version", "1.2")
            .And.Contain("pageIndex", "2").And.NotContainKey("teamID");
    }
}
