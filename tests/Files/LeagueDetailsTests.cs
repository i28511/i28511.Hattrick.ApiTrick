using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.LeagueDetails;
using i28511.Hattrick.ApiTrick.Files.LeagueDetails.V1_6;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class LeagueDetailsTests
{
    private const string Sample = "leaguedetails-1.6";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<LeagueDetailsParser, LeagueDetailsData>(Sample);

        data.LeagueId.Should().Be(25);
        data.LeagueName.Should().Be("Portugal");
        data.LeagueLevel.Should().Be(4);
        data.MaxLevel.Should().Be(7);
        data.LeagueLevelUnitId.Should().Be(3775);
        data.LeagueLevelUnitName.Should().Be("IV.50");
        data.CurrentMatchRound.Should().Be(7);
        data.Rank.Should().Be(38);
        data.Teams.Should().HaveCount(8);
        var first = data.Teams[0];
        first.UserId.Should().Be(7068150);
        first.TeamId.Should().Be(83901);
        first.TeamName.Should().Be("Académica do Corvo");
        first.Position.Should().Be(1);
        first.PositionChange.Should().Be(0);
        first.Matches.Should().Be(6);
        first.GoalsFor.Should().Be(27);
        first.GoalsAgainst.Should().Be(6);
        first.Points.Should().Be(16);
        first.Won.Should().Be(5);
        first.Draws.Should().Be(1);
        first.Lost.Should().Be(0);
        data.Teams[1].UserId.Should().Be(11689634);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<LeagueDetailsParser, LeagueDetailsData>(Sample, "LeagueName", "Rank", "UserId", "GoalsFor", "PositionChange");

        data.LeagueName.Should().BeNull();
        data.Rank.Should().BeNull();
        data.Teams.Should().HaveCount(8).And.OnlyContain(t => t.UserId == null && t.GoalsFor == null && t.PositionChange == null);

        Samples.ParseWithout<LeagueDetailsParser, LeagueDetailsData>(Sample, "Team").Teams.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddLeagueDetailsFile());
        var provider = sp.GetRequiredService<ILeagueDetailsProvider>();

        await provider.GetLeagueDetailsAsync(new GetLeagueDetailsRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            LeagueLevelUnitId = 3775
        });
        chpp.Last.Query.Should().Contain("file", "leaguedetails").And.Contain("version", "1.6").And.Contain("leagueLevelUnitID", "3775");

        await provider.GetLeagueDetailsAsync(new GetLeagueDetailsRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });
        chpp.Last.Query.Should().NotContainKey("leagueLevelUnitID");
    }
}
