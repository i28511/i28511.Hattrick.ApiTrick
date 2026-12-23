using i28511.Hattrick.ApiTrick.Enums;
using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;

namespace i28511.Hattrick.ApiTrick.Files.Live;

/// <summary>live: the matches on the user's live list and their events so far.</summary>
public sealed record LiveData
{
    /// <summary>The matches.</summary>
    public required IReadOnlyList<LiveMatch> Matches { get; init; }
}

/// <summary>A team taking part in a live match.</summary>
/// <param name="TeamId">Team ID.</param>
/// <param name="TeamName">Team name.</param>
/// <param name="ShortName">Short team name.</param>
public sealed record LiveMatchTeam(long TeamId, string? TeamName, string? ShortName);

/// <summary>A match on the live list.</summary>
public sealed record LiveMatch
{
    /// <summary>Match ID.</summary>
    public required long MatchId { get; init; }

    /// <summary>The system the match belongs to.</summary>
    public SourceSystem? SourceSystem { get; init; }

    /// <summary>Match type.</summary>
    public MatchType? MatchType { get; init; }

    /// <summary>Kick-off (Hattrick time).</summary>
    public DateTime? MatchDate { get; init; }

    /// <summary>Home team.</summary>
    public LiveMatchTeam? HomeTeam { get; init; }

    /// <summary>Away team.</summary>
    public LiveMatchTeam? AwayTeam { get; init; }

    /// <summary>Events shown so far.</summary>
    public required IReadOnlyList<LiveEvent> Events { get; init; }

    /// <summary>Home goals so far.</summary>
    public int? HomeGoals { get; init; }

    /// <summary>Away goals so far.</summary>
    public int? AwayGoals { get; init; }

    /// <summary>Index of the last event shown to the user.</summary>
    public int? LastShownEventIndex { get; init; }

    /// <summary>Minute of the next event, while the match is ongoing.</summary>
    public int? NextEventMinute { get; init; }
}

/// <summary>A live match event.</summary>
public sealed record LiveEvent
{
    /// <summary>Position in the list.</summary>
    public int? Index { get; init; }

    /// <summary>Minute.</summary>
    public int? Minute { get; init; }

    /// <summary>Subject player ID (0 when none; some events use it for other values).</summary>
    public long? SubjectPlayerId { get; init; }

    /// <summary>Subject team ID (0 when none).</summary>
    public long? SubjectTeamId { get; init; }

    /// <summary>Object player ID (0 when none; some events use it for other values).</summary>
    public long? ObjectPlayerId { get; init; }

    /// <summary>Event key as CHPP sends it: <c>typeId_variation</c> (for example <c>33_2</c>).</summary>
    public string? EventKey { get; init; }

    /// <summary>Event type ID (the first part of <see cref="EventKey"/>).</summary>
    public int? EventTypeId { get; init; }

    /// <summary>Text variation (the second part of <see cref="EventKey"/>).</summary>
    public int? EventVariation { get; init; }

    /// <summary>Part of the match.</summary>
    public MatchPart? MatchPart { get; init; }

    /// <summary>Event text (HTML with links to players and teams).</summary>
    public string? EventText { get; init; }
}
