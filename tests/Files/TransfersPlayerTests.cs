using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.TransfersPlayer;
using i28511.Hattrick.ApiTrick.Files.TransfersPlayer.V1_1;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class TransfersPlayerTests
{
    private const string Sample = "transfersplayer-1.1";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<TransfersPlayerParser, TransfersPlayerData>(Sample);

        data.StartDate.Should().Be(new DateTime(2023, 3, 8, 11, 41, 0));
        data.EndDate.Should().Be(new DateTime(2023, 3, 8, 11, 41, 0));
        data.Player.Should().Be(new TransfersPlayerPlayer(475253790, "Zekai Lirik", 1000002));
        var transfer = data.Transfers.Should().ContainSingle().Subject;
        transfer.TransferId.Should().Be(362327299);
        transfer.Deadline.Should().Be(new DateTime(2023, 3, 8, 11, 41, 0));
        transfer.Buyer.Should().Be(new TransfersPlayerTeam(1000002, "Example FC"));
        transfer.Seller.Should().Be(new TransfersPlayerTeam(1963392, "Beşiktaş.FK"));
        transfer.Price.Should().Be(1500000m);
        transfer.Tsi.Should().Be(1540);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<TransfersPlayerParser, TransfersPlayerData>(Sample, "Buyer", "Seller", "TSI", "StartDate", "TeamId");

        data.StartDate.Should().BeNull();
        data.Player.TeamId.Should().BeNull();
        var transfer = data.Transfers.Single();
        transfer.Buyer.Should().BeNull();
        transfer.Seller.Should().BeNull();
        transfer.Tsi.Should().BeNull();

        Samples.ParseWithout<TransfersPlayerParser, TransfersPlayerData>(Sample, "Transfer").Transfers.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddTransfersPlayerFile());

        await sp.GetRequiredService<ITransfersPlayerProvider>().GetTransfersPlayerAsync(new GetTransfersPlayerRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            PlayerId = 475253790
        });

        chpp.Last.Query.Should().Contain("file", "transfersplayer").And.Contain("version", "1.1")
            .And.Contain("playerID", "475253790");
    }
}
