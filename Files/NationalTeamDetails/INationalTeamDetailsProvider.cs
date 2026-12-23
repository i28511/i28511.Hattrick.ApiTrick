namespace i28511.Hattrick.ApiTrick.Files.NationalTeamDetails;

/// <summary>
/// Provider for nationalteamdetails data.
/// </summary>
public interface INationalTeamDetailsProvider
{
    /// <summary>
    /// Gets the details of a national team.
    /// </summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The nationalteamdetails data.</returns>
    Task<NationalTeamDetailsData> GetNationalTeamDetailsAsync(
        GetNationalTeamDetailsRequest request,
        CancellationToken cancellationToken = default);
}
