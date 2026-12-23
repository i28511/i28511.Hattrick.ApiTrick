using i28511.Hattrick.ApiTrick.Enums;
using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;

namespace i28511.Hattrick.ApiTrick.Files.MatchOrders;

/// <summary>matchorders: the orders given for an upcoming match.</summary>
public sealed record MatchOrdersData
{
    /// <summary>Match ID (0 when no match was requested).</summary>
    public required long MatchId { get; init; }

    /// <summary>The system the match belongs to.</summary>
    public SourceSystem? SourceSystem { get; init; }

    /// <summary>The match and its orders; null when not available (no match, or no access).</summary>
    public MatchOrdersMatchData? MatchData { get; init; }
}

/// <summary>A team taking part in the match.</summary>
/// <param name="TeamId">Team ID.</param>
/// <param name="TeamName">Team name.</param>
public sealed record MatchOrdersMatchTeam(long TeamId, string? TeamName);

/// <summary>The arena.</summary>
/// <param name="ArenaId">Arena ID.</param>
/// <param name="ArenaName">Arena name.</param>
public sealed record MatchOrdersArena(long ArenaId, string? ArenaName);

/// <summary>The match and the orders given for it.</summary>
public sealed record MatchOrdersMatchData
{
    /// <summary>Home team.</summary>
    public MatchOrdersMatchTeam? HomeTeam { get; init; }

    /// <summary>Away team.</summary>
    public MatchOrdersMatchTeam? AwayTeam { get; init; }

    /// <summary>The arena.</summary>
    public MatchOrdersArena? Arena { get; init; }

    /// <summary>Kick-off (Hattrick time).</summary>
    public DateTime? MatchDate { get; init; }

    /// <summary>Match type.</summary>
    public MatchType? MatchType { get; init; }

    /// <summary>Team attitude; null when not available for this match.</summary>
    public MatchTeamAttitude? Attitude { get; init; }

    /// <summary>Tactic.</summary>
    public MatchTacticType? TacticType { get; init; }

    /// <summary>Coach modifier (style of play, -10 defensive to 10 offensive); null when not available.</summary>
    public int? CoachModifier { get; init; }

    /// <summary>The lineup; null when no orders are set.</summary>
    public MatchOrdersLineup? Lineup { get; init; }

    /// <summary>Individual orders (substitutions, behaviour changes, swaps).</summary>
    public required IReadOnlyList<MatchOrdersPlayerOrder> PlayerOrders { get; init; }
}

/// <summary>The lineup of the match orders.</summary>
public sealed record MatchOrdersLineup
{
    /// <summary>Players on the field (roles 100-113), with their behaviour.</summary>
    public required IReadOnlyList<MatchOrdersLineupPlayer> Positions { get; init; }

    /// <summary>Substitutes (roles 200-213).</summary>
    public required IReadOnlyList<MatchOrdersLineupPlayer> Bench { get; init; }

    /// <summary>Penalty takers (roles 22-32); player ID 0 is an empty slot.</summary>
    public required IReadOnlyList<MatchOrdersLineupPlayer> Kickers { get; init; }

    /// <summary>Set pieces taker (role <see cref="MatchOrdersRole.SetPieces"/>).</summary>
    public MatchOrdersLineupPlayer? SetPieces { get; init; }

    /// <summary>Captain (role <see cref="MatchOrdersRole.Captain"/>).</summary>
    public MatchOrdersLineupPlayer? Captain { get; init; }
}

/// <summary>A player placed in a lineup role.</summary>
public sealed record MatchOrdersLineupPlayer
{
    /// <summary>Player ID (0 for an empty slot).</summary>
    public required long PlayerId { get; init; }

    /// <summary>The role (position, bench slot, set pieces, captain or penalty taker).</summary>
    public required MatchOrdersRole Role { get; init; }

    /// <summary>Behaviour in the position (field positions only).</summary>
    public MatchBehaviour? Behaviour { get; init; }

    /// <summary>First name.</summary>
    public string? FirstName { get; init; }

    /// <summary>Nickname.</summary>
    public string? NickName { get; init; }

    /// <summary>Last name.</summary>
    public string? LastName { get; init; }
}

/// <summary>An individual order: substitution, behaviour change or player swap under some conditions.</summary>
public sealed record MatchOrdersPlayerOrder
{
    /// <summary>Order ID (slot).</summary>
    public int? PlayerOrderId { get; init; }

    /// <summary>The minute from which the order applies.</summary>
    public int? MatchMinuteCriteria { get; init; }

    /// <summary>Goal difference condition (CHPP code: -1 any, otherwise the required standing).</summary>
    public int? GoalDiffCriteria { get; init; }

    /// <summary>Red card condition (CHPP code: -1 any).</summary>
    public int? RedCardCriteria { get; init; }

    /// <summary>The player the order applies to.</summary>
    public required long SubjectPlayerId { get; init; }

    /// <summary>The other player (substitute coming in, or player swapped with); 0 when none.</summary>
    public long? ObjectPlayerId { get; init; }

    /// <summary>Order type.</summary>
    public MatchOrderType? OrderType { get; init; }

    /// <summary>New position for the player; null when unchanged.</summary>
    public MatchOrdersRole? NewPositionId { get; init; }

    /// <summary>New behaviour for the player.</summary>
    public MatchBehaviour? NewPositionBehaviour { get; init; }
}
