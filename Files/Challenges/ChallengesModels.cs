namespace i28511.Hattrick.ApiTrick.Files.Challenges;

/// <summary>challenges: friendly challenges sent by the user and offers received.</summary>
public sealed record ChallengesData
{
    /// <summary>The team(s) and their challenges.</summary>
    public required IReadOnlyList<ChallengesTeam> Teams { get; init; }
}

/// <summary>A team and its challenges.</summary>
public sealed record ChallengesTeam
{
    /// <summary>Team ID.</summary>
    public required long TeamId { get; init; }

    /// <summary>Team name.</summary>
    public string? TeamName { get; init; }

    /// <summary>Challenges the team sent.</summary>
    public required IReadOnlyList<ChallengesChallenge> ChallengesByMe { get; init; }

    /// <summary>Challenges other teams sent to this team.</summary>
    public required IReadOnlyList<ChallengesChallenge> OffersByOthers { get; init; }
}

/// <summary>A friendly challenge.</summary>
public sealed record ChallengesChallenge
{
    /// <summary>ID of the friendly match the challenge creates.</summary>
    public required long TrainingMatchId { get; init; }

    /// <summary>When the match is played.</summary>
    public DateTime? MatchTime { get; init; }

    /// <summary>Friendly type (CHPP code: 0 normal, 1 cup rules, 2 international normal, 3 international cup rules).</summary>
    public int? FriendlyType { get; init; }

    /// <summary>The other team.</summary>
    public ChallengesOpponent? Opponent { get; init; }

    /// <summary>The arena of the match.</summary>
    public ChallengesArena? Arena { get; init; }

    /// <summary>The country of the arena.</summary>
    public ChallengesCountry? Country { get; init; }

    /// <summary>Whether the challenge was accepted.</summary>
    public bool? IsAgreed { get; init; }
}

/// <summary>The other team of a challenge.</summary>
/// <param name="TeamId">Team ID.</param>
/// <param name="TeamName">Team name.</param>
/// <param name="LogoUrl">Team logo URL.</param>
public sealed record ChallengesOpponent(long TeamId, string? TeamName, string? LogoUrl);

/// <summary>The arena of a challenge.</summary>
/// <param name="ArenaId">Arena ID.</param>
/// <param name="ArenaName">Arena name.</param>
public sealed record ChallengesArena(long ArenaId, string? ArenaName);

/// <summary>The country of a challenge's arena.</summary>
/// <param name="CountryId">Country ID.</param>
/// <param name="CountryName">Country name.</param>
public sealed record ChallengesCountry(int CountryId, string? CountryName);
