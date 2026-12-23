using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using i28511.Hattrick.ApiTrick.Files.Matches;
using i28511.Hattrick.ApiTrick.Files.Matches.V3_1;
using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class MatchesTests
{
    private const string Sample = "matches-3.1";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<MatchesParser, MatchesData>(Sample);

        data.IsYouth.Should().BeFalse();
        data.Team.TeamId.Should().Be(1000002);
        data.Team.ShortTeamName.Should().Be("Example");
        data.Team.League!.LeagueId.Should().Be(25);
        data.Team.LeagueLevelUnit!.LeagueLevelUnitId.Should().Be(3775);
        data.Team.LeagueLevelUnit.LeagueLevel.Should().Be(4);
        data.Team.Matches.Should().HaveCount(13);

        var first = data.Team.Matches[0];
        first.MatchId.Should().Be(776092189);
        first.HomeTeam.Should().Be(new MatchesMatchTeam(3296115, "FC Silva Escura", "Escura"));
        first.AwayTeam.TeamId.Should().Be(1000002);
        first.MatchDate.Should().Be(new DateTime(2026, 11, 25, 22, 15, 0));
        first.SourceSystem.Should().Be(SourceSystem.Hattrick);
        first.MatchType.Should().Be(MatchType.CupMatch);
        first.MatchContextId.Should().Be(663);
        first.CupLevel.Should().Be(CupLevel.ChallengerCup);
        first.CupLevelIndex.Should().Be(CupLevelIndex.Ruby);
        first.HomeGoals.Should().Be(0);
        first.AwayGoals.Should().Be(3);
        first.Status.Should().Be(MatchStatus.Finished);
        first.StatusText.Should().Be("FINISHED");

        data.Team.Matches.Count(m => m.Status == MatchStatus.NotStarted).Should().Be(5);
        data.Team.Matches.Count(m => m.HomeGoals is null).Should().Be(5);
        data.Team.Matches.Count(m => m.OrdersGiven is not null).Should().Be(5);
        data.Team.Matches.Count(m => m.OrdersGiven == true).Should().Be(2);
        data.Team.Matches.Count(m => m.FanMatchExpectation is not null).Should().Be(7);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<MatchesParser, MatchesData>(Sample, "League", "LeagueLevelUnit", "MatchDate", "Status", "CupLevel", "IsYouth");

        data.IsYouth.Should().BeNull();
        data.Team.League.Should().BeNull();
        data.Team.LeagueLevelUnit.Should().BeNull();
        data.Team.Matches.Should().OnlyContain(m => m.MatchDate == null && m.Status == null && m.CupLevel == null);
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddMatchesFile());

        await sp.GetRequiredService<IMatchesProvider>().GetMatchesAsync(new GetMatchesRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            TeamId = 1000004,
            IsYouth = true,
            LastMatchDate = new DateOnly(2026, 12, 31)
        });

        chpp.Last.Query.Should().Contain("file", "matches").And.Contain("version", "3.1")
            .And.Contain("teamID", "1000004").And.Contain("isYouth", "true").And.Contain("lastMatchDate", "2026-12-31");
    }
}
