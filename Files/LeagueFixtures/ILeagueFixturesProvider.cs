namespace i28511.Hattrick.ApiTrick.Files.LeagueFixtures;

/// <summary>
/// Provider for leaguefixtures data.
/// </summary>
public interface ILeagueFixturesProvider
{
    /// <summary>
    /// Gets the fixtures of a league unit for a season.
    /// </summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The leaguefixtures data.</returns>
    Task<LeagueFixturesData> GetLeagueFixturesAsync(
        GetLeagueFixturesRequest request,
        CancellationToken cancellationToken = default);
}
