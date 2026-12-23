namespace i28511.Hattrick.ApiTrick.Files.YouthTeamDetails;

/// <summary>youthteamdetails: a youth academy.</summary>
public sealed record YouthTeamDetailsData
{
    /// <summary>The youth team.</summary>
    public required YouthTeamDetailsTeam YouthTeam { get; init; }
}

/// <summary>A youth team.</summary>
public sealed record YouthTeamDetailsTeam
{
    /// <summary>Youth team ID.</summary>
    public required long YouthTeamId { get; init; }

    /// <summary>Youth team name.</summary>
    public required string YouthTeamName { get; init; }

    /// <summary>Short team name.</summary>
    public string? ShortTeamName { get; init; }

    /// <summary>When the youth team was created.</summary>
    public DateTime? CreatedDate { get; init; }

    /// <summary>Owner user ID.</summary>
    public long? UserId { get; init; }

    /// <summary>Gender ID (1 male, 2 female).</summary>
    public int? GenderId { get; init; }

    /// <summary>League system ID.</summary>
    public int? LeagueSystemId { get; init; }

    /// <summary>Whether the youth team is playing a match right now.</summary>
    public bool? IsPlayingMatch { get; init; }

    /// <summary>Country of the youth team.</summary>
    public YouthTeamDetailsIdName? Country { get; init; }

    /// <summary>Region of the youth team.</summary>
    public YouthTeamDetailsIdName? Region { get; init; }

    /// <summary>Youth arena.</summary>
    public YouthTeamDetailsIdName? YouthArena { get; init; }

    /// <summary>Youth league the team plays in, or null when it has none.</summary>
    public YouthTeamDetailsLeague? YouthLeague { get; init; }

    /// <summary>Senior team that owns the youth team.</summary>
    public YouthTeamDetailsIdName? OwningTeam { get; init; }

    /// <summary>Youth player ID of the youth trainer.</summary>
    public long? YouthTrainerId { get; init; }

    /// <summary>Date of the next training match.</summary>
    public DateTime? NextTrainingMatchDate { get; init; }

    /// <summary>Youth scouts (only with <c>showScouts</c> for the user's own team).</summary>
    public required IReadOnlyList<YouthTeamDetailsScout> Scouts { get; init; }
}

/// <summary>An ID and a name.</summary>
/// <param name="Id">The ID.</param>
/// <param name="Name">The name.</param>
public sealed record YouthTeamDetailsIdName(long Id, string? Name);

/// <summary>A youth league.</summary>
/// <param name="YouthLeagueId">Youth league ID.</param>
/// <param name="YouthLeagueName">Youth league name.</param>
/// <param name="YouthLeagueStatus">Youth league status code.</param>
public sealed record YouthTeamDetailsLeague(long YouthLeagueId, string? YouthLeagueName, int? YouthLeagueStatus);

/// <summary>A youth scout.</summary>
public sealed record YouthTeamDetailsScout
{
    /// <summary>Scout ID.</summary>
    public long? ScoutId { get; init; }

    /// <summary>Scout name.</summary>
    public string? ScoutName { get; init; }

    /// <summary>Scout age.</summary>
    public int? Age { get; init; }

    /// <summary>Country the scout comes from.</summary>
    public YouthTeamDetailsIdName? Country { get; init; }

    /// <summary>Region the scout comes from.</summary>
    public YouthTeamDetailsIdName? Region { get; init; }

    /// <summary>Country where the scout is searching.</summary>
    public YouthTeamDetailsIdName? InCountry { get; init; }

    /// <summary>Region where the scout is searching.</summary>
    public YouthTeamDetailsIdName? InRegion { get; init; }

    /// <summary>Hall of fame player ID, when the scout is a former player.</summary>
    public long? HofPlayerId { get; init; }

    /// <summary>When the scout started travelling.</summary>
    public DateTime? TravelStartDate { get; init; }

    /// <summary>Travel length in days.</summary>
    public int? TravelLength { get; init; }

    /// <summary>Travel type code.</summary>
    public int? TravelType { get; init; }

    /// <summary>Youth player type the scout looks for (code).</summary>
    public int? YouthPlayerType { get; init; }
}
