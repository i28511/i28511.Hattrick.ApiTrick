using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.LadderDetails;
using i28511.Hattrick.ApiTrick.Files.LadderDetails.V1_0;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class LadderDetailsTests
{
    private const string Sample = "ladderdetails-1.0";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<LadderDetailsParser, LadderDetailsData>(Sample);

        data.LadderId.Should().Be(1258067);
        data.Name.Should().Be("Início de Época 75");
        data.NumOfTeams.Should().Be(653);
        data.PageSize.Should().Be(25);
        data.PageIndex.Should().Be(26);
        data.KingTeamId.Should().Be(2062075);
        data.KingTeamName.Should().Be("Saint Snylte and the Papayas");
        data.KingSince.Should().Be(new DateTime(2026, 12, 2, 22, 27, 0));
        data.Teams.Should().HaveCount(3);
        data.Teams[0].Should().Be(new LadderDetailsTeam
        {
            TeamId = 815209, TeamName = "FC Hellmond 73", Position = 651, Wins = 0, Lost = 1, WinsInARow = 0, LostInARow = 1
        });
        data.Teams[2].TeamId.Should().Be(1023691);
        data.Teams[2].Position.Should().Be(653);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<LadderDetailsParser, LadderDetailsData>(Sample, "KingTeamId", "KingSince", "WinsInARow", "TeamName");

        data.KingTeamId.Should().BeNull();
        data.KingSince.Should().BeNull();
        data.Teams.Should().HaveCount(3).And.OnlyContain(t => t.WinsInARow == null && t.TeamName == null);
        Samples.ParseWithout<LadderDetailsParser, LadderDetailsData>(Sample, "Team").Teams.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddLadderDetailsFile());

        await sp.GetRequiredService<ILadderDetailsProvider>().GetLadderDetailsAsync(new GetLadderDetailsRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            LadderId = 1258067,
            PageIndex = 26
        });

        chpp.Last.Query.Should().Contain("file", "ladderdetails").And.Contain("version", "1.0")
            .And.Contain("ladderId", "1258067").And.Contain("pageIndex", "26");
        chpp.Last.Query.Should().NotContainKeys("teamId", "pageSize");
    }
}
