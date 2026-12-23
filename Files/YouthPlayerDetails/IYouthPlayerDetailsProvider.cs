namespace i28511.Hattrick.ApiTrick.Files.YouthPlayerDetails;

/// <summary>Provider for youthplayerdetails data.</summary>
public interface IYouthPlayerDetailsProvider
{
    /// <summary>Gets the details of a youth player.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The youth player details.</returns>
    Task<YouthPlayerDetailsData> GetYouthPlayerDetailsAsync(
        GetYouthPlayerDetailsRequest request,
        CancellationToken cancellationToken = default);
}
