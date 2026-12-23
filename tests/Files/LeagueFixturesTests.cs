using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.LeagueFixtures;
using i28511.Hattrick.ApiTrick.Files.LeagueFixtures.V1_3;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class LeagueFixturesTests
{
    private const string Sample = "leaguefixtures-1.3";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<LeagueFixturesParser, LeagueFixturesData>(Sample);

        data.LeagueLevelUnitId.Should().Be(3775);
        data.LeagueLevelUnitName.Should().Be("IV.50");
        data.Season.Should().Be(84);
        data.Matches.Should().HaveCount(56);
        var first = data.Matches[0];
        first.MatchId.Should().Be(773230987);
        first.MatchRound.Should().Be(1);
        first.Status.Should().Be("FINISHED");
        first.HomeTeam.Should().Be(new LeagueFixturesTeam(83901, "Académica do Corvo"));
        first.AwayTeam.Should().Be(new LeagueFixturesTeam(563721, "PASTILHADOS"));
        first.MatchDate.Should().Be(new DateTime(2026, 11, 14, 22, 0, 0));
        first.HomeGoals.Should().Be(4);
        first.AwayGoals.Should().Be(1);
        data.Matches.Count(m => m.HomeGoals is not null).Should().Be(24);
        data.Matches.Where(m => m.HomeGoals is null).Should().OnlyContain(m => m.AwayGoals == null);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<LeagueFixturesParser, LeagueFixturesData>(Sample, "LeagueLevelUnitName", "Season", "HomeTeam", "MatchDate", "Status");

        data.LeagueLevelUnitName.Should().BeNull();
        data.Season.Should().BeNull();
        data.Matches.Should().HaveCount(56).And.OnlyContain(m => m.HomeTeam == null && m.MatchDate == null && m.Status == null && m.AwayTeam != null);

        Samples.ParseWithout<LeagueFixturesParser, LeagueFixturesData>(Sample, "Matches").Matches.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddLeagueFixturesFile());
        var provider = sp.GetRequiredService<ILeagueFixturesProvider>();

        await provider.GetLeagueFixturesAsync(new GetLeagueFixturesRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            LeagueLevelUnitId = 3775,
            Season = 84
        });
        chpp.Last.Query.Should().Contain("file", "leaguefixtures").And.Contain("version", "1.3")
            .And.Contain("leagueLevelUnitID", "3775").And.Contain("season", "84");

        await provider.GetLeagueFixturesAsync(new GetLeagueFixturesRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });
        chpp.Last.Query.Should().NotContainKey("leagueLevelUnitID").And.NotContainKey("season");
    }
}
