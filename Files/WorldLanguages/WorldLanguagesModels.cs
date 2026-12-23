namespace i28511.Hattrick.ApiTrick.Files.WorldLanguages;

/// <summary>worldlanguages: the languages available in Hattrick.</summary>
public sealed record WorldLanguagesData
{
    /// <summary>The languages.</summary>
    public required IReadOnlyList<WorldLanguagesLanguage> Languages { get; init; }
}

/// <summary>A language.</summary>
public sealed record WorldLanguagesLanguage(int LanguageId, string? LanguageName);
