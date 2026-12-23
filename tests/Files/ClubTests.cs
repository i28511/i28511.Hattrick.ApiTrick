using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.Club;
using i28511.Hattrick.ApiTrick.Files.Club.V1_5;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class ClubTests
{
    private const string Sample = "club-1.5";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<ClubParser, ClubData>(Sample);

        data.TeamId.Should().Be(1000002);
        data.TeamName.Should().Be("Example FC");
        data.Staff!.AssistantTrainerLevels.Should().Be(10);
        data.Staff.FormCoachLevels.Should().Be(5);
        data.Staff.MedicLevels.Should().Be(5);
        data.Staff.FinancialDirectorLevels.Should().Be(0);
        data.Staff.TacticalAssistantLevels.Should().Be(0);
        data.YouthSquad!.Investment.Should().Be(0);
        data.YouthSquad.HasPromoted.Should().BeFalse();
        data.YouthSquad.YouthLevel.Should().Be(0);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<ClubParser, ClubData>(Sample, "YouthSquad", "MedicLevels", "TeamName");

        data.YouthSquad.Should().BeNull();
        data.Staff!.MedicLevels.Should().BeNull();
        data.TeamName.Should().BeNull();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddClubFile());
        var provider = sp.GetRequiredService<IClubProvider>();

        await provider.GetClubAsync(new GetClubRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, TeamId = 1000002 });
        chpp.Last.Query.Should().Contain("file", "club").And.Contain("version", "1.5").And.Contain("teamID", "1000002");

        await provider.GetClubAsync(new GetClubRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });
        chpp.Last.Query.Should().NotContainKey("teamID");
    }
}
