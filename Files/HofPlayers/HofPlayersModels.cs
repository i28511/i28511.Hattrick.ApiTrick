namespace i28511.Hattrick.ApiTrick.Files.HofPlayers;

/// <summary>hofplayers: the players in a team's Hall of Fame.</summary>
public sealed record HofPlayersData
{
    /// <summary>The Hall of Fame players.</summary>
    public required IReadOnlyList<HofPlayersPlayer> Players { get; init; }
}

/// <summary>A Hall of Fame player.</summary>
public sealed record HofPlayersPlayer
{
    /// <summary>Player ID.</summary>
    public required long PlayerId { get; init; }

    /// <summary>First name.</summary>
    public string? FirstName { get; init; }

    /// <summary>Nickname.</summary>
    public string? NickName { get; init; }

    /// <summary>Last name.</summary>
    public string? LastName { get; init; }

    /// <summary>Current age in years.</summary>
    public int? Age { get; init; }

    /// <summary>Next birthday.</summary>
    public DateTime? NextBirthday { get; init; }

    /// <summary>Country ID.</summary>
    public int? CountryId { get; init; }

    /// <summary>When the player arrived at the club.</summary>
    public DateTime? ArrivalDate { get; init; }

    /// <summary>Expert type code (the role the player is remembered for).</summary>
    public int? ExpertType { get; init; }

    /// <summary>When the player entered the Hall of Fame.</summary>
    public DateTime? HofDate { get; init; }

    /// <summary>Age when the player entered the Hall of Fame.</summary>
    public int? HofAge { get; init; }

    /// <summary>Matches played for the club.</summary>
    public int? MatchesInClub { get; init; }

    /// <summary>Best match rating (stars).</summary>
    public decimal? BestPerformanceValue { get; init; }

    /// <summary>Times the player was the training match hero.</summary>
    public int? NoOfTimesTrainingMatchHero { get; init; }

    /// <summary>Days with the club.</summary>
    public int? FaithfulToTheClub { get; init; }

    /// <summary>Clean sheets kept.</summary>
    public int? NoOfCleanSheet { get; init; }
}
