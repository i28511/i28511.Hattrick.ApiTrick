namespace i28511.Hattrick.ApiTrick.Files.LeagueFixtures;

/// <summary>leaguefixtures: the matches of a league unit (series) in a season.</summary>
public sealed record LeagueFixturesData
{
    /// <summary>League level unit (series) ID.</summary>
    public required long LeagueLevelUnitId { get; init; }

    /// <summary>Series name (for example IV.50).</summary>
    public string? LeagueLevelUnitName { get; init; }

    /// <summary>Season.</summary>
    public int? Season { get; init; }

    /// <summary>The matches of the season.</summary>
    public required IReadOnlyList<LeagueFixturesMatch> Matches { get; init; }
}

/// <summary>A league match.</summary>
public sealed record LeagueFixturesMatch
{
    /// <summary>Match ID.</summary>
    public required long MatchId { get; init; }

    /// <summary>Match round (1 to 14).</summary>
    public int? MatchRound { get; init; }

    /// <summary>Match status as CHPP sends it (<c>UPCOMING</c>, <c>ONGOING</c>, <c>FINISHED</c>).</summary>
    public string? Status { get; init; }

    /// <summary>Home team.</summary>
    public LeagueFixturesTeam? HomeTeam { get; init; }

    /// <summary>Away team.</summary>
    public LeagueFixturesTeam? AwayTeam { get; init; }

    /// <summary>Match date.</summary>
    public DateTime? MatchDate { get; init; }

    /// <summary>Home goals, once the match is played.</summary>
    public int? HomeGoals { get; init; }

    /// <summary>Away goals, once the match is played.</summary>
    public int? AwayGoals { get; init; }
}

/// <summary>A team of a league match.</summary>
public sealed record LeagueFixturesTeam(long TeamId, string? TeamName);
