using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.TournamentDetails;
using i28511.Hattrick.ApiTrick.Files.TournamentDetails.V1_0;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class TournamentDetailsTests
{
    private const string Sample = "tournamentdetails-1.0";

    [Fact]
    public void Parses_RealSample()
    {
        var t = Samples.Parse<TournamentDetailsParser, TournamentDetailsData>(Sample).Tournament;

        t.TournamentId.Should().Be(3686738);
        t.Name.Should().Be("Division Battle");
        t.TournamentType.Should().Be(TournamentType.DivisionBattle);
        t.Season.Should().Be(24);
        t.TrophyType.Should().Be(97);
        t.NumberOfTeams.Should().Be(156);
        t.NumberOfGroups.Should().Be(42);
        t.LastMatchRound.Should().Be(3);
        t.FirstMatchRoundDate.Should().Be(new DateTime(2026, 12, 4, 21, 45, 0));
        t.IsMatchesOngoing.Should().BeFalse();
        t.CreatorUserId.Should().Be(0);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var t = Samples.ParseWithout<TournamentDetailsParser, TournamentDetailsData>(Sample, "Name", "NumberOfGroups", "FirstMatchRoundDate", "Creator").Tournament;

        t.Name.Should().BeNull();
        t.NumberOfGroups.Should().BeNull();
        t.FirstMatchRoundDate.Should().BeNull();
        t.CreatorUserId.Should().BeNull();
        t.CreatorLoginName.Should().BeNull();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddTournamentDetailsFile());

        await sp.GetRequiredService<ITournamentDetailsProvider>().GetTournamentDetailsAsync(new GetTournamentDetailsRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            TournamentId = 3686738
        });

        chpp.Last.Query.Should().Contain("file", "tournamentdetails").And.Contain("version", "1.0").And.Contain("tournamentId", "3686738");
    }
}
