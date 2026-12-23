using i28511.Hattrick.ApiTrick.Enums;

namespace i28511.Hattrick.ApiTrick.Files.WorldDetails;

/// <summary>worlddetails: the leagues (countries) of the Hattrick world.</summary>
public sealed record WorldDetailsData
{
    /// <summary>The leagues.</summary>
    public required IReadOnlyList<WorldDetailsLeague> Leagues { get; init; }
}

/// <summary>A league (a country in Hattrick).</summary>
public sealed record WorldDetailsLeague
{
    /// <summary>League ID.</summary>
    public required long LeagueId { get; init; }

    /// <summary>League name.</summary>
    public string? LeagueName { get; init; }

    /// <summary>Current season of the league.</summary>
    public int? Season { get; init; }

    /// <summary>Difference between the league's season number and the global (Swedish) season.</summary>
    public int? SeasonOffset { get; init; }

    /// <summary>Current league match round.</summary>
    public int? MatchRound { get; init; }

    /// <summary>Short name.</summary>
    public string? ShortName { get; init; }

    /// <summary>Continent.</summary>
    public string? Continent { get; init; }

    /// <summary>Zone (part of the continent).</summary>
    public string? ZoneName { get; init; }

    /// <summary>English name.</summary>
    public string? EnglishName { get; init; }

    /// <summary>League system ID.</summary>
    public int? LeagueSystemId { get; init; }

    /// <summary>Main language ID of the league.</summary>
    public int? LanguageId { get; init; }

    /// <summary>Main language name of the league.</summary>
    public string? LanguageName { get; init; }

    /// <summary>The country, or null when not available (for example for international leagues).</summary>
    public WorldDetailsCountry? Country { get; init; }

    /// <summary>The cups of the league.</summary>
    public required IReadOnlyList<WorldDetailsCup> Cups { get; init; }

    /// <summary>National team ID.</summary>
    public long? NationalTeamId { get; init; }

    /// <summary>U21 (U20) national team ID.</summary>
    public long? U20TeamId { get; init; }

    /// <summary>Number of active teams.</summary>
    public int? ActiveTeams { get; init; }

    /// <summary>Number of active users.</summary>
    public int? ActiveUsers { get; init; }

    /// <summary>Number of users waiting for a team.</summary>
    public int? WaitingUsers { get; init; }

    /// <summary>Total number of teams.</summary>
    public int? TotalTeams { get; init; }

    /// <summary>Number of foreign owners.</summary>
    public int? NumberOfForeignOwners { get; init; }

    /// <summary>Maximum percentage of foreign owners allowed.</summary>
    public int? MaxPercentageOfForeignOwners { get; init; }

    /// <summary>Next training update.</summary>
    public DateTime? TrainingDate { get; init; }

    /// <summary>Next economy update.</summary>
    public DateTime? EconomyDate { get; init; }

    /// <summary>Next cup match date.</summary>
    public DateTime? CupMatchDate { get; init; }

    /// <summary>Next league match date.</summary>
    public DateTime? SeriesMatchDate { get; init; }

    /// <summary>Next run of update sequence 1.</summary>
    public DateTime? Sequence1 { get; init; }

    /// <summary>Next run of update sequence 2.</summary>
    public DateTime? Sequence2 { get; init; }

    /// <summary>Next run of update sequence 3.</summary>
    public DateTime? Sequence3 { get; init; }

    /// <summary>Next run of update sequence 5.</summary>
    public DateTime? Sequence5 { get; init; }

    /// <summary>Next run of update sequence 7.</summary>
    public DateTime? Sequence7 { get; init; }

    /// <summary>Number of league levels (divisions).</summary>
    public int? NumberOfLevels { get; init; }
}

/// <summary>The country of a league.</summary>
public sealed record WorldDetailsCountry
{
    /// <summary>Country ID.</summary>
    public required long CountryId { get; init; }

    /// <summary>Country name.</summary>
    public string? CountryName { get; init; }

    /// <summary>Currency name (for example €).</summary>
    public string? CurrencyName { get; init; }

    /// <summary>Currency rate against the Swedish krona used internally by Hattrick.</summary>
    public decimal? CurrencyRate { get; init; }

    /// <summary>ISO country code.</summary>
    public string? CountryCode { get; init; }

    /// <summary>Date format used in the country (for example DD-MM-YYYY).</summary>
    public string? DateFormat { get; init; }

    /// <summary>Time format used in the country (for example hh:mm).</summary>
    public string? TimeFormat { get; init; }

    /// <summary>The regions (only when requested with includeRegions).</summary>
    public required IReadOnlyList<WorldDetailsRegion> Regions { get; init; }
}

/// <summary>A region of a country.</summary>
public sealed record WorldDetailsRegion(long RegionId, string? RegionName);

/// <summary>A cup of a league.</summary>
public sealed record WorldDetailsCup
{
    /// <summary>Cup ID.</summary>
    public required long CupId { get; init; }

    /// <summary>Cup name.</summary>
    public string? CupName { get; init; }

    /// <summary>League level of a divisional cup, 0 for the cups of the whole league.</summary>
    public int? CupLeagueLevel { get; init; }

    /// <summary>Cup level (national, challenger or consolation).</summary>
    public CupLevel? CupLevel { get; init; }

    /// <summary>Index of the cup within its level (for challenger cups: 1 emerald, 2 ruby, 3 sapphire).</summary>
    public int? CupLevelIndex { get; init; }

    /// <summary>Current match round of the cup.</summary>
    public int? MatchRound { get; init; }

    /// <summary>Match rounds left.</summary>
    public int? MatchRoundsLeft { get; init; }
}
