using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using i28511.Hattrick.ApiTrick.Files.MatchDetails;
using i28511.Hattrick.ApiTrick.Files.MatchDetails.V3_2;
using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class MatchDetailsTests
{
    private const string Sample = "matchdetails-3.2";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<MatchDetailsParser, MatchDetailsData>(Sample);

        data.UserSupporterTier.Should().Be("none");
        data.SourceSystem.Should().Be(SourceSystem.Hattrick);
        var m = data.Match;
        m.MatchId.Should().Be(776092189);
        m.MatchType.Should().Be(MatchType.CupMatch);
        m.MatchContextId.Should().Be(663);
        m.MatchRule.Should().Be(MatchRuleType.NoRules);
        m.CupLevel.Should().Be(CupLevel.ChallengerCup);
        m.FinishedDate.Should().Be(new DateTime(2026, 11, 26, 0, 1, 0));
        m.AddedMinutes.Should().Be(1);

        m.HomeTeam.TeamId.Should().Be(3296115);
        m.HomeTeam.Formation.Should().Be("5-2-3");
        m.HomeTeam.TacticType.Should().Be(MatchTacticType.PlayCreatively);
        m.HomeTeam.TacticSkill.Should().Be(11);
        m.HomeTeam.RatingMidAtt.Should().Be(30);
        m.HomeTeam.TeamAttitude.Should().BeNull();
        m.AwayTeam.TeamId.Should().Be(1000002);
        m.AwayTeam.Goals.Should().Be(3);
        m.AwayTeam.RatingMidfield.Should().Be(25);
        m.AwayTeam.RatingIndirectSetPiecesAtt.Should().Be(21);
        m.AwayTeam.TeamAttitude.Should().Be(MatchTeamAttitude.Normal);
        m.AwayTeam.NrOfChancesCenter.Should().Be(3);
        m.AwayTeam.HasReplay.Should().BeFalse();
        m.AwayTeam.DressUri.Should().StartWith("//res.hattrick.org/kits/");

        m.Arena!.ArenaId.Should().Be(3292858);
        m.Arena.Weather.Should().Be(MatchDetailsWeather.PartiallyCloudy);
        m.Arena.SoldTotal.Should().Be(11407);
        m.Arena.SoldVip.Should().Be(276);

        m.MatchOfficials!.Referee!.RefereeId.Should().Be(438085666);
        m.MatchOfficials.Referee.CountryId.Should().Be(3);
        m.MatchOfficials.Referee.TeamName.Should().Be("Atletico de San Juan");
        m.MatchOfficials.Assistant2!.RefereeName.Should().Be("Sami Lahti");

        m.Scorers.Should().HaveCount(3);
        m.Scorers[0].ScorerPlayerId.Should().Be(514054002);
        m.Scorers[0].Minute.Should().Be(4);
        m.Scorers[0].AwayGoals.Should().Be(1);
        m.Scorers[0].MatchPart.Should().Be(MatchPart.FirstHalf);
        m.Bookings.Should().BeEmpty();
        var injury = m.Injuries.Should().ContainSingle().Subject;
        injury.PlayerId.Should().Be(475253790);
        injury.InjuryType.Should().Be(MatchDetailsInjuryType.Injury);
        injury.Minute.Should().Be(26);

        m.PossessionFirstHalfHome.Should().Be(39);
        m.PossessionSecondHalfAway.Should().Be(55);

        m.Events.Should().HaveCount(37);
        var goal = m.Events.Single(e => e.Index == 7);
        goal.Minute.Should().Be(4);
        goal.SubjectPlayerId.Should().Be(514054002);
        goal.SubjectTeamId.Should().Be(1000002);
        goal.ObjectPlayerId.Should().Be(512055812);
        goal.EventTypeId.Should().Be(172);
        goal.EventVariation.Should().Be(1);
        goal.MatchPart.Should().Be(MatchPart.FirstHalf);
        goal.EventText.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Parses_Bookings()
    {
        var document = Samples.Load(Sample);
        document.Descendants("Bookings").Single().Add(new System.Xml.Linq.XElement("Booking",
            new System.Xml.Linq.XAttribute("Index", "0"),
            new System.Xml.Linq.XElement("BookingPlayerID", "475253790"),
            new System.Xml.Linq.XElement("BookingPlayerName", "Zekai Lirik"),
            new System.Xml.Linq.XElement("BookingTeamID", "1000002"),
            new System.Xml.Linq.XElement("BookingType", "1"),
            new System.Xml.Linq.XElement("BookingMinute", "12"),
            new System.Xml.Linq.XElement("MatchPart", "1")));

        var booking = new MatchDetailsParser().Parse(document).Match.Bookings.Should().ContainSingle().Subject;

        booking.Index.Should().Be(0);
        booking.PlayerId.Should().Be(475253790);
        booking.PlayerName.Should().Be("Zekai Lirik");
        booking.TeamId.Should().Be(1000002);
        booking.BookingType.Should().Be(MatchDetailsBookingType.Yellow);
        booking.Minute.Should().Be(12);
        booking.MatchPart.Should().Be(MatchPart.FirstHalf);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<MatchDetailsParser, MatchDetailsData>(Sample,
            "EventList", "Scorers", "Injuries", "Arena", "MatchOfficials", "FinishedDate", "RatingMidfield", "SourceSystem");

        data.SourceSystem.Should().BeNull();
        data.Match.Events.Should().BeEmpty();
        data.Match.Scorers.Should().BeEmpty();
        data.Match.Injuries.Should().BeEmpty();
        data.Match.Arena.Should().BeNull();
        data.Match.MatchOfficials.Should().BeNull();
        data.Match.FinishedDate.Should().BeNull();
        data.Match.HomeTeam.RatingMidfield.Should().BeNull();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddMatchDetailsFile());
        var provider = sp.GetRequiredService<IMatchDetailsProvider>();

        await provider.GetMatchDetailsAsync(new GetMatchDetailsRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            MatchId = 776092189,
            MatchEvents = true
        });

        chpp.Last.Query.Should().Contain("file", "matchdetails").And.Contain("version", "3.2")
            .And.Contain("matchID", "776092189").And.Contain("matchEvents", "true").And.NotContainKey("sourceSystem");

        await provider.GetMatchDetailsAsync(new GetMatchDetailsRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            MatchId = 12345678901,
            SourceSystem = SourceSystem.Youth
        });

        chpp.Last.Query.Should().Contain("matchID", "12345678901").And.Contain("sourceSystem", "youth").And.NotContainKey("matchEvents");
    }
}
