namespace i28511.Hattrick.ApiTrick.Files.PlayerEvents;

/// <summary>playerevents: the history events of a player.</summary>
public sealed record PlayerEventsData
{
    /// <summary>Player ID.</summary>
    public required long PlayerId { get; init; }

    /// <summary>
    /// The events, most recent first. Null when CHPP marks them as not available; empty when there are none.
    /// </summary>
    public IReadOnlyList<PlayerEventsEvent>? Events { get; init; }
}

/// <summary>An event in a player's history.</summary>
public sealed record PlayerEventsEvent
{
    /// <summary>When it happened.</summary>
    public DateTime? EventDate { get; init; }

    /// <summary>Event type.</summary>
    public int? PlayerEventTypeId { get; init; }

    /// <summary>Event text in the user's language (may contain HTML links).</summary>
    public string? EventText { get; init; }
}
