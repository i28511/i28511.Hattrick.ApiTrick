using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.YouthLeagueDetails;
using i28511.Hattrick.ApiTrick.Files.YouthLeagueDetails.V1_1;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class YouthLeagueDetailsTests
{
    private const string Sample = "youthleaguedetails-1.1";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<YouthLeagueDetailsParser, YouthLeagueDetailsData>(Sample);

        data.YouthLeagueId.Should().Be(792287);
        data.YouthLeagueName.Should().Be("Barrabases Cup XV");
        data.YouthLeagueType.Should().Be(3);
        data.Season.Should().Be(32);
        data.LastMatchRound.Should().Be(3);
        data.NrOfTeamsInLeague.Should().Be(4);
        data.LeagueSystemId.Should().Be(1);
        data.Teams.Should().HaveCount(4);
        data.Teams[0].Should().Be(new YouthLeagueDetailsTeam
        {
            TeamId = 1000004, TeamName = "Example Youth", Position = 1, PositionChange = 0, Matches = 3,
            GoalsFor = 6, GoalsAgainst = 2, Points = 7, Won = 2, Draws = 1, Lost = 0
        });
        data.Teams[3].TeamId.Should().Be(2971426);
        data.Teams[3].Lost.Should().Be(2);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<YouthLeagueDetailsParser, YouthLeagueDetailsData>(Sample,
            "YouthLeagueName", "Season", "LeagueSystemID", "PositionChange", "TeamName");
        data.YouthLeagueName.Should().BeNull();
        data.Season.Should().BeNull();
        data.LeagueSystemId.Should().BeNull();
        data.Teams.Should().HaveCount(4).And.OnlyContain(t => t.PositionChange == null && t.TeamName == null);

        Samples.ParseWithout<YouthLeagueDetailsParser, YouthLeagueDetailsData>(Sample, "Teams").Teams.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddYouthLeagueDetailsFile());

        var data = await sp.GetRequiredService<IYouthLeagueDetailsProvider>().GetYouthLeagueDetailsAsync(new GetYouthLeagueDetailsRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            YouthLeagueId = 792287
        });

        data.YouthLeagueId.Should().Be(792287);
        chpp.Last.Query.Should().Contain("file", "youthleaguedetails").And.Contain("version", "1.1")
            .And.Contain("youthleagueid", "792287");
    }
}
