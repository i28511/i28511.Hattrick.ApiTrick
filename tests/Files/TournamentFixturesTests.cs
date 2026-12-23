using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.TournamentFixtures;
using i28511.Hattrick.ApiTrick.Files.TournamentFixtures.V1_1;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class TournamentFixturesTests
{
    private const string Sample = "tournamentfixtures-1.1";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<TournamentFixturesParser, TournamentFixturesData>(Sample);

        data.Matches.Should().BeEmpty();
        data.TournamentId.Should().BeNull();
    }

    [Fact]
    public void Parses_InsertedMatch()
    {
        var document = Samples.Load(Sample);
        document.Root!.Element("Matches")!.Add(new XElement("Match",
            new XElement("MatchId", "780000001"),
            new XElement("HomeTeamId", "1000002"),
            new XElement("HomeTeamName", "Example FC"),
            new XElement("AwayTeamId", "815209"),
            new XElement("AwayTeamName", "FC Hellmond 73"),
            new XElement("MatchDate", "2026-12-25 21:45:00"),
            new XElement("Group", "4"),
            new XElement("MatchRound", "4"),
            new XElement("HomeGoals", "2"),
            new XElement("AwayGoals", "1"),
            new XElement("Status", "1")));

        var match = new TournamentFixturesParser().Parse(document).Matches.Should().ContainSingle().Subject;

        match.Should().Be(new TournamentFixturesMatch
        {
            MatchId = 780000001, HomeTeamId = 1000002, HomeTeamName = "Example FC", AwayTeamId = 815209,
            AwayTeamName = "FC Hellmond 73", MatchDate = new DateTime(2026, 12, 25, 21, 45, 0), Group = 4,
            MatchRound = 4, HomeGoals = 2, AwayGoals = 1, Status = 1
        });
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        Samples.ParseWithout<TournamentFixturesParser, TournamentFixturesData>(Sample, "Matches").Matches.Should().BeEmpty();

        var document = Samples.Load(Sample);
        document.Root!.Element("Matches")!.Add(new XElement("Match", new XElement("MatchId", "780000001")));
        var match = new TournamentFixturesParser().Parse(document).Matches.Should().ContainSingle().Subject;
        match.MatchId.Should().Be(780000001);
        match.HomeTeamId.Should().BeNull();
        match.MatchDate.Should().BeNull();
        match.HomeGoals.Should().BeNull();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddTournamentFixturesFile());

        await sp.GetRequiredService<ITournamentFixturesProvider>().GetTournamentFixturesAsync(new GetTournamentFixturesRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            TournamentId = 3686738
        });

        chpp.Last.Query.Should().Contain("file", "tournamentfixtures").And.Contain("version", "1.1").And.Contain("tournamentId", "3686738");
        chpp.Last.Query.Should().NotContainKey("season");
    }
}
