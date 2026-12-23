using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.WorldCup;
using i28511.Hattrick.ApiTrick.Files.WorldCup.V1_1;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class WorldCupTests
{
    private const string Sample = "worldcup-1.1";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<WorldCupParser, WorldCupData>(Sample);

        data.CupId.Should().Be(137);
        data.Season.Should().Be(84);
        data.MatchRound.Should().Be(0);
        data.Scores.Should().BeEmpty();
        data.Matches.Should().BeEmpty();
        data.Rounds.Should().BeEmpty();
    }

    [Fact]
    public void Parses_InsertedItems()
    {
        var document = Samples.Load(Sample);
        var root = document.Root!;
        root.Element("WorldCupScores")!.Add(new XElement("Team",
            new XElement("TeamID", "3014"),
            new XElement("TeamName", "Portugal"),
            new XElement("CupSeriesUnitID", "1234"),
            new XElement("CupSeriesUnitName", "Grupo A"),
            new XElement("Position", "2"),
            new XElement("MatchesPlayed", "3"),
            new XElement("GoalsFor", "7"),
            new XElement("GoalsAgainst", "4"),
            new XElement("Points", "6")));
        root.Element("Rounds")!.Add(new XElement("Round",
            new XElement("MatchRound", "1"),
            new XElement("StartDate", "2026-10-05 20:00:00")));
        root.Add(new XElement("Matches", new XElement("Match",
            new XElement("MatchID", "780000001"),
            new XElement("MatchRound", "1"),
            new XElement("CupSeriesUnitID", "1234"),
            new XElement("CupSeriesUnitName", "Grupo A"),
            new XElement("HomeTeam", new XElement("HomeTeamID", "3014"), new XElement("HomeTeamName", "Portugal")),
            new XElement("AwayTeam", new XElement("AwayTeamID", "3038"), new XElement("AwayTeamName", "Schweiz")),
            new XElement("MatchDate", "2026-10-05 20:00:00"),
            new XElement("HomeGoals", "2"),
            new XElement("AwayGoals", "1"))));

        var data = new WorldCupParser().Parse(document);

        data.Scores.Should().ContainSingle().Which.Should().Be(new WorldCupGroupTeam
        {
            TeamId = 3014,
            TeamName = "Portugal",
            CupSeriesUnitId = 1234,
            CupSeriesUnitName = "Grupo A",
            Position = 2,
            MatchesPlayed = 3,
            GoalsFor = 7,
            GoalsAgainst = 4,
            Points = 6
        });
        data.Rounds.Should().Equal(new WorldCupRound(1, new DateTime(2026, 10, 5, 20, 0, 0)));
        var match = data.Matches.Should().ContainSingle().Subject;
        match.MatchId.Should().Be(780000001);
        match.MatchRound.Should().Be(1);
        match.CupSeriesUnitId.Should().Be(1234);
        match.CupSeriesUnitName.Should().Be("Grupo A");
        match.HomeTeam.Should().Be(new WorldCupTeam(3014, "Portugal"));
        match.AwayTeam.Should().Be(new WorldCupTeam(3038, "Schweiz"));
        match.MatchDate.Should().Be(new DateTime(2026, 10, 5, 20, 0, 0));
        match.HomeGoals.Should().Be(2);
        match.AwayGoals.Should().Be(1);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<WorldCupParser, WorldCupData>(Sample, "CupID", "Season", "MatchRound", "WorldCupScores", "Rounds");

        data.CupId.Should().BeNull();
        data.Season.Should().BeNull();
        data.MatchRound.Should().BeNull();
        data.Scores.Should().BeEmpty();
        data.Rounds.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddWorldCupFile());
        var provider = sp.GetRequiredService<IWorldCupProvider>();

        await provider.GetWorldCupAsync(new GetWorldCupRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            Action = WorldCupAction.ViewMatches,
            CupId = 137,
            Season = 84,
            MatchRound = 3,
            CupSeriesUnitId = 1234
        });
        chpp.Last.Query.Should().Contain("file", "worldcup").And.Contain("version", "1.1")
            .And.Contain("actionType", "viewMatches").And.Contain("cupID", "137").And.Contain("season", "84")
            .And.Contain("matchRound", "3").And.Contain("cupSeriesUnitID", "1234");

        await provider.GetWorldCupAsync(new GetWorldCupRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            Action = WorldCupAction.ViewGroups,
            CupId = 137
        });
        chpp.Last.Query.Should().Contain("actionType", "viewGroups").And.Contain("cupID", "137")
            .And.NotContainKey("season").And.NotContainKey("matchRound").And.NotContainKey("cupSeriesUnitID");
    }
}
