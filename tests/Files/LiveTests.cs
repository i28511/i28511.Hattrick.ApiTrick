using System.Xml.Linq;
using FluentAssertions;
using i28511.Hattrick.ApiTrick.Enums;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using i28511.Hattrick.ApiTrick.Files.Live;
using i28511.Hattrick.ApiTrick.Files.Live.V2_4;
using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class LiveTests
{
    private const string Sample = "live-2.4";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<LiveParser, LiveData>(Sample);

        data.Matches.Should().HaveCount(4);
        var first = data.Matches[0];
        first.MatchId.Should().Be(776416321);
        first.SourceSystem.Should().Be(SourceSystem.Hattrick);
        first.MatchType.Should().Be(MatchType.CupMatch);
        first.MatchDate.Should().Be(new DateTime(2026, 12, 16, 22, 15, 0));
        first.HomeTeam.Should().Be(new LiveMatchTeam(1000002, "Example FC", "Example"));
        first.AwayTeam.Should().Be(new LiveMatchTeam(1877141, "LMCA FC", "LMCA"));
        first.HomeGoals.Should().Be(4);
        first.AwayGoals.Should().Be(1);
        first.LastShownEventIndex.Should().Be(36);
        first.Events.Should().HaveCount(32);

        var e = first.Events[0];
        e.Index.Should().Be(0);
        e.Minute.Should().Be(0);
        e.SubjectPlayerId.Should().Be(1000003);
        e.SubjectTeamId.Should().Be(54330);
        e.ObjectPlayerId.Should().Be(17253);
        e.EventKey.Should().Be("33_2");
        e.EventTypeId.Should().Be(33);
        e.EventVariation.Should().Be(2);
        e.MatchPart.Should().Be(MatchPart.BeforeMatchStarted);
        e.EventText.Should().Contain("Example Arena");

        data.Matches.Sum(m => m.Events.Count).Should().Be(68);
        data.Matches[3].MatchId.Should().Be(773231013);
        data.Matches[3].Events.Should().BeEmpty();
        data.Matches[3].LastShownEventIndex.Should().BeNull();
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<LiveParser, LiveData>(Sample, "EventList", "HomeTeam", "LastShownEventIndex", "MatchDate", "HomeGoals");

        data.Matches.Should().HaveCount(4).And.OnlyContain(m =>
            m.Events.Count == 0 && m.HomeTeam == null && m.LastShownEventIndex == null && m.MatchDate == null && m.HomeGoals == null);
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample).RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddLiveFile());
        var provider = sp.GetRequiredService<ILiveProvider>();

        await provider.GetLiveAsync(new GetLiveRequest { AccessToken = TestToken.Token, AccessTokenSecret = TestToken.Secret });

        chpp.Last.Query.Should().Contain("file", "live").And.Contain("version", "2.4").And.Contain("actionType", "viewAll")
            .And.NotContainKey("matchID").And.NotContainKey("sourceSystem");

        await provider.GetLiveAsync(new GetLiveRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            Action = LiveViewAction.View,
            MatchId = 776416321,
            SourceSystem = SourceSystem.Hattrick
        });

        chpp.Last.Query.Should().Contain("actionType", "view").And.Contain("matchID", "776416321").And.Contain("sourceSystem", "hattrick");
    }
}
