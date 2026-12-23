using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Files.TournamentList;
using i28511.Hattrick.ApiTrick.Files.TournamentList.V1_0;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class TournamentListTests
{
    private const string Sample = "tournamentlist-1.0";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<TournamentListParser, TournamentListData>(Sample);

        var t = data.Tournaments.Should().ContainSingle().Subject;
        t.TournamentId.Should().Be(3686738);
        t.Name.Should().Be("Division Battle");
        t.TournamentType.Should().Be(TournamentType.DivisionBattle);
        t.Season.Should().Be(24);
        t.LogoUrl.Should().BeNull();
        t.TrophyType.Should().Be(97);
        t.NumberOfTeams.Should().Be(156);
        t.NumberOfGroups.Should().Be(1);
        t.LastMatchRound.Should().Be(3);
        t.FirstMatchRoundDate.Should().Be(new DateTime(2026, 12, 4, 21, 45, 0));
        t.NextMatchRoundDate.Should().Be(new DateTime(2026, 12, 25, 21, 45, 0));
        t.IsMatchesOngoing.Should().BeFalse();
        t.CreatorUserId.Should().Be(0);
        t.CreatorLoginName.Should().BeNull();
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<TournamentListParser, TournamentListData>(Sample, "TournamentType", "NextMatchRoundDate", "IsMatchesOngoing", "Creator");

        var t = data.Tournaments.Should().ContainSingle().Subject;
        t.TournamentType.Should().BeNull();
        t.NextMatchRoundDate.Should().BeNull();
        t.IsMatchesOngoing.Should().BeNull();
        t.CreatorUserId.Should().BeNull();
        Samples.ParseWithout<TournamentListParser, TournamentListData>(Sample, "Tournaments").Tournaments.Should().BeEmpty();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddTournamentListFile());

        await sp.GetRequiredService<ITournamentListProvider>().GetTournamentListAsync(new GetTournamentListRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret
        });

        chpp.Last.Query.Should().Contain("file", "tournamentlist").And.Contain("version", "1.0");
    }
}
