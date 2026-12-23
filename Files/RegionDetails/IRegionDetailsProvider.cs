namespace i28511.Hattrick.ApiTrick.Files.RegionDetails;

/// <summary>
/// Provider for regiondetails data.
/// </summary>
public interface IRegionDetailsProvider
{
    /// <summary>
    /// Gets the details of a region.
    /// </summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The regiondetails data.</returns>
    Task<RegionDetailsData> GetRegionDetailsAsync(
        GetRegionDetailsRequest request,
        CancellationToken cancellationToken = default);
}
