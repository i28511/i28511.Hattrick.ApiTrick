using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.StaffAvatars;
using i28511.Hattrick.ApiTrick.Files.StaffAvatars.V1_1;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class StaffAvatarsTests
{
    private const string Sample = "staffavatars-1.1";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<StaffAvatarsParser, StaffAvatarsData>(Sample);

        data.Trainer!.TrainerId.Should().Be(454711769);
        data.Trainer.Avatar!.BackgroundImage.Should().Be("/Img/Avatar/backgrounds/card1.png");
        data.Trainer.Avatar.Layers.Should().HaveCount(7);
        data.Trainer.Avatar.Layers[3].Should().Be(new StaffAvatarsAvatarLayer(23, 7, "/Img/Avatar/eyes/e7c.png"));
        data.Staff.Select(s => s.StaffId).Should().Equal(2488123, 2488156, 2506171, 2815474);
        data.Staff[1].Avatar!.Layers.Should().HaveCount(8);
        data.Staff[1].Avatar!.Layers[5].Image.Should().Be("/Img/Avatar/goatees/g4.png");
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<StaffAvatarsParser, StaffAvatarsData>(Sample, "Trainer", "StaffMembers");

        data.Trainer.Should().BeNull();
        data.Staff.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddStaffAvatarsFile());
        var provider = sp.GetRequiredService<IStaffAvatarsProvider>();

        await provider.GetStaffAvatarsAsync(new GetStaffAvatarsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, TeamId = 1000002 });
        chpp.Last.Query.Should().Contain("file", "staffavatars").And.Contain("version", "1.1").And.Contain("teamID", "1000002");

        await provider.GetStaffAvatarsAsync(new GetStaffAvatarsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });
        chpp.Last.Query.Should().NotContainKey("teamID");
    }
}
