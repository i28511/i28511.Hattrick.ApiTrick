namespace i28511.Hattrick.ApiTrick.Files.ArenaDetails;

/// <summary>Default implementation of <see cref="IArenaDetailsProvider"/>.</summary>
public sealed class ArenaDetailsProvider : IArenaDetailsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public ArenaDetailsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<ArenaDetailsData> GetArenaDetailsAsync(GetArenaDetailsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<ArenaDetailsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
