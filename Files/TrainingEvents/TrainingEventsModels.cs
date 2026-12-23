using i28511.Hattrick.ApiTrick.Enums;

namespace i28511.Hattrick.ApiTrick.Files.TrainingEvents;

/// <summary>trainingevents: the skill changes of a player.</summary>
public sealed record TrainingEventsData
{
    /// <summary>Player ID.</summary>
    public required long PlayerId { get; init; }

    /// <summary>
    /// The skill changes, most recent first. Null when CHPP marks them as not available; empty when there are none.
    /// </summary>
    public IReadOnlyList<TrainingEventsEvent>? Events { get; init; }
}

/// <summary>A skill change.</summary>
public sealed record TrainingEventsEvent
{
    /// <summary>Position in the list (the <c>Index</c> attribute).</summary>
    public int? Index { get; init; }

    /// <summary>When it happened.</summary>
    public DateTime? EventDate { get; init; }

    /// <summary>The skill that changed.</summary>
    public SkillType? Skill { get; init; }

    /// <summary>Level before the change.</summary>
    public int? OldLevel { get; init; }

    /// <summary>Level after the change.</summary>
    public int? NewLevel { get; init; }

    /// <summary>Season.</summary>
    public int? Season { get; init; }

    /// <summary>Match round (week) of the season.</summary>
    public int? MatchRound { get; init; }

    /// <summary>Day of the week.</summary>
    public int? DayNumber { get; init; }
}
