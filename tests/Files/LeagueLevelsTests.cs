using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.LeagueLevels;
using i28511.Hattrick.ApiTrick.Files.LeagueLevels.V1_0;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class LeagueLevelsTests
{
    private const string Sample = "leaguelevels-1.0";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<LeagueLevelsParser, LeagueLevelsData>(Sample);

        data.LeagueId.Should().Be(25);
        data.Season.Should().Be(84);
        data.NrOfLeagueLevels.Should().Be(7);
        data.LeagueLevels.Should().HaveCount(7);
        var top = data.LeagueLevels[0];
        top.LeagueLevel.Should().Be(1);
        top.NrOfLeagueLevelUnits.Should().Be(1);
        top.LeagueLevelUnitIds.Should().Equal(3705);
        top.NrOfTeams.Should().Be(8);
        top.NrOfSharedPromotionSlotsPerSeries.Should().Be(0);
        top.NrOfDirectPromotionSlotsPerSeries.Should().Be(0);
        top.NrOfQualificationPromotionSlotsPerSeries.Should().Be(0);
        top.NrOfDirectDemotionSlotsPerSeries.Should().Be(2);
        top.NrOfQualificationDemotionSlotsPerSeries.Should().Be(2);
        data.LeagueLevels[1].LeagueLevelUnitIds.Should().Equal(3706, 3707, 3708, 3709);
        data.LeagueLevels[1].NrOfSharedPromotionSlotsPerSeries.Should().Be(1);
        data.LeagueLevels[2].LeagueLevelUnitIds.Should().HaveCount(16).And.StartWith(3710L);
        data.LeagueLevels.Should().OnlyContain(l => l.LeagueLevelUnitIds.Count == l.NrOfLeagueLevelUnits);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<LeagueLevelsParser, LeagueLevelsData>(Sample, "Season", "LeagueLevelUnitIdList", "NrOfTeams");

        data.Season.Should().BeNull();
        data.LeagueLevels.Should().HaveCount(7).And.OnlyContain(l => l.LeagueLevelUnitIds.Count == 0 && l.NrOfTeams == null);

        Samples.ParseWithout<LeagueLevelsParser, LeagueLevelsData>(Sample, "LeagueLevelList").LeagueLevels.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddLeagueLevelsFile());
        var provider = sp.GetRequiredService<ILeagueLevelsProvider>();

        await provider.GetLeagueLevelsAsync(new GetLeagueLevelsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, LeagueId = 25 });
        chpp.Last.Query.Should().Contain("file", "leaguelevels").And.Contain("version", "1.0").And.Contain("leagueID", "25");

        await provider.GetLeagueLevelsAsync(new GetLeagueLevelsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });
        chpp.Last.Query.Should().NotContainKey("leagueID");
    }
}
