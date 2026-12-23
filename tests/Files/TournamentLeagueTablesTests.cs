using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.TournamentLeagueTables;
using i28511.Hattrick.ApiTrick.Files.TournamentLeagueTables.V1_1;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class TournamentLeagueTablesTests
{
    private const string Sample = "tournamentleaguetables-1.1";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<TournamentLeagueTablesParser, TournamentLeagueTablesData>(Sample);

        data.TournamentId.Should().Be(3686738);
        data.Season.Should().Be(24);
        data.Tables.Should().HaveCount(42);
        data.Tables[0].GroupId.Should().Be(1);
        data.Tables[41].GroupId.Should().Be(42);
        data.Tables.Should().OnlyContain(t => t.Teams.Count == 0);
    }

    [Fact]
    public void Parses_InsertedTeam()
    {
        var document = Samples.Load(Sample);
        document.Descendants("Teams").First().Add(new XElement("Team",
            new XElement("TeamId", "1000002"),
            new XElement("TeamName", "Example FC"),
            new XElement("Position", "1"),
            new XElement("Points", "7"),
            new XElement("MatchesPlayed", "3"),
            new XElement("GoalsFor", "9"),
            new XElement("GoalsAgainst", "2"),
            new XElement("Won", "2"),
            new XElement("Draws", "1"),
            new XElement("Lost", "0")));

        var data = new TournamentLeagueTablesParser().Parse(document);

        data.Tables[0].Teams.Should().ContainSingle().Which.Should().Be(new TournamentLeagueTablesTeam
        {
            TeamId = 1000002, TeamName = "Example FC", Position = 1, Points = 7, MatchesPlayed = 3,
            GoalsFor = 9, GoalsAgainst = 2, Won = 2, Draws = 1, Lost = 0
        });
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<TournamentLeagueTablesParser, TournamentLeagueTablesData>(Sample, "TournamentId", "Season", "Teams");

        data.TournamentId.Should().BeNull();
        data.Season.Should().BeNull();
        data.Tables.Should().HaveCount(42).And.OnlyContain(t => t.Teams.Count == 0);
        Samples.ParseWithout<TournamentLeagueTablesParser, TournamentLeagueTablesData>(Sample, "TournamentLeagueTables").Tables.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddTournamentLeagueTablesFile());

        await sp.GetRequiredService<ITournamentLeagueTablesProvider>().GetTournamentLeagueTablesAsync(new GetTournamentLeagueTablesRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            TournamentId = 3686738
        });

        chpp.Last.Query.Should().Contain("file", "tournamentleaguetables").And.Contain("version", "1.1").And.Contain("tournamentId", "3686738");
    }
}
