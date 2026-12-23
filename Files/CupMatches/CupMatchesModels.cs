namespace i28511.Hattrick.ApiTrick.Files.CupMatches;

/// <summary>cupmatches: the matches of a cup round.</summary>
public sealed record CupMatchesData
{
    /// <summary>Cup ID.</summary>
    public required long CupId { get; init; }

    /// <summary>Season.</summary>
    public int? CupSeason { get; init; }

    /// <summary>Cup round.</summary>
    public int? CupRound { get; init; }

    /// <summary>Cup name.</summary>
    public string? CupName { get; init; }

    /// <summary>The matches of the round.</summary>
    public required IReadOnlyList<CupMatchesMatch> Matches { get; init; }
}

/// <summary>A cup match.</summary>
public sealed record CupMatchesMatch
{
    /// <summary>Match ID.</summary>
    public required long MatchId { get; init; }

    /// <summary>When the match is played.</summary>
    public DateTime? MatchDate { get; init; }

    /// <summary>Home team.</summary>
    public CupMatchesTeam? HomeTeam { get; init; }

    /// <summary>Away team.</summary>
    public CupMatchesTeam? AwayTeam { get; init; }

    /// <summary>The result; null when not available (for example, not played yet).</summary>
    public CupMatchesResult? MatchResult { get; init; }
}

/// <summary>A team in a cup match.</summary>
public sealed record CupMatchesTeam(long TeamId, string? TeamName);

/// <summary>The result of a cup match.</summary>
public sealed record CupMatchesResult(int? HomeGoals, int? AwayGoals);
