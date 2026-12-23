namespace i28511.Hattrick.ApiTrick.Files.Translations;

/// <summary>translations: Hattrick's texts for the levels and denominations, in one language.</summary>
public sealed record TranslationsData
{
    /// <summary>Language ID.</summary>
    public int? LanguageId { get; init; }

    /// <summary>Language name.</summary>
    public string? LanguageName { get; init; }

    /// <summary>Skill names by skill type as CHPP names it (for example <c>Keeper</c>, <c>Playmaker</c>, <c>LeaderShip</c>).</summary>
    public required IReadOnlyDictionary<string, string> SkillNames { get; init; }

    /// <summary>Skill level denominations by level (0 = non-existent, then upward).</summary>
    public required IReadOnlyDictionary<int, string> SkillLevels { get; init; }

    /// <summary>Skill sub-level denominations by fraction (0, 0.25, 0.5, 0.75).</summary>
    public required IReadOnlyDictionary<decimal, string> SkillSubLevels { get; init; }

    /// <summary>Player specialties by specialty code.</summary>
    public required TranslationsTextGroup<int> PlayerSpecialties { get; init; }

    /// <summary>Player agreeability levels.</summary>
    public required TranslationsTextGroup<int> PlayerAgreeability { get; init; }

    /// <summary>Player aggressiveness levels (<c>PlayerAgressiveness</c> in the XML).</summary>
    public required TranslationsTextGroup<int> PlayerAggressiveness { get; init; }

    /// <summary>Player honesty levels.</summary>
    public required TranslationsTextGroup<int> PlayerHonesty { get; init; }

    /// <summary>Tactic types by tactic code.</summary>
    public required TranslationsTextGroup<int> TacticTypes { get; init; }

    /// <summary>Match positions by position type as CHPP names it (for example <c>WingBack</c>).</summary>
    public required TranslationsTextGroup<string> MatchPositions { get; init; }

    /// <summary>Rating sectors by sector type as CHPP names it (for example <c>Midfield</c>, <c>RightDefense</c>).</summary>
    public required TranslationsTextGroup<string> RatingSectors { get; init; }

    /// <summary>Team attitudes (-1 = play it cool, 0 = normal, 1 = match of the season).</summary>
    public required TranslationsTextGroup<int> TeamAttitude { get; init; }

    /// <summary>Team spirit levels.</summary>
    public required TranslationsTextGroup<int> TeamSpirit { get; init; }

    /// <summary>Team confidence levels.</summary>
    public required TranslationsTextGroup<int> Confidence { get; init; }

    /// <summary>Training types by training code.</summary>
    public required TranslationsTextGroup<int> TrainingTypes { get; init; }

    /// <summary>Sponsor mood levels.</summary>
    public required TranslationsTextGroup<int> Sponsors { get; init; }

    /// <summary>Fan mood levels.</summary>
    public required TranslationsTextGroup<int> FanMood { get; init; }

    /// <summary>Fan expectations for a match.</summary>
    public required TranslationsTextGroup<int> FanMatchExpectations { get; init; }

    /// <summary>Fan expectations for the season.</summary>
    public required TranslationsTextGroup<int> FanSeasonExpectations { get; init; }

    /// <summary>League names, in the league's own language and in the requested language.</summary>
    public required IReadOnlyList<TranslationsLeagueName> LeagueNames { get; init; }
}

/// <summary>A labelled group of translated texts, keyed by code.</summary>
/// <typeparam name="TKey">The key type: the numeric code, or the type name CHPP uses.</typeparam>
public sealed record TranslationsTextGroup<TKey> where TKey : notnull
{
    /// <summary>The translated label of the group (for example "Specialty"), when sent.</summary>
    public string? Label { get; init; }

    /// <summary>The texts by key. Empty when the group is missing.</summary>
    public required IReadOnlyDictionary<TKey, string> Texts { get; init; }
}

/// <summary>The names of a league.</summary>
public sealed record TranslationsLeagueName
{
    /// <summary>League ID.</summary>
    public required long LeagueId { get; init; }

    /// <summary>Name in the league's own language.</summary>
    public string? LocalLeagueName { get; init; }

    /// <summary>Name in the requested language.</summary>
    public string? LanguageLeagueName { get; init; }
}
