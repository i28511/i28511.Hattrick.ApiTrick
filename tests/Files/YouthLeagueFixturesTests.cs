using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.YouthLeagueFixtures;
using i28511.Hattrick.ApiTrick.Files.YouthLeagueFixtures.V1_0;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class YouthLeagueFixturesTests
{
    private const string Sample = "youthleaguefixtures-1.0";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<YouthLeagueFixturesParser, YouthLeagueFixturesData>(Sample);

        data.YouthLeagueId.Should().Be(792287);
        data.YouthLeagueName.Should().Be("Barrabases Cup XV");
        data.YouthLeagueType.Should().Be(3);
        data.Season.Should().Be(32);
        data.LastMatchRound.Should().Be(3);
        data.NrOfTeamsInLeague.Should().Be(4);
        data.Matches.Should().HaveCount(12);
        data.Matches.Count(m => m.Status == "FINISHED").Should().Be(6);
        data.Matches[0].Should().Be(new YouthLeagueFixturesMatch
        {
            MatchId = 147576561, MatchRound = 1, Status = "FINISHED",
            HomeTeamId = 3124539, HomeTeamName = "Dinamo Draguseni 2",
            AwayTeamId = 1000004, AwayTeamName = "Example Youth",
            MatchDate = new DateTime(2026, 12, 2, 13, 0, 0), HomeGoals = 1, AwayGoals = 1
        });
        var last = data.Matches[^1];
        last.MatchId.Should().Be(147576572);
        last.MatchRound.Should().Be(6);
        last.Status.Should().Be("UPCOMING");
        last.HomeGoals.Should().BeNull();
        last.AwayGoals.Should().BeNull();
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<YouthLeagueFixturesParser, YouthLeagueFixturesData>(Sample,
            "YouthLeagueName", "Season", "HomeTeam", "MatchDate", "Status");
        data.YouthLeagueName.Should().BeNull();
        data.Season.Should().BeNull();
        data.Matches.Should().HaveCount(12)
            .And.OnlyContain(m => m.HomeTeamId == null && m.HomeTeamName == null && m.MatchDate == null && m.Status == null);
        data.Matches[0].AwayTeamId.Should().Be(1000004);

        Samples.ParseWithout<YouthLeagueFixturesParser, YouthLeagueFixturesData>(Sample, "Matches").Matches.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddYouthLeagueFixturesFile());
        var provider = sp.GetRequiredService<IYouthLeagueFixturesProvider>();

        await provider.GetYouthLeagueFixturesAsync(new GetYouthLeagueFixturesRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            YouthLeagueId = 792287,
            Season = 31
        });
        chpp.Last.Query.Should().Contain("file", "youthleaguefixtures").And.Contain("version", "1.0")
            .And.Contain("youthleagueid", "792287").And.Contain("season", "31");

        await provider.GetYouthLeagueFixturesAsync(new GetYouthLeagueFixturesRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            YouthLeagueId = 792287
        });
        chpp.Last.Query.Should().NotContainKey("season");
    }
}
