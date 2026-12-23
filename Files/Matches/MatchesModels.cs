using i28511.Hattrick.ApiTrick.Enums;
using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;

namespace i28511.Hattrick.ApiTrick.Files.Matches;

/// <summary>matches: a team's recent and upcoming matches.</summary>
public sealed record MatchesData
{
    /// <summary>Whether the team is a youth team.</summary>
    public bool? IsYouth { get; init; }

    /// <summary>The team and its matches.</summary>
    public required MatchesTeam Team { get; init; }
}

/// <summary>The team whose matches are listed.</summary>
public sealed record MatchesTeam
{
    /// <summary>Team ID.</summary>
    public required long TeamId { get; init; }

    /// <summary>Team name.</summary>
    public string? TeamName { get; init; }

    /// <summary>Short team name.</summary>
    public string? ShortTeamName { get; init; }

    /// <summary>The team's league (country).</summary>
    public MatchesLeague? League { get; init; }

    /// <summary>The team's series.</summary>
    public MatchesLeagueLevelUnit? LeagueLevelUnit { get; init; }

    /// <summary>The matches, oldest first.</summary>
    public required IReadOnlyList<MatchesMatch> Matches { get; init; }
}

/// <summary>A league (country).</summary>
/// <param name="LeagueId">League ID.</param>
/// <param name="LeagueName">League name.</param>
public sealed record MatchesLeague(int LeagueId, string? LeagueName);

/// <summary>A series.</summary>
/// <param name="LeagueLevelUnitId">Series ID.</param>
/// <param name="LeagueLevelUnitName">Series name (for example IV.50).</param>
/// <param name="LeagueLevel">Division level (1 is the top).</param>
public sealed record MatchesLeagueLevelUnit(long LeagueLevelUnitId, string? LeagueLevelUnitName, int? LeagueLevel);

/// <summary>A team taking part in a match.</summary>
/// <param name="TeamId">Team ID.</param>
/// <param name="TeamName">Team name.</param>
/// <param name="ShortName">Short team name.</param>
public sealed record MatchesMatchTeam(long TeamId, string? TeamName, string? ShortName);

/// <summary>A match in the list.</summary>
public sealed record MatchesMatch
{
    /// <summary>Match ID.</summary>
    public required long MatchId { get; init; }

    /// <summary>Home team.</summary>
    public required MatchesMatchTeam HomeTeam { get; init; }

    /// <summary>Away team.</summary>
    public required MatchesMatchTeam AwayTeam { get; init; }

    /// <summary>Kick-off (Hattrick time).</summary>
    public DateTime? MatchDate { get; init; }

    /// <summary>The system the match belongs to.</summary>
    public SourceSystem? SourceSystem { get; init; }

    /// <summary>Match type.</summary>
    public MatchType? MatchType { get; init; }

    /// <summary>Context of the match: the series, cup or tournament ID (0 when none).</summary>
    public long? MatchContextId { get; init; }

    /// <summary>Cup level, for cup matches.</summary>
    public CupLevel? CupLevel { get; init; }

    /// <summary>Cup level index, for challenger cups.</summary>
    public CupLevelIndex? CupLevelIndex { get; init; }

    /// <summary>Home goals; null before the match is played.</summary>
    public int? HomeGoals { get; init; }

    /// <summary>Away goals; null before the match is played.</summary>
    public int? AwayGoals { get; init; }

    /// <summary>Match status; null when CHPP sends an unknown value (see <see cref="StatusText"/>).</summary>
    public MatchStatus? Status { get; init; }

    /// <summary>Match status as CHPP sends it (<c>UPCOMING</c>, <c>ONGOING</c>, <c>FINISHED</c>).</summary>
    public string? StatusText { get; init; }

    /// <summary>Press statement of the home team.</summary>
    public string? HomeStatement { get; init; }

    /// <summary>Press statement of the away team.</summary>
    public string? AwayStatement { get; init; }

    /// <summary>The fans' expectation for the match (the user's own matches).</summary>
    public int? FanMatchExpectation { get; init; }

    /// <summary>Whether orders were given (the user's upcoming matches).</summary>
    public bool? OrdersGiven { get; init; }
}
