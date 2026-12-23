using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using i28511.Hattrick.ApiTrick.Files.MatchesArchive;
using i28511.Hattrick.ApiTrick.Files.MatchesArchive.V1_6;
using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class MatchesArchiveTests
{
    private const string Sample = "matchesarchive-1.6";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<MatchesArchiveParser, MatchesArchiveData>(Sample);

        data.IsYouth.Should().BeFalse();
        data.Team.TeamId.Should().Be(1000002);
        data.Team.TeamName.Should().Be("Example FC");
        data.Team.FirstMatchDate.Should().Be(new DateTime(2026, 9, 23, 3, 27, 24));
        data.Team.Matches.Should().HaveCount(26);

        var first = data.Team.Matches[0];
        first.MatchId.Should().Be(771637682);
        first.HomeTeam.Should().Be(new MatchesArchiveMatchTeam(2608712, "Tigres85"));
        first.AwayTeam.TeamId.Should().Be(1000002);
        first.MatchDate.Should().Be(new DateTime(2026, 9, 23, 12, 30, 0));
        first.MatchType.Should().Be(MatchType.InternationalFriendlyNormalRules);
        first.SourceSystem.Should().Be(SourceSystem.Hattrick);
        first.MatchRule.Should().Be(MatchRuleType.NoRules);
        first.CupId.Should().Be(0);
        first.CupLevel.Should().BeNull();
        first.AwayGoals.Should().Be(6);

        data.Team.Matches[^1].MatchId.Should().Be(773231008);
        data.Team.Matches.Count(m => m.CupId == 663).Should().BeGreaterThan(0);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<MatchesArchiveParser, MatchesArchiveData>(Sample, "FirstMatchDate", "LastMatchDate", "HomeGoals", "CupId", "SourceSystem");

        data.Team.FirstMatchDate.Should().BeNull();
        data.Team.LastMatchDate.Should().BeNull();
        data.Team.Matches.Should().OnlyContain(m => m.HomeGoals == null && m.CupId == null && m.SourceSystem == null);
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddMatchesArchiveFile());
        var provider = sp.GetRequiredService<IMatchesArchiveProvider>();

        await provider.GetMatchesArchiveAsync(new GetMatchesArchiveRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            TeamId = 1000002
        });

        chpp.Last.Query.Should().Contain("file", "matchesarchive").And.Contain("version", "1.6").And.Contain("teamID", "1000002");
        chpp.Last.Query.Should().NotContainKey("firstMatchDate").And.NotContainKey("lastMatchDate")
            .And.NotContainKey("season").And.NotContainKey("isYouth").And.NotContainKey("includeHTO");

        await provider.GetMatchesArchiveAsync(new GetMatchesArchiveRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            IsYouth = false,
            FirstMatchDate = new DateOnly(2026, 9, 1),
            LastMatchDate = new DateOnly(2026, 12, 23),
            Season = 92,
            IncludeHto = true
        });

        chpp.Last.Query.Should().Contain("firstMatchDate", "2026-09-01").And.Contain("lastMatchDate", "2026-12-23")
            .And.Contain("season", "92").And.Contain("isYouth", "false").And.Contain("includeHTO", "true")
            .And.NotContainKey("teamID");
    }
}
