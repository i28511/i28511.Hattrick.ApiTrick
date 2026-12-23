namespace i28511.Hattrick.ApiTrick.Files.YouthLeagueFixtures;

/// <summary>youthleaguefixtures: the matches of a youth league season.</summary>
public sealed record YouthLeagueFixturesData
{
    /// <summary>Youth league ID.</summary>
    public required long YouthLeagueId { get; init; }

    /// <summary>Youth league name.</summary>
    public string? YouthLeagueName { get; init; }

    /// <summary>Youth league type code.</summary>
    public int? YouthLeagueType { get; init; }

    /// <summary>Season.</summary>
    public int? Season { get; init; }

    /// <summary>Last match round played.</summary>
    public int? LastMatchRound { get; init; }

    /// <summary>Number of teams in the league.</summary>
    public int? NrOfTeamsInLeague { get; init; }

    /// <summary>The matches of the season.</summary>
    public required IReadOnlyList<YouthLeagueFixturesMatch> Matches { get; init; }
}

/// <summary>A youth league match.</summary>
public sealed record YouthLeagueFixturesMatch
{
    /// <summary>Youth match ID.</summary>
    public required long MatchId { get; init; }

    /// <summary>Match round.</summary>
    public int? MatchRound { get; init; }

    /// <summary>Status as CHPP sends it (<c>FINISHED</c>, <c>UPCOMING</c>, <c>ONGOING</c>).</summary>
    public string? Status { get; init; }

    /// <summary>Home youth team ID.</summary>
    public long? HomeTeamId { get; init; }

    /// <summary>Home youth team name.</summary>
    public string? HomeTeamName { get; init; }

    /// <summary>Away youth team ID.</summary>
    public long? AwayTeamId { get; init; }

    /// <summary>Away youth team name.</summary>
    public string? AwayTeamName { get; init; }

    /// <summary>Match date.</summary>
    public DateTime? MatchDate { get; init; }

    /// <summary>Home goals (finished matches only).</summary>
    public int? HomeGoals { get; init; }

    /// <summary>Away goals (finished matches only).</summary>
    public int? AwayGoals { get; init; }
}
