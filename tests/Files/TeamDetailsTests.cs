using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.TeamDetails;
using i28511.Hattrick.ApiTrick.Files.TeamDetails.V4_0;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class TeamDetailsTests
{
    private const string Sample = "teamdetails-4.0";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<TeamDetailsParser, TeamDetailsData>(Sample);

        data.User.UserId.Should().Be(1000001);
        data.User.LoginName.Should().Be("example_user");
        data.User.LanguageId.Should().Be(11);
        data.User.CurrencyRate.Should().Be(10m);
        data.User.SupporterTier.Should().Be("none");
        data.User.HasManagerLicense.Should().BeTrue();

        var team = data.Teams.Should().ContainSingle().Subject;
        team.TeamId.Should().Be(1000002);
        team.TeamName.Should().Be("Example FC");
        team.IsPrimaryClub.Should().BeTrue();
        team.Arena!.Id.Should().Be(1000003);
        team.League!.Id.Should().Be(25);
        team.LeagueLevelUnit!.LeagueLevel.Should().Be(4);
        team.Cup!.CupId.Should().Be(663);
        team.PowerRating!.PowerRating.Should().BeGreaterThan(0);
        team.YouthTeamId.Should().Be(1000004);
        team.AwayFlags.Should().HaveCount(35);
        team.HomeFlags.Should().HaveCount(25);
        team.Trophies.Should().HaveCount(9).And.OnlyContain(t => t.TrophySeason > 0);
        team.Trophies[0].CupLevel.Should().BeNull("empty elements are null");
        team.IsBot.Should().BeFalse();
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<TeamDetailsParser, TeamDetailsData>(Sample,
            "Cup", "Flags", "TrophyList", "LeagueLevelUnit", "PowerRating", "Fanclub", "Language", "Currency", "YouthTeamID");

        var team = data.Teams.Single();
        team.Cup.Should().BeNull();
        team.AwayFlags.Should().BeEmpty();
        team.Trophies.Should().BeEmpty();
        team.LeagueLevelUnit.Should().BeNull();
        team.YouthTeamId.Should().BeNull();
        data.User.LanguageId.Should().BeNull();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddTeamDetailsFile());

        await sp.GetRequiredService<ITeamDetailsProvider>().GetTeamDetailsAsync(new GetTeamDetailsRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            TeamId = 1000002,
            IncludeFlags = true
        });

        chpp.Last.Query.Should().Contain("file", "teamdetails").And.Contain("version", "4.0")
            .And.Contain("teamID", "1000002").And.Contain("includeFlags", "true")
            .And.NotContainKey("userID");
    }
}
