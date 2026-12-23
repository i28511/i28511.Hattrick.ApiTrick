namespace i28511.Hattrick.ApiTrick.Files.WorldCup;

/// <summary>worldcup: the groups, matches and rounds of a World Cup.</summary>
public sealed record WorldCupData
{
    /// <summary>Cup ID.</summary>
    public long? CupId { get; init; }

    /// <summary>Season.</summary>
    public int? Season { get; init; }

    /// <summary>Match round requested or current.</summary>
    public int? MatchRound { get; init; }

    /// <summary>The group tables, one entry per team (<c>WorldCupScores</c>; filled by the groups view).</summary>
    public required IReadOnlyList<WorldCupGroupTeam> Scores { get; init; }

    /// <summary>The matches (filled by the matches view).</summary>
    public required IReadOnlyList<WorldCupMatch> Matches { get; init; }

    /// <summary>The rounds of the cup and when they start.</summary>
    public required IReadOnlyList<WorldCupRound> Rounds { get; init; }
}

/// <summary>A national team in a World Cup group table.</summary>
public sealed record WorldCupGroupTeam
{
    /// <summary>National team ID.</summary>
    public long? TeamId { get; init; }

    /// <summary>National team name.</summary>
    public string? TeamName { get; init; }

    /// <summary>Group (cup series unit) ID.</summary>
    public long? CupSeriesUnitId { get; init; }

    /// <summary>Group name.</summary>
    public string? CupSeriesUnitName { get; init; }

    /// <summary>Position in the group.</summary>
    public int? Position { get; init; }

    /// <summary>Matches played.</summary>
    public int? MatchesPlayed { get; init; }

    /// <summary>Goals scored.</summary>
    public int? GoalsFor { get; init; }

    /// <summary>Goals conceded.</summary>
    public int? GoalsAgainst { get; init; }

    /// <summary>Points.</summary>
    public int? Points { get; init; }
}

/// <summary>A World Cup match.</summary>
public sealed record WorldCupMatch
{
    /// <summary>Match ID.</summary>
    public long? MatchId { get; init; }

    /// <summary>Match round.</summary>
    public int? MatchRound { get; init; }

    /// <summary>Group (cup series unit) ID.</summary>
    public long? CupSeriesUnitId { get; init; }

    /// <summary>Group name.</summary>
    public string? CupSeriesUnitName { get; init; }

    /// <summary>Home team.</summary>
    public WorldCupTeam? HomeTeam { get; init; }

    /// <summary>Away team.</summary>
    public WorldCupTeam? AwayTeam { get; init; }

    /// <summary>Match date.</summary>
    public DateTime? MatchDate { get; init; }

    /// <summary>Home goals, once played.</summary>
    public int? HomeGoals { get; init; }

    /// <summary>Away goals, once played.</summary>
    public int? AwayGoals { get; init; }
}

/// <summary>A team of a World Cup match.</summary>
public sealed record WorldCupTeam(long? TeamId, string? TeamName);

/// <summary>A round of the World Cup.</summary>
public sealed record WorldCupRound(int? MatchRound, DateTime? StartDate);
