using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.Fans;
using i28511.Hattrick.ApiTrick.Files.Fans.V1_3;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class FansTests
{
    private const string Sample = "fans-1.3";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<FansParser, FansData>(Sample);

        data.TeamId.Should().Be(1000002);
        data.FanclubId.Should().Be(0);
        data.FanclubName.Should().BeNull();
        data.FanMood.Should().Be(5);
        data.Members.Should().Be(2717);
        data.FanSeasonExpectation.Should().Be(2);
        data.PlayedMatches.Should().HaveCount(6);
        data.UpcomingMatches.Should().HaveCount(3);

        var first = data.PlayedMatches[0];
        first.MatchId.Should().Be(775909407);
        first.HomeTeamId.Should().Be(1423828);
        first.HomeTeamName.Should().Be("Seixinho FC");
        first.AwayTeamId.Should().Be(1000002);
        first.MatchDate.Should().Be(new DateTime(2026, 11, 18, 21, 45, 0));
        first.MatchType.Should().Be(MatchType.CupMatch);
        first.HomeGoals.Should().Be(5);
        first.AwayGoals.Should().Be(2);
        first.FanMatchExpectation.Should().Be(6);
        first.FanMoodAfterMatch.Should().Be(7);
        first.Weather.Should().Be(FansWeather.Overcast);
        first.SoldSeats.Should().Be(36883);

        var next = data.UpcomingMatches[0];
        next.MatchId.Should().Be(773231013);
        next.HomeTeamName.Should().Be("PASTILHADOS");
        next.MatchType.Should().Be(MatchType.LeagueMatch);
        next.FanMatchExpectation.Should().Be(2);
        next.HomeGoals.Should().BeNull();
        next.SoldSeats.Should().BeNull();
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<FansParser, FansData>(Sample, "UpcomingMatches", "HomeTeam", "Weather", "FanMood");

        data.UpcomingMatches.Should().BeEmpty();
        data.FanMood.Should().BeNull();
        data.PlayedMatches.Should().HaveCount(6).And.OnlyContain(m => m.HomeTeamId == null && m.Weather == null);
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddFansFile());
        var provider = sp.GetRequiredService<IFansProvider>();

        await provider.GetFansAsync(new GetFansRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret, TeamId = 1000002 });
        chpp.Last.Query.Should().Contain("file", "fans").And.Contain("version", "1.3").And.Contain("teamID", "1000002");

        await provider.GetFansAsync(new GetFansRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });
        chpp.Last.Query.Should().NotContainKey("teamID");
    }
}
