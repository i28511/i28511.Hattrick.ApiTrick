using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.YouthAvatars;
using i28511.Hattrick.ApiTrick.Files.YouthAvatars.V1_2;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class YouthAvatarsTests
{
    private const string Sample = "youthavatars-1.2";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<YouthAvatarsParser, YouthAvatarsData>(Sample);

        data.YouthTeamId.Should().Be(1000004);
        data.Players.Should().HaveCount(18).And.OnlyContain(p => p.Avatar != null && p.Avatar.Layers.Count == 7);
        var first = data.Players[0];
        first.YouthPlayerId.Should().Be(434458380);
        first.Avatar!.BackgroundImage.Should().Be("/Img/Avatar/backgrounds/card1.png");
        first.Avatar.Layers[0].Should().Be(new YouthAvatarsLayer(9, 10, "/Img/Avatar/backgrounds/y_bg_blue.png"));
        first.Avatar.Layers[3].Should().Be(new YouthAvatarsLayer(25, 14, "/Img/Avatar/eyes/e26c.png"));
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<YouthAvatarsParser, YouthAvatarsData>(Sample, "BackgroundImage", "Image");
        data.Players[0].Avatar!.BackgroundImage.Should().BeNull();
        data.Players[0].Avatar!.Layers[0].Image.Should().BeNull();

        Samples.ParseWithout<YouthAvatarsParser, YouthAvatarsData>(Sample, "Avatar")
            .Players.Should().HaveCount(18).And.OnlyContain(p => p.Avatar == null);

        Samples.ParseWithout<YouthAvatarsParser, YouthAvatarsData>(Sample, "YouthPlayers")
            .Players.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddYouthAvatarsFile());
        var provider = sp.GetRequiredService<IYouthAvatarsProvider>();

        await provider.GetYouthAvatarsAsync(new GetYouthAvatarsRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            YouthTeamId = 1000004
        });
        chpp.Last.Query.Should().Contain("file", "youthavatars").And.Contain("version", "1.2")
            .And.Contain("youthTeamId", "1000004");

        await provider.GetYouthAvatarsAsync(new GetYouthAvatarsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });
        chpp.Last.Query.Should().NotContainKey("youthTeamId");
    }
}
