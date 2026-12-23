namespace i28511.Hattrick.ApiTrick.Files.AllianceDetails;

/// <summary>Provider for the alliancedetails file.</summary>
public interface IAllianceDetailsProvider
{
    /// <summary>Gets the alliancedetails data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The alliancedetails data.</returns>
    Task<AllianceDetailsData> GetAllianceDetailsAsync(GetAllianceDetailsRequest request, CancellationToken cancellationToken = default);
}
