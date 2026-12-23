using System.Xml.Linq;
using i28511.Hattrick.ApiTrick.Parsing;

namespace i28511.Hattrick.ApiTrick.Files.PlayerEvents.V1_3;

/// <summary>Parser for playerevents 1.3.</summary>
public sealed class PlayerEventsParser : ChppParser<PlayerEventsData>
{
    /// <inheritdoc/>
    public override string FileName => "playerevents";

    /// <inheritdoc/>
    public override string Version => "1.3";

    /// <inheritdoc/>
    protected override PlayerEventsData Map(XElement root)
    {
        var player = root.Child("Player");
        var events = player.OptChild("PlayerEvents");
        return new PlayerEventsData
        {
            PlayerId = player.Long("PlayerID"),
            Events = events is not null && !events.IsAvailable()
                ? null
                : player.List("PlayerEvents", "PlayerEvent", e => new PlayerEventsEvent
                {
                    EventDate = e.OptDate("EventDate"),
                    PlayerEventTypeId = e.OptInt("PlayerEventTypeID"),
                    EventText = e.OptStr("EventText")
                })
        };
    }
}
