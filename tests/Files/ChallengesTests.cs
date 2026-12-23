using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using i28511.Hattrick.ApiTrick.Files.Challenges;
using i28511.Hattrick.ApiTrick.Files.Challenges.V1_6;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class ChallengesTests
{
    private const string Sample = "challenges-1.6";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<ChallengesParser, ChallengesData>(Sample);

        var team = data.Teams.Should().ContainSingle().Subject;
        team.TeamId.Should().Be(1000002);
        team.TeamName.Should().Be("Example FC");
        team.ChallengesByMe.Should().BeEmpty();
        team.OffersByOthers.Should().BeEmpty();
    }

    [Fact]
    public void Parses_Challenge()
    {
        var document = Samples.Load(Sample);
        document.Descendants("OffersByOthers").Single().Add(new XElement("Challenge",
            new XElement("TrainingMatchID", "777000111"),
            new XElement("MatchTime", "2026-12-30 20:00:00"),
            new XElement("FriendlyType", "1"),
            new XElement("Opponent",
                new XElement("TeamID", "2608712"),
                new XElement("TeamName", "Tigres85"),
                new XElement("LogoURL", "//res.hattrick.org/teamlogo/1.png")),
            new XElement("Arena", new XElement("ArenaID", "2608700"), new XElement("ArenaName", "Tigres Arena")),
            new XElement("Country", new XElement("CountryID", "18"), new XElement("CountryName", "España")),
            new XElement("IsAgreed", "False")));

        var challenge = new ChallengesParser().Parse(document).Teams[0].OffersByOthers.Should().ContainSingle().Subject;

        challenge.TrainingMatchId.Should().Be(777000111);
        challenge.MatchTime.Should().Be(new DateTime(2026, 12, 30, 20, 0, 0));
        challenge.FriendlyType.Should().Be(1);
        challenge.Opponent.Should().Be(new ChallengesOpponent(2608712, "Tigres85", "//res.hattrick.org/teamlogo/1.png"));
        challenge.Arena.Should().Be(new ChallengesArena(2608700, "Tigres Arena"));
        challenge.Country.Should().Be(new ChallengesCountry(18, "España"));
        challenge.IsAgreed.Should().BeFalse();
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<ChallengesParser, ChallengesData>(Sample, "ChallengesByMe", "OffersByOthers", "TeamName");

        var team = data.Teams.Should().ContainSingle().Subject;
        team.TeamName.Should().BeNull();
        team.ChallengesByMe.Should().BeEmpty();
        team.OffersByOthers.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddChallengesFile());
        var provider = sp.GetRequiredService<IChallengesProvider>();

        await provider.GetChallengesAsync(new GetChallengesRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });

        chpp.Last.Query.Should().Contain("file", "challenges").And.Contain("version", "1.6").And.Contain("actionType", "view")
            .And.NotContainKey("teamId").And.NotContainKey("isWeekendFriendly");

        await provider.GetChallengesAsync(new GetChallengesRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            TeamId = 1000002,
            IsWeekendFriendly = true
        });

        chpp.Last.Query.Should().Contain("teamId", "1000002").And.Contain("isWeekendFriendly", "true");
    }
}
