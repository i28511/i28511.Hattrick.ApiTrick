namespace i28511.Hattrick.ApiTrick.Files.Translations;

/// <summary>
/// Request for the translated texts of a language.
/// </summary>
public sealed record GetTranslationsRequest : HattrickRequest
{
    internal override string FileName => "translations";

    /// <summary>
    /// Language ID (see worldlanguages). If null, the authenticated user's language is used.
    /// </summary>
    [QueryParameter("languageId")]
    public int? LanguageId { get; init; }
}
