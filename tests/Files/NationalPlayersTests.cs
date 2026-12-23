using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.NationalPlayers;
using i28511.Hattrick.ApiTrick.Files.NationalPlayers.V1_5;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class NationalPlayersTests
{
    private const string Sample = "nationalplayers-1.5";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<NationalPlayersParser, NationalPlayersData>(Sample);

        data.TeamId.Should().Be(3038);
        data.TeamName.Should().Be("Schweiz");
        data.ActionType.Should().Be("view");
        data.Players.Should().HaveCount(24);
        data.Players.Sum(p => p.Avatar!.Layers.Count).Should().Be(177);

        var first = data.Players[0];
        first.PlayerId.Should().Be(473350970);
        first.PlayerName.Should().Be("Alfred Jumel");
        first.Cards.Should().Be(0);
        first.Specialty.Should().Be(SpecialtyType.Unpredictable);
        first.Avatar!.BackgroundImage.Should().Be("/Img/Avatar/backgrounds/card1.png");
        first.Avatar.Layers.Should().HaveCount(7);
        first.Avatar.Layers[0].Should().Be(new NationalPlayersAvatarLayer(9, 10, "/Img/Avatar/backgrounds/bg_blue.png"));
        first.Avatar.Layers[3].X.Should().Be(27);
        first.Avatar.Layers[3].Y.Should().Be(24);
        data.Players[1].Specialty.Should().Be(SpecialtyType.HeadSpecialist);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<NationalPlayersParser, NationalPlayersData>(Sample, "Avatar", "Cards", "Specialty", "ActionType");

        data.ActionType.Should().BeNull();
        data.Players.Should().HaveCount(24).And.OnlyContain(p => p.Avatar == null && p.Cards == null && p.Specialty == null);

        Samples.ParseWithout<NationalPlayersParser, NationalPlayersData>(Sample, "Players").Players.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddNationalPlayersFile());

        await sp.GetRequiredService<INationalPlayersProvider>().GetNationalPlayersAsync(new GetNationalPlayersRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            TeamId = 3038
        });

        chpp.Last.Query.Should().Contain("file", "nationalplayers").And.Contain("version", "1.5")
            .And.Contain("teamID", "3038");
    }
}
