using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using i28511.Hattrick.ApiTrick.Files.MatchLineup;
using i28511.Hattrick.ApiTrick.Files.MatchLineup.V2_2;
using i28511.Hattrick.ApiTrick.Files.MatchOrders;
using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class MatchLineupTests
{
    private const string Sample = "matchlineup-2.2";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<MatchLineupParser, MatchLineupData>(Sample);

        data.MatchId.Should().Be(776092189);
        data.SourceSystem.Should().Be(SourceSystem.Hattrick);
        data.MatchType.Should().Be(MatchType.CupMatch);
        data.MatchContextId.Should().Be(663);
        data.MatchDate.Should().Be(new DateTime(2026, 11, 25, 22, 15, 0));
        data.HomeTeam.Should().Be(new MatchLineupMatchTeam(3296115, "FC Silva Escura"));
        data.AwayTeam!.TeamId.Should().Be(1000002);
        data.Arena.Should().Be(new MatchLineupArena(3292858, "Estádio Diagonal"));

        var team = data.Team;
        team.TeamId.Should().Be(1000002);
        team.ExperienceLevel.Should().Be(8);
        team.StyleOfPlay.Should().Be(10);
        team.StartingLineup.Should().HaveCount(12);
        team.StartingLineup[0].PlayerId.Should().Be(440565440);
        team.StartingLineup[0].Role.Should().Be(MatchOrdersRole.Keeper);
        team.StartingLineup[0].LastName.Should().Be("Torres");
        team.StartingLineup[0].Behaviour.Should().Be(MatchBehaviour.Normal);
        team.StartingLineup.Should().Contain(p => p.Role == MatchOrdersRole.Captain && p.Behaviour == null);

        var sub = team.Substitutions.Should().ContainSingle().Subject;
        sub.TeamId.Should().Be(1000002);
        sub.SubjectPlayerId.Should().Be(475253790);
        sub.ObjectPlayerId.Should().Be(0);
        sub.OrderType.Should().Be(MatchOrderType.Substitution);
        sub.NewPositionId.Should().BeNull();
        sub.NewPositionBehaviour.Should().Be(MatchBehaviour.NoChange);
        sub.MatchMinute.Should().Be(26);
        sub.MatchPart.Should().Be(MatchPart.FirstHalf);

        team.Lineup.Should().HaveCount(12);
        team.Lineup[0].RatingStars.Should().Be(2m);
        team.Lineup[0].RatingStarsEndOfMatch.Should().Be(0.5m);
        team.Lineup.Count(p => p.RatingStars is not null).Should().Be(10);
        team.Lineup.Should().Contain(p => p.Role == MatchOrdersRole.SetPieces);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<MatchLineupParser, MatchLineupData>(Sample,
            "Substitutions", "StartingLineup", "Arena", "HomeTeam", "RatingStars", "ExperienceLevel", "MatchDate");

        data.Arena.Should().BeNull();
        data.HomeTeam.Should().BeNull();
        data.MatchDate.Should().BeNull();
        data.Team.ExperienceLevel.Should().BeNull();
        data.Team.Substitutions.Should().BeEmpty();
        data.Team.StartingLineup.Should().BeEmpty();
        data.Team.Lineup.Should().OnlyContain(p => p.RatingStars == null);
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddMatchLineupFile());

        await sp.GetRequiredService<IMatchLineupProvider>().GetMatchLineupAsync(new GetMatchLineupRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            MatchId = 776092189,
            TeamId = 1000002,
            SourceSystem = SourceSystem.HtoIntegrated
        });

        chpp.Last.Query.Should().Contain("file", "matchlineup").And.Contain("version", "2.2")
            .And.Contain("matchID", "776092189").And.Contain("teamID", "1000002").And.Contain("sourceSystem", "htointegrated");
    }
}
