namespace i28511.Hattrick.ApiTrick.Files.Translations;

/// <summary>
/// Provider for translations data.
/// </summary>
public interface ITranslationsProvider
{
    /// <summary>
    /// Gets the translated texts of a language.
    /// </summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The translations data.</returns>
    Task<TranslationsData> GetTranslationsAsync(
        GetTranslationsRequest request,
        CancellationToken cancellationToken = default);
}
