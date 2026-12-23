namespace i28511.Hattrick.ApiTrick.Files.WorldDetails;

/// <summary>Default implementation of <see cref="IWorldDetailsProvider"/>.</summary>
public sealed class WorldDetailsProvider : IWorldDetailsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public WorldDetailsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<WorldDetailsData> GetWorldDetailsAsync(
        GetWorldDetailsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<WorldDetailsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
