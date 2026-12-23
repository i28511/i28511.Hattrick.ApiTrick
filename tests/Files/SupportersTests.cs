using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.Supporters;
using i28511.Hattrick.ApiTrick.Files.Supporters.V1_1;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class SupportersTests
{
    private const string Sample = "supporters-1.1";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<SupportersParser, SupportersData>(Sample);

        data.SupportedTeams.Should().NotBeNull();
        data.SupportedTeams!.TotalItems.Should().Be(0);
        data.SupportedTeams.PageIndex.Should().Be(0);
        data.SupportedTeams.Pages.Should().Be(1);
        data.SupportedTeams.Teams.Should().BeEmpty();
        data.MySupporters.Should().BeNull();
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<SupportersParser, SupportersData>(Sample, "PageIndex", "Pages");

        data.SupportedTeams!.PageIndex.Should().BeNull();
        data.SupportedTeams.Pages.Should().BeNull();
        data.SupportedTeams.Teams.Should().BeEmpty();
    }

    [Fact]
    public void Parses_InsertedSupportedTeam()
    {
        var document = Samples.Load(Sample);
        var list = document.Root!.Element("SupportedTeams")!;
        list.SetAttributeValue("TotalItems", "1");
        list.SetAttributeValue("MaxItems", "100");
        list.AddFirst(new XElement("SupportedTeam",
            new XElement("UserId", "2000001"),
            new XElement("LoginName", "someone"),
            new XElement("TeamId", "2000002"),
            new XElement("TeamName", "Other FC"),
            new XElement("LeagueID", "25"),
            new XElement("LeagueName", "Portugal"),
            new XElement("LeagueLevelUnitID", "3775"),
            new XElement("LeagueLevelUnitName", "IV.50"),
            new XElement("LastMatch",
                new XElement("LastMatchId", "773231008"),
                new XElement("LastMatchDate", "2026-12-19 22:00:00"),
                new XElement("LastMatchHomeTeamId", "2000002"),
                new XElement("LastMatchHomeTeamName", "Other FC"),
                new XElement("LastMatchAwayTeamId", "83901"),
                new XElement("LastMatchAwayTeamName", "Away FC"),
                new XElement("LastMatchHomeGoals", "1"),
                new XElement("LastMatchAwayGoals", "4")),
            new XElement("NextMatch",
                new XElement("NextMatchId", "773231013"),
                new XElement("NextMatchMatchDate", "2026-12-26 22:00:00"),
                new XElement("NextMatchHomeTeamId", "563721"),
                new XElement("NextMatchHomeTeamName", "Home FC"),
                new XElement("NextMatchAwayTeamId", "2000002"),
                new XElement("NextMatchAwayTeamName", "Other FC")),
            new XElement("PressAnnouncement",
                new XElement("PressAnnouncementSendDate", "2026-12-20 10:00:00"),
                new XElement("PressAnnouncementSubject", "Hello"),
                new XElement("PressAnnouncementBody", "Body text"))));

        var data = new SupportersParser().Parse(document);

        data.SupportedTeams!.TotalItems.Should().Be(1);
        data.SupportedTeams.MaxItems.Should().Be(100);
        var team = data.SupportedTeams.Teams.Should().ContainSingle().Subject;
        team.UserId.Should().Be(2000001);
        team.LoginName.Should().Be("someone");
        team.TeamId.Should().Be(2000002);
        team.TeamName.Should().Be("Other FC");
        team.LeagueId.Should().Be(25);
        team.LeagueLevelUnitId.Should().Be(3775);
        team.LastMatch!.MatchId.Should().Be(773231008);
        team.LastMatch.MatchDate.Should().Be(new DateTime(2026, 12, 19, 22, 0, 0));
        team.LastMatch.HomeGoals.Should().Be(1);
        team.LastMatch.AwayGoals.Should().Be(4);
        team.LastMatch.AwayTeamName.Should().Be("Away FC");
        team.NextMatch!.MatchId.Should().Be(773231013);
        team.NextMatch.MatchDate.Should().Be(new DateTime(2026, 12, 26, 22, 0, 0));
        team.NextMatch.HomeTeamId.Should().Be(563721);
        team.NextMatch.HomeGoals.Should().BeNull();
        team.PressAnnouncement!.Subject.Should().Be("Hello");
        team.PressAnnouncement.SendDate.Should().Be(new DateTime(2026, 12, 20, 10, 0, 0));
    }

    [Fact]
    public void Parses_InsertedMySupporter()
    {
        var document = Samples.Load(Sample);
        document.Root!.Element("SupportedTeams")!.Remove();
        document.Root.Add(new XElement("MySupporters", new XAttribute("TotalItems", "1"),
            new XElement("SupporterTeam",
                new XElement("UserId", "3000001"),
                new XElement("LoginName", "fan"),
                new XElement("TeamId", "3000002"),
                new XElement("TeamName", "Fan FC"),
                new XElement("LeagueID", "25"),
                new XElement("LeagueName", "Portugal"),
                new XElement("LeagueLevelUnitID", "4000"),
                new XElement("LeagueLevelUnitName", "V.1")),
            new XElement("PageIndex", "0"),
            new XElement("Pages", "1")));

        var data = new SupportersParser().Parse(document);

        data.SupportedTeams.Should().BeNull();
        data.MySupporters!.TotalItems.Should().Be(1);
        var team = data.MySupporters.Teams.Should().ContainSingle().Subject;
        team.TeamId.Should().Be(3000002);
        team.LeagueLevelUnitName.Should().Be("V.1");
        team.LastMatch.Should().BeNull();
        team.PressAnnouncement.Should().BeNull();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddSupportersFile());
        var provider = sp.GetRequiredService<ISupportersProvider>();

        await provider.GetSupportersAsync(new GetSupportersRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            Action = SupportersAction.MySupporters,
            TeamId = 1000002,
            PageIndex = 1,
            PageSize = 50
        });
        chpp.Last.Query.Should().Contain("file", "supporters").And.Contain("version", "1.1")
            .And.Contain("actionType", "mysupporters").And.Contain("teamID", "1000002")
            .And.Contain("pageIndex", "1").And.Contain("pageSize", "50");
        chpp.Last.Query.Should().NotContainKey("userID");

        await provider.GetSupportersAsync(new GetSupportersRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            Action = SupportersAction.SupportedTeams,
            UserId = 1000001
        });
        chpp.Last.Query.Should().Contain("actionType", "supportedteams").And.Contain("userID", "1000001");
        chpp.Last.Query.Should().NotContainKeys("teamID", "pageIndex", "pageSize");
    }
}
