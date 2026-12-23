namespace i28511.Hattrick.ApiTrick.Files.YouthLeagueDetails;

/// <summary>youthleaguedetails: a youth league and its table.</summary>
public sealed record YouthLeagueDetailsData
{
    /// <summary>Youth league ID.</summary>
    public required long YouthLeagueId { get; init; }

    /// <summary>Youth league name.</summary>
    public string? YouthLeagueName { get; init; }

    /// <summary>Youth league type code.</summary>
    public int? YouthLeagueType { get; init; }

    /// <summary>Current season of the youth league.</summary>
    public int? Season { get; init; }

    /// <summary>Last match round played.</summary>
    public int? LastMatchRound { get; init; }

    /// <summary>Number of teams in the league.</summary>
    public int? NrOfTeamsInLeague { get; init; }

    /// <summary>League system ID.</summary>
    public int? LeagueSystemId { get; init; }

    /// <summary>The league table.</summary>
    public required IReadOnlyList<YouthLeagueDetailsTeam> Teams { get; init; }
}

/// <summary>A row of the youth league table.</summary>
public sealed record YouthLeagueDetailsTeam
{
    /// <summary>Youth team ID.</summary>
    public required long TeamId { get; init; }

    /// <summary>Youth team name.</summary>
    public string? TeamName { get; init; }

    /// <summary>Position in the table.</summary>
    public int? Position { get; init; }

    /// <summary>Position change since the last round.</summary>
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
