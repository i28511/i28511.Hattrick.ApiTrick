namespace i28511.Hattrick.ApiTrick.Files.WorldLanguages;

/// <summary>
/// Provider for worldlanguages data.
/// </summary>
public interface IWorldLanguagesProvider
{
    /// <summary>
    /// Gets the languages available in Hattrick.
    /// </summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The worldlanguages data.</returns>
    Task<WorldLanguagesData> GetWorldLanguagesAsync(
        GetWorldLanguagesRequest request,
        CancellationToken cancellationToken = default);
}
