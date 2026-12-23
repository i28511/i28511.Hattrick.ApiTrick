using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.Avatars;
using i28511.Hattrick.ApiTrick.Files.Avatars.V1_2;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class AvatarsTests
{
    private const string Sample = "avatars-1.2";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<AvatarsParser, AvatarsData>(Sample);

        data.TeamId.Should().Be(1000002);
        data.Players.Should().HaveCount(19);
        data.Players.Sum(p => p.Avatar!.Layers.Count).Should().Be(147);
        var first = data.Players[0];
        first.PlayerId.Should().Be(475253790);
        first.Avatar!.BackgroundImage.Should().Be("/Img/Avatar/backgrounds/card1.png");
        first.Avatar.Layers.Should().HaveCount(8);
        first.Avatar.Layers[0].Should().Be(new AvatarsAvatarLayer(9, 10, "/Img/Avatar/backgrounds/bg_blue_int.png"));
        first.Avatar.Layers[3].Should().Be(new AvatarsAvatarLayer(24, 18, "/Img/Avatar/eyes/e3c.png"));
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<AvatarsParser, AvatarsData>(Sample, "BackgroundImage", "Layer");

        data.Players.Should().HaveCount(19).And.OnlyContain(p => p.Avatar!.BackgroundImage == null && p.Avatar.Layers.Count == 0);
        Samples.ParseWithout<AvatarsParser, AvatarsData>(Sample, "Players").Players.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddAvatarsFile());
        var provider = sp.GetRequiredService<IAvatarsProvider>();

        await provider.GetAvatarsAsync(new GetAvatarsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, TeamId = 1000002 });
        chpp.Last.Query.Should().Contain("file", "avatars").And.Contain("version", "1.2").And.Contain("teamID", "1000002");

        await provider.GetAvatarsAsync(new GetAvatarsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });
        chpp.Last.Query.Should().NotContainKey("teamID");
    }
}
