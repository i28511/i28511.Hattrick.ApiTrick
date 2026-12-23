namespace i28511.Hattrick.ApiTrick.Files.PlayerDetails;

/// <summary>Provider for the playerdetails file: the details of one player.</summary>
public interface IPlayerDetailsProvider
{
    /// <summary>Gets the playerdetails data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The playerdetails data.</returns>
    Task<PlayerDetailsData> GetPlayerDetailsAsync(GetPlayerDetailsRequest request, CancellationToken cancellationToken = default);
}
