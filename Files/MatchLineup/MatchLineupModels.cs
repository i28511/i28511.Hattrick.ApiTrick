using i28511.Hattrick.ApiTrick.Enums;
using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;
using i28511.Hattrick.ApiTrick.Files.MatchOrders;

namespace i28511.Hattrick.ApiTrick.Files.MatchLineup;

/// <summary>matchlineup: one team's lineup, substitutions and player ratings in a match.</summary>
public sealed record MatchLineupData
{
    /// <summary>Match ID.</summary>
    public required long MatchId { get; init; }

    /// <summary>The system the match belongs to.</summary>
    public SourceSystem? SourceSystem { get; init; }

    /// <summary>Match type.</summary>
    public MatchType? MatchType { get; init; }

    /// <summary>Context of the match: the series, cup or tournament ID (0 when none).</summary>
    public long? MatchContextId { get; init; }

    /// <summary>Kick-off (Hattrick time).</summary>
    public DateTime? MatchDate { get; init; }

    /// <summary>Home team.</summary>
    public MatchLineupMatchTeam? HomeTeam { get; init; }

    /// <summary>Away team.</summary>
    public MatchLineupMatchTeam? AwayTeam { get; init; }

    /// <summary>The arena.</summary>
    public MatchLineupArena? Arena { get; init; }

    /// <summary>The team whose lineup is shown.</summary>
    public required MatchLineupTeam Team { get; init; }
}

/// <summary>A team taking part in the match.</summary>
/// <param name="TeamId">Team ID.</param>
/// <param name="TeamName">Team name.</param>
public sealed record MatchLineupMatchTeam(long TeamId, string? TeamName);

/// <summary>The arena.</summary>
/// <param name="ArenaId">Arena ID.</param>
/// <param name="ArenaName">Arena name.</param>
public sealed record MatchLineupArena(long ArenaId, string? ArenaName);

/// <summary>The team whose lineup is shown.</summary>
public sealed record MatchLineupTeam
{
    /// <summary>Team ID.</summary>
    public required long TeamId { get; init; }

    /// <summary>Team name.</summary>
    public string? TeamName { get; init; }

    /// <summary>Team experience level.</summary>
    public int? ExperienceLevel { get; init; }

    /// <summary>Style of play (-10 defensive to 10 offensive).</summary>
    public int? StyleOfPlay { get; init; }

    /// <summary>The lineup at kick-off.</summary>
    public required IReadOnlyList<MatchLineupPlayer> StartingLineup { get; init; }

    /// <summary>Substitutions, behaviour changes and swaps made during the match.</summary>
    public required IReadOnlyList<MatchLineupSubstitution> Substitutions { get; init; }

    /// <summary>The final lineup with ratings.</summary>
    public required IReadOnlyList<MatchLineupPlayer> Lineup { get; init; }
}

/// <summary>A player in the lineup.</summary>
public sealed record MatchLineupPlayer
{
    /// <summary>Player ID.</summary>
    public required long PlayerId { get; init; }

    /// <summary>The role (position, bench slot, set pieces, captain, replaced player).</summary>
    public required MatchOrdersRole Role { get; init; }

    /// <summary>First name.</summary>
    public string? FirstName { get; init; }

    /// <summary>Last name.</summary>
    public string? LastName { get; init; }

    /// <summary>Nickname.</summary>
    public string? NickName { get; init; }

    /// <summary>Behaviour in the position.</summary>
    public MatchBehaviour? Behaviour { get; init; }

    /// <summary>Rating in stars.</summary>
    public decimal? RatingStars { get; init; }

    /// <summary>Rating in stars at the end of the match.</summary>
    public decimal? RatingStarsEndOfMatch { get; init; }
}

/// <summary>A substitution, behaviour change or swap made during the match.</summary>
public sealed record MatchLineupSubstitution
{
    /// <summary>Team ID.</summary>
    public long? TeamId { get; init; }

    /// <summary>The player leaving or changing.</summary>
    public required long SubjectPlayerId { get; init; }

    /// <summary>The player coming in or swapped with (0 when none).</summary>
    public long? ObjectPlayerId { get; init; }

    /// <summary>Order type.</summary>
    public MatchOrderType? OrderType { get; init; }

    /// <summary>New position; null when unchanged.</summary>
    public MatchOrdersRole? NewPositionId { get; init; }

    /// <summary>New behaviour.</summary>
    public MatchBehaviour? NewPositionBehaviour { get; init; }

    /// <summary>Minute of the change.</summary>
    public int? MatchMinute { get; init; }

    /// <summary>Part of the match.</summary>
    public MatchPart? MatchPart { get; init; }
}
