using MatchType = i28511.Hattrick.ApiTrick.Enums.MatchType;

namespace i28511.Hattrick.ApiTrick.Files.Fans;

/// <summary>fans: the fan club, its mood and expectations.</summary>
public sealed record FansData
{
    /// <summary>Team ID.</summary>
    public required long TeamId { get; init; }

    /// <summary>Fan club ID (0 when the fan club has no ID).</summary>
    public long? FanclubId { get; init; }

    /// <summary>Fan club name.</summary>
    public string? FanclubName { get; init; }

    /// <summary>Current fan mood (numeric Hattrick scale).</summary>
    public int? FanMood { get; init; }

    /// <summary>Number of fan club members.</summary>
    public int? Members { get; init; }

    /// <summary>What the fans expect from the season (numeric Hattrick scale).</summary>
    public int? FanSeasonExpectation { get; init; }

    /// <summary>Recently played matches.</summary>
    public required IReadOnlyList<FansMatch> PlayedMatches { get; init; }

    /// <summary>Upcoming matches.</summary>
    public required IReadOnlyList<FansMatch> UpcomingMatches { get; init; }
}

/// <summary>A played or upcoming match with the fans' expectation.</summary>
public sealed record FansMatch
{
    /// <summary>Match ID.</summary>
    public required long MatchId { get; init; }

    /// <summary>Home team ID.</summary>
    public long? HomeTeamId { get; init; }

    /// <summary>Home team name.</summary>
    public string? HomeTeamName { get; init; }

    /// <summary>Away team ID.</summary>
    public long? AwayTeamId { get; init; }

    /// <summary>Away team name.</summary>
    public string? AwayTeamName { get; init; }

    /// <summary>Match date.</summary>
    public DateTime? MatchDate { get; init; }

    /// <summary>Match type.</summary>
    public MatchType? MatchType { get; init; }

    /// <summary>Home goals (played matches only).</summary>
    public int? HomeGoals { get; init; }

    /// <summary>Away goals (played matches only).</summary>
    public int? AwayGoals { get; init; }

    /// <summary>What the fans expected from the match (numeric Hattrick scale).</summary>
    public int? FanMatchExpectation { get; init; }

    /// <summary>Fan mood after the match (played matches only).</summary>
    public int? FanMoodAfterMatch { get; init; }

    /// <summary>Weather during the match (played matches only).</summary>
    public FansWeather? Weather { get; init; }

    /// <summary>Seats sold (played matches only).</summary>
    public int? SoldSeats { get; init; }
}

/// <summary>Match weather. Codes not listed are kept as numbers.</summary>
public enum FansWeather
{
    /// <summary>Rainy.</summary>
    Rainy = 0,

    /// <summary>Overcast.</summary>
    Overcast = 1,

    /// <summary>Partially cloudy.</summary>
    PartiallyCloudy = 2,

    /// <summary>Sunny.</summary>
    Sunny = 3
}
