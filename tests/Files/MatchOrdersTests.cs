using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using i28511.Hattrick.ApiTrick.Files.MatchOrders;
using i28511.Hattrick.ApiTrick.Files.MatchOrders.V3_1;
using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class MatchOrdersTests
{
    private const string Sample = "matchorders-3.1";
    private const string EmptySample = "matchorders-3.1-empty";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<MatchOrdersParser, MatchOrdersData>(Sample);

        data.MatchId.Should().Be(773231013);
        data.SourceSystem.Should().Be(SourceSystem.Hattrick);
        var d = data.MatchData!;
        d.HomeTeam.Should().Be(new MatchOrdersMatchTeam(563721, "PASTILHADOS"));
        d.AwayTeam!.TeamId.Should().Be(1000002);
        d.Arena.Should().Be(new MatchOrdersArena(563721, "Maligueira Stadium"));
        d.MatchDate.Should().Be(new DateTime(2026, 12, 26, 22, 0, 0));
        d.MatchType.Should().Be(MatchType.LeagueMatch);
        d.Attitude.Should().Be(MatchTeamAttitude.PlayItCool);
        d.TacticType.Should().Be(MatchTacticType.CounterAttacks);
        d.CoachModifier.Should().Be(10);
        d.PlayerOrders.Should().BeEmpty();

        var lineup = d.Lineup!;
        lineup.Positions.Should().HaveCount(11);
        lineup.Positions[0].Should().Be(new MatchOrdersLineupPlayer
        {
            PlayerId = 471461977, Role = MatchOrdersRole.Keeper, Behaviour = MatchBehaviour.Normal,
            FirstName = "Sasha", LastName = "Poggiali"
        });
        lineup.Positions.Select(p => p.Role).Should().Contain([MatchOrdersRole.RightBack, MatchOrdersRole.LeftForward]);
        lineup.Positions.Count(p => p.Behaviour == MatchBehaviour.Offensive).Should().Be(2);
        lineup.Positions.Should().Contain(p => p.Behaviour == MatchBehaviour.TowardsWing);

        lineup.Bench.Should().HaveCount(14);
        lineup.Bench[0].Role.Should().Be(MatchOrdersRole.SubstituteKeeper1);
        lineup.Bench[0].PlayerId.Should().Be(458381154);
        lineup.Bench[0].Behaviour.Should().BeNull();
        lineup.Bench[^1].Role.Should().Be(MatchOrdersRole.SubstituteExtra2);

        lineup.Kickers.Should().HaveCount(11);
        lineup.Kickers[0].Should().Be(new MatchOrdersLineupPlayer { PlayerId = 0, Role = MatchOrdersRole.PenaltyTaker1 });
        lineup.Kickers[^1].Role.Should().Be(MatchOrdersRole.PenaltyTaker11);

        lineup.SetPieces!.PlayerId.Should().Be(454390628);
        lineup.SetPieces.Role.Should().Be(MatchOrdersRole.SetPieces);
        lineup.SetPieces.LastName.Should().Be("Tiller");
        lineup.Captain!.PlayerId.Should().Be(474979431);
        lineup.Captain.Role.Should().Be(MatchOrdersRole.Captain);
    }

    [Fact]
    public void Parses_EmptySample_AsNoMatchData()
    {
        var data = Samples.Parse<MatchOrdersParser, MatchOrdersData>(EmptySample);

        data.MatchId.Should().Be(0);
        data.SourceSystem.Should().Be(SourceSystem.Hattrick);
        data.MatchData.Should().BeNull();
    }

    [Fact]
    public void Parses_PlayerOrders()
    {
        var document = Samples.Load(Sample);
        document.Descendants("PlayerOrders").Single().Add(new XElement("PlayerOrder",
            new XElement("PlayerOrderID", "1"),
            new XElement("MatchMinuteCriteria", "60"),
            new XElement("GoalDiffCriteria", "-1"),
            new XElement("RedCardCriteria", "-1"),
            new XElement("SubjectPlayerID", "471461977"),
            new XElement("ObjectPlayerID", "458381154"),
            new XElement("OrderType", "1"),
            new XElement("NewPositionId", "100"),
            new XElement("NewPositionBehaviour", "0")));

        var order = new MatchOrdersParser().Parse(document).MatchData!.PlayerOrders.Should().ContainSingle().Subject;

        order.PlayerOrderId.Should().Be(1);
        order.MatchMinuteCriteria.Should().Be(60);
        order.GoalDiffCriteria.Should().Be(-1);
        order.RedCardCriteria.Should().Be(-1);
        order.SubjectPlayerId.Should().Be(471461977);
        order.ObjectPlayerId.Should().Be(458381154);
        order.OrderType.Should().Be(MatchOrderType.Substitution);
        order.NewPositionId.Should().Be(MatchOrdersRole.Keeper);
        order.NewPositionBehaviour.Should().Be(MatchBehaviour.Normal);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<MatchOrdersParser, MatchOrdersData>(Sample,
            "Attitude", "CoachModifier", "Arena", "Kickers", "SetPieces", "Captain", "PlayerOrders", "Behaviour", "FirstName");

        var d = data.MatchData!;
        d.Attitude.Should().BeNull();
        d.CoachModifier.Should().BeNull();
        d.Arena.Should().BeNull();
        d.PlayerOrders.Should().BeEmpty();
        d.Lineup!.Kickers.Should().BeEmpty();
        d.Lineup.SetPieces.Should().BeNull();
        d.Lineup.Captain.Should().BeNull();
        d.Lineup.Positions.Should().OnlyContain(p => p.Behaviour == null && p.FirstName == null);
    }

    [Fact]
    public void Hides_UnavailableAttitude()
    {
        var document = Samples.Load(Sample);
        document.Descendants("Attitude").Single().SetAttributeValue("Available", "False");
        document.Descendants("CoachModifier").Single().SetAttributeValue("Available", "False");

        var d = new MatchOrdersParser().Parse(document).MatchData!;

        d.Attitude.Should().BeNull();
        d.CoachModifier.Should().BeNull();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddMatchOrdersFile());
        var provider = sp.GetRequiredService<IMatchOrdersProvider>();

        await provider.GetMatchOrdersAsync(new GetMatchOrdersRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            MatchId = 773231013,
            SourceSystem = SourceSystem.Hattrick
        });

        chpp.Last.Query.Should().Contain("file", "matchorders").And.Contain("version", "3.1").And.Contain("actionType", "view")
            .And.Contain("matchID", "773231013").And.Contain("sourceSystem", "hattrick").And.NotContainKey("teamId");

        chpp.RespondWithSample(EmptySample);
        var empty = await provider.GetMatchOrdersAsync(new GetMatchOrdersRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret
        });

        empty.MatchData.Should().BeNull();
        chpp.Last.Query.Should().NotContainKey("matchID").And.NotContainKey("sourceSystem");
    }
}
