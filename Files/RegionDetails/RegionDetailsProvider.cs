namespace i28511.Hattrick.ApiTrick.Files.RegionDetails;

/// <summary>Default implementation of <see cref="IRegionDetailsProvider"/>.</summary>
public sealed class RegionDetailsProvider : IRegionDetailsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public RegionDetailsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<RegionDetailsData> GetRegionDetailsAsync(
        GetRegionDetailsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<RegionDetailsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
