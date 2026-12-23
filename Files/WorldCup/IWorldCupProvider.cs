namespace i28511.Hattrick.ApiTrick.Files.WorldCup;

/// <summary>
/// Provider for worldcup data.
/// </summary>
public interface IWorldCupProvider
{
    /// <summary>
    /// Gets the groups or matches of a World Cup.
    /// </summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The worldcup data.</returns>
    Task<WorldCupData> GetWorldCupAsync(
        GetWorldCupRequest request,
        CancellationToken cancellationToken = default);
}
