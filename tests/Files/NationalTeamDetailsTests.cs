using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.NationalTeamDetails;
using i28511.Hattrick.ApiTrick.Files.NationalTeamDetails.V2_0;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class NationalTeamDetailsTests
{
    private const string Sample = "nationalteamdetails-2.0";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<NationalTeamDetailsParser, NationalTeamDetailsData>(Sample);

        data.UserSupporterTier.Should().Be("none");
        data.IsPlayingMatch.Should().BeFalse();
        var team = data.Team;
        team.TeamId.Should().Be(3038);
        team.TeamName.Should().Be("Schweiz");
        team.ShortTeamName.Should().Be("Schweiz");
        team.NationalCoach.Should().Be(new NationalTeamDetailsUser(317219, "mastercyb"));
        team.AssistantCoach.Should().Be(new NationalTeamDetailsUser(13251297, "example_user"));
        team.Scouts.Should().HaveCount(4);
        team.Scouts[0].UserId.Should().Be(1076694);
        team.Scouts[3].UserId.Should().Be(13744058);
        team.LeagueId.Should().Be(46);
        team.LeagueName.Should().Be("Suiça");
        team.HomePage.Should().Be("hattrickportal.online/Tracker");
        team.Logo.Should().Be("https://res.hattrick.org/ntteamlogo/1/1/4/3038/3038.png");
        team.DressUri.Should().Be("//res.hattrick.org/kits/31/304/3037/3036652/matchKitSmall.png");
        team.DressAlternateUri.Should().Be("//res.hattrick.org/kits/31/303/3026/3025786/matchKitSmall.png");
        team.FormationExperience.Should().Be(new NationalTeamDetailsFormationExperience
        {
            Formation433 = 3,
            Formation451 = 8,
            Formation352 = 10,
            Formation532 = 8,
            Formation343 = 8,
            Formation541 = 3,
            Formation523 = 3,
            Formation550 = 3,
            Formation253 = 9,
            Formation442 = 8
        });
        team.Morale.Should().Be(TeamSpirit.WalkingOnClouds);
        team.SelfConfidence.Should().Be(SelfConfidence.Strong);
        team.SupportersPopularity.Should().Be(SupportersPopularity.HighOnLife);
        team.RatingScore.Should().Be(13430);
        team.FanClubSize.Should().Be(2240);
        team.Rank.Should().Be(69);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<NationalTeamDetailsParser, NationalTeamDetailsData>(Sample,
            "IsPlayingMatch", "AssistantCoach", "Scouts", "League", "Experience433", "Morale", "HomePage");

        data.IsPlayingMatch.Should().BeNull();
        data.Team.AssistantCoach.Should().BeNull();
        data.Team.Scouts.Should().BeEmpty();
        data.Team.LeagueId.Should().BeNull();
        data.Team.FormationExperience.Formation433.Should().BeNull();
        data.Team.FormationExperience.Formation442.Should().Be(8);
        data.Team.Morale.Should().BeNull();
        data.Team.HomePage.Should().BeNull();
        data.Team.NationalCoach.Should().NotBeNull();
    }

    [Fact]
    public void VacantRole_IsNull()
    {
        var document = Samples.Load(Sample);
        document.Descendants("AssistantCoach").Single().Element("UserID")!.Value = "0";

        new NationalTeamDetailsParser().Parse(document).Team.AssistantCoach.Should().BeNull();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddNationalTeamDetailsFile());
        var provider = sp.GetRequiredService<INationalTeamDetailsProvider>();

        await provider.GetNationalTeamDetailsAsync(new GetNationalTeamDetailsRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            TeamId = 3038
        });
        chpp.Last.Query.Should().Contain("file", "nationalteamdetails").And.Contain("version", "2.0").And.Contain("teamID", "3038");

        await provider.GetNationalTeamDetailsAsync(new GetNationalTeamDetailsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });
        chpp.Last.Query.Should().NotContainKey("teamID");
    }
}
