namespace i28511.Hattrick.ApiTrick.Files.NationalTeams;

/// <summary>
/// Provider for nationalteams data.
/// </summary>
public interface INationalTeamsProvider
{
    /// <summary>
    /// Gets the national teams and their cups.
    /// </summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The nationalteams data.</returns>
    Task<NationalTeamsData> GetNationalTeamsAsync(
        GetNationalTeamsRequest request,
        CancellationToken cancellationToken = default);
}
