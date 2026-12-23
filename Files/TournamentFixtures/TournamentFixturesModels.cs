namespace i28511.Hattrick.ApiTrick.Files.TournamentFixtures;

/// <summary>tournamentfixtures: the matches of a tournament.</summary>
public sealed record TournamentFixturesData
{
    /// <summary>Tournament ID, when the response includes it.</summary>
    public long? TournamentId { get; init; }

    /// <summary>Tournament season, when the response includes it.</summary>
    public int? Season { get; init; }

    /// <summary>The matches (empty when the tournament has none to show).</summary>
    public required IReadOnlyList<TournamentFixturesMatch> Matches { get; init; }
}

/// <summary>A tournament match.</summary>
public sealed record TournamentFixturesMatch
{
    /// <summary>Match ID.</summary>
    public long? MatchId { get; init; }

    /// <summary>Home team ID.</summary>
    public long? HomeTeamId { get; init; }

    /// <summary>Home team name.</summary>
    public string? HomeTeamName { get; init; }

    /// <summary>Away team ID.</summary>
    public long? AwayTeamId { get; init; }

    /// <summary>Away team name.</summary>
    public string? AwayTeamName { get; init; }

    /// <summary>When the match is played.</summary>
    public DateTime? MatchDate { get; init; }

    /// <summary>Group number.</summary>
    public int? Group { get; init; }

    /// <summary>Match round.</summary>
    public int? MatchRound { get; init; }

    /// <summary>Goals of the home team (once played).</summary>
    public int? HomeGoals { get; init; }

    /// <summary>Goals of the away team (once played).</summary>
    public int? AwayGoals { get; init; }

    /// <summary>Match status code.</summary>
    public int? Status { get; init; }
}
