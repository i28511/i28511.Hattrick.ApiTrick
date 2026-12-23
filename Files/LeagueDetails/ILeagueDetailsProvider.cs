namespace i28511.Hattrick.ApiTrick.Files.LeagueDetails;

/// <summary>
/// Provider for leaguedetails data.
/// </summary>
public interface ILeagueDetailsProvider
{
    /// <summary>
    /// Gets the details and table of a league unit (series).
    /// </summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The leaguedetails data.</returns>
    Task<LeagueDetailsData> GetLeagueDetailsAsync(
        GetLeagueDetailsRequest request,
        CancellationToken cancellationToken = default);
}
