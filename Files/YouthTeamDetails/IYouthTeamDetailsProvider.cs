namespace i28511.Hattrick.ApiTrick.Files.YouthTeamDetails;

/// <summary>Provider for youthteamdetails data.</summary>
public interface IYouthTeamDetailsProvider
{
    /// <summary>Gets the details of a youth team.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The youth team details.</returns>
    Task<YouthTeamDetailsData> GetYouthTeamDetailsAsync(
        GetYouthTeamDetailsRequest request,
        CancellationToken cancellationToken = default);
}
