using FluentAssertions;
using i28511.Hattrick.ApiTrick.Files.PlayerEvents;
using i28511.Hattrick.ApiTrick.Files.PlayerEvents.V1_3;
using i28511.Hattrick.ApiTrick.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace i28511.Hattrick.ApiTrick.Tests.Files;

public class PlayerEventsTests
{
    private const string Sample = "playerevents-1.3";

    [Fact]
    public void Parses_RealSample()
    {
        var data = Samples.Parse<PlayerEventsParser, PlayerEventsData>(Sample);

        data.PlayerId.Should().Be(475253790);
        data.Events.Should().HaveCount(10);
        data.Events![0].EventDate.Should().Be(new DateTime(2026, 12, 19, 22, 0, 0));
        data.Events[0].PlayerEventTypeId.Should().Be(44);
        data.Events[0].EventText.Should().Contain("300");
        data.Events[^1].PlayerEventTypeId.Should().Be(13);
    }

    [Fact]
    public void Tolerates_MissingOptionalElements()
    {
        var data = Samples.ParseWithout<PlayerEventsParser, PlayerEventsData>(Sample, "EventText", "PlayerEventTypeID");

        data.Events.Should().HaveCount(10).And.OnlyContain(e => e.EventText == null && e.PlayerEventTypeId == null && e.EventDate != null);

        Samples.ParseWithout<PlayerEventsParser, PlayerEventsData>(Sample, "PlayerEvents").Events.Should().BeEmpty();
    }

    [Fact]
    public void Unavailable_Events_AreNull()
    {
        var document = Samples.Load(Sample);
        var events = document.Descendants("PlayerEvents").Single();
        events.RemoveNodes();
        events.SetAttributeValue("Available", "False");

        new PlayerEventsParser().Parse(document).Events.Should().BeNull();
    }

    [Fact]
    public async Task Provider_SendsChppParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddPlayerEventsFile());

        await sp.GetRequiredService<IPlayerEventsProvider>().GetPlayerEventsAsync(new GetPlayerEventsRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret,
            PlayerId = 475253790
        });

        chpp.Last.Query.Should().Contain("file", "playerevents").And.Contain("version", "1.3")
            .And.Contain("playerID", "475253790");
    }

    [Fact]
    public async Task Provider_OmitsUnsetParameters()
    {
        var chpp = new FakeChpp().RespondWithSample(Sample);
        using var sp = chpp.BuildServices(b => b.AddPlayerEventsFile());

        await sp.GetRequiredService<IPlayerEventsProvider>().GetPlayerEventsAsync(new GetPlayerEventsRequest
        {
            AccessToken = TestToken.Token,
            AccessTokenSecret = TestToken.Secret
        });

        chpp.Last.Query.Should().NotContainKey("playerID");
    }
}
