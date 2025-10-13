namespace i28511.Hattrick.ApiTrick.Files.TeamDetails;

/// <summary>
/// Provider for team details data.
/// </summary>
public interface ITeamDetailsProvider
{
    /// <summary>
    /// Gets team details for a user or team.
    /// </summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The team details data.</returns>
    Task<TeamDetailsData> GetTeamDetailsAsync(
        GetTeamDetailsRequest request,
        CancellationToken cancellationToken = default);
}
