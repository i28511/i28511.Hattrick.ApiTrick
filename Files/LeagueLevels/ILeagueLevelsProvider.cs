namespace i28511.Hattrick.ApiTrick.Files.LeagueLevels;

/// <summary>
/// Provider for leaguelevels data.
/// </summary>
public interface ILeagueLevelsProvider
{
    /// <summary>
    /// Gets the league levels of a country league.
    /// </summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The leaguelevels data.</returns>
    Task<LeagueLevelsData> GetLeagueLevelsAsync(
        GetLeagueLevelsRequest request,
        CancellationToken cancellationToken = default);
}
