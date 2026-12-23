using i28511.Hattrick.ApiTrick.Enums;
using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;

namespace i28511.Hattrick.ApiTrick.Files.MatchesArchive;

/// <summary>matchesarchive: a team's past matches in a period or season.</summary>
public sealed record MatchesArchiveData
{
    /// <summary>Whether the team is a youth team.</summary>
    public bool? IsYouth { get; init; }

    /// <summary>The team and its matches.</summary>
    public required MatchesArchiveTeam Team { get; init; }
}

/// <summary>The team whose matches are listed.</summary>
public sealed record MatchesArchiveTeam
{
    /// <summary>Team ID.</summary>
    public required long TeamId { get; init; }

    /// <summary>Team name.</summary>
    public string? TeamName { get; init; }

    /// <summary>Start of the period listed.</summary>
    public DateTime? FirstMatchDate { get; init; }

    /// <summary>End of the period listed.</summary>
    public DateTime? LastMatchDate { get; init; }

    /// <summary>The matches, oldest first.</summary>
    public required IReadOnlyList<MatchesArchiveMatch> Matches { get; init; }
}

/// <summary>A team taking part in a match.</summary>
/// <param name="TeamId">Team ID.</param>
/// <param name="TeamName">Team name.</param>
public sealed record MatchesArchiveMatchTeam(long TeamId, string? TeamName);

/// <summary>A past match.</summary>
public sealed record MatchesArchiveMatch
{
    /// <summary>Match ID.</summary>
    public required long MatchId { get; init; }

    /// <summary>Home team.</summary>
    public required MatchesArchiveMatchTeam HomeTeam { get; init; }

    /// <summary>Away team.</summary>
    public required MatchesArchiveMatchTeam AwayTeam { get; init; }

    /// <summary>Kick-off (Hattrick time).</summary>
    public DateTime? MatchDate { get; init; }

    /// <summary>Match type.</summary>
    public MatchType? MatchType { get; init; }

    /// <summary>Context of the match: the series, cup or tournament ID (0 when none).</summary>
    public long? MatchContextId { get; init; }

    /// <summary>The system the match belongs to.</summary>
    public SourceSystem? SourceSystem { get; init; }

    /// <summary>Special rules of the match.</summary>
    public MatchRuleType? MatchRule { get; init; }

    /// <summary>Cup ID, for cup matches (0 otherwise).</summary>
    public long? CupId { get; init; }

    /// <summary>Cup level, for cup matches.</summary>
    public CupLevel? CupLevel { get; init; }

    /// <summary>Cup level index, for challenger cups.</summary>
    public CupLevelIndex? CupLevelIndex { get; init; }

    /// <summary>Home goals.</summary>
    public int? HomeGoals { get; init; }

    /// <summary>Away goals.</summary>
    public int? AwayGoals { get; init; }
}
