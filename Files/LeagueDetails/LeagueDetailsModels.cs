namespace i28511.Hattrick.ApiTrick.Files.LeagueDetails;

/// <summary>leaguedetails: a league unit (series) and its table.</summary>
public sealed record LeagueDetailsData
{
    /// <summary>League (country) ID.</summary>
    public long? LeagueId { get; init; }

    /// <summary>League (country) name.</summary>
    public string? LeagueName { get; init; }

    /// <summary>Level of the series (1 = top division).</summary>
    public int? LeagueLevel { get; init; }

    /// <summary>Number of levels in the league.</summary>
    public int? MaxLevel { get; init; }

    /// <summary>League level unit (series) ID.</summary>
    public required long LeagueLevelUnitId { get; init; }

    /// <summary>Series name (for example IV.50).</summary>
    public string? LeagueLevelUnitName { get; init; }

    /// <summary>Current match round.</summary>
    public int? CurrentMatchRound { get; init; }

    /// <summary>Rank of the series among the series of its level.</summary>
    public int? Rank { get; init; }

    /// <summary>The teams, in table order.</summary>
    public required IReadOnlyList<LeagueDetailsTeam> Teams { get; init; }
}

/// <summary>A team in the series table.</summary>
public sealed record LeagueDetailsTeam
{
    /// <summary>Owner user ID (0 for bot teams).</summary>
    public long? UserId { get; init; }

    /// <summary>Team ID.</summary>
    public required long TeamId { get; init; }

    /// <summary>Team name.</summary>
    public string? TeamName { get; init; }

    /// <summary>Position in the table.</summary>
    public int? Position { get; init; }

    /// <summary>Position change since the last round (0 = same, 1 = up, 2 = down).</summary>
    public int? PositionChange { get; init; }

    /// <summary>Matches played.</summary>
    public int? Matches { get; init; }

    /// <summary>Goals scored.</summary>
    public int? GoalsFor { get; init; }

    /// <summary>Goals conceded.</summary>
    public int? GoalsAgainst { get; init; }

    /// <summary>Points.</summary>
    public int? Points { get; init; }

    /// <summary>Matches won.</summary>
    public int? Won { get; init; }

    /// <summary>Matches drawn.</summary>
    public int? Draws { get; init; }

    /// <summary>Matches lost.</summary>
    public int? Lost { get; init; }
}
