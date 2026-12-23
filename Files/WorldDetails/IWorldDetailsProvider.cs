namespace i28511.Hattrick.ApiTrick.Files.WorldDetails;

/// <summary>
/// Provider for worlddetails data.
/// </summary>
public interface IWorldDetailsProvider
{
    /// <summary>
    /// Gets the details of the leagues (countries) of the world.
    /// </summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The worlddetails data.</returns>
    Task<WorldDetailsData> GetWorldDetailsAsync(
        GetWorldDetailsRequest request,
        CancellationToken cancellationToken = default);
}
