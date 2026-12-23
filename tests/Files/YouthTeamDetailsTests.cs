using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.YouthTeamDetails;
using i28511.Hattrick.ApiTrick.Files.YouthTeamDetails.V1_5;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class YouthTeamDetailsTests
{
    private const string Sample = "youthteamdetails-1.5";

    [Fact]
    public void Parses_RealSample()
    {
        var team = Samples.Parse<YouthTeamDetailsParser, YouthTeamDetailsData>(Sample).YouthTeam;

        team.YouthTeamId.Should().Be(1000004);
        team.YouthTeamName.Should().Be("Example Youth");
        team.ShortTeamName.Should().Be("EXY");
        team.CreatedDate.Should().Be(new DateTime(2020, 8, 31, 15, 12, 0));
        team.UserId.Should().Be(1000001);
        team.GenderId.Should().Be(1);
        team.LeagueSystemId.Should().Be(1);
        team.IsPlayingMatch.Should().BeFalse();
        team.Country.Should().Be(new YouthTeamDetailsIdName(23, "Portugal"));
        team.Region!.Id.Should().Be(666);
        team.YouthArena!.Id.Should().Be(1000005);
        team.YouthLeague.Should().Be(new YouthTeamDetailsLeague(792287, "Barrabases Cup XV", 3));
        team.OwningTeam.Should().Be(new YouthTeamDetailsIdName(1000002, "Example FC"));
        team.YouthTrainerId.Should().Be(272909462);
        team.NextTrainingMatchDate.Should().Be(new DateTime(2026, 12, 28, 15, 9, 0));
        team.Scouts.Should().BeEmpty();
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var team = Samples.ParseWithout<YouthTeamDetailsParser, YouthTeamDetailsData>(Sample,
            "ShortTeamName", "CreatedDate", "Country", "Region", "YouthArena", "YouthLeague", "OwningTeam", "YouthTrainer",
            "NextTrainingMatchDate", "IsPlayingMatch").YouthTeam;

        team.YouthTeamId.Should().Be(1000004);
        team.ShortTeamName.Should().BeNull();
        team.CreatedDate.Should().BeNull();
        team.Country.Should().BeNull();
        team.YouthLeague.Should().BeNull();
        team.OwningTeam.Should().BeNull();
        team.YouthTrainerId.Should().BeNull();
        team.IsPlayingMatch.Should().BeNull();
        team.Scouts.Should().BeEmpty();
    }

    [Fact]
    public void Parses_UnavailableLeague_AsNull()
    {
        var document = Samples.Load(Sample);
        var league = document.Descendants("YouthLeague").Single();
        league.RemoveNodes();
        league.SetAttributeValue("Available", "False");

        new YouthTeamDetailsParser().Parse(document).YouthTeam.YouthLeague.Should().BeNull();
    }

    [Fact]
    public void Parses_Scouts()
    {
        var document = Samples.Load(Sample);
        document.Descendants("YouthTeam").Single().Add(new XElement("ScoutList",
            new XElement("Scout",
                new XElement("YouthScoutID", "123"),
                new XElement("ScoutName", "Scout One"),
                new XElement("Age", "44"),
                new XElement("Country", new XElement("CountryID", "23"), new XElement("CountryName", "Portugal")),
                new XElement("InCountry", new XElement("CountryID", "36"), new XElement("CountryName", "España")),
                new XElement("InRegion", new XElement("RegionID", "700"), new XElement("RegionName", "Madrid")),
                new XElement("HofPlayerID", "0"),
                new XElement("TravelStartDate", "2026-12-20 10:00:00"),
                new XElement("TravelLength", "7"),
                new XElement("TravelType", "1"),
                new XElement("YouthPlayerType", "2"))));

        var scout = new YouthTeamDetailsParser().Parse(document).YouthTeam.Scouts.Should().ContainSingle().Subject;
        scout.ScoutId.Should().Be(123);
        scout.ScoutName.Should().Be("Scout One");
        scout.Age.Should().Be(44);
        scout.Country!.Id.Should().Be(23);
        scout.Region.Should().BeNull();
        scout.InCountry.Should().Be(new YouthTeamDetailsIdName(36, "España"));
        scout.InRegion!.Id.Should().Be(700);
        scout.HofPlayerId.Should().BeNull();
        scout.TravelStartDate.Should().Be(new DateTime(2026, 12, 20, 10, 0, 0));
        scout.TravelLength.Should().Be(7);
        scout.TravelType.Should().Be(1);
        scout.YouthPlayerType.Should().Be(2);
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddYouthTeamDetailsFile());

        var data = await sp.GetRequiredService<IYouthTeamDetailsProvider>().GetYouthTeamDetailsAsync(new GetYouthTeamDetailsRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            YouthTeamId = 1000004
        });

        data.YouthTeam.YouthTeamId.Should().Be(1000004);
        chpp.Last.Query.Should().Contain("file", "youthteamdetails").And.Contain("version", "1.5")
            .And.Contain("youthTeamId", "1000004").And.NotContainKey("showScouts");
    }
}
