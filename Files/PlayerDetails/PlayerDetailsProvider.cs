namespace i28511.Hattrick.ApiTrick.Files.PlayerDetails;

/// <summary>Default implementation of <see cref="IPlayerDetailsProvider"/>.</summary>
public sealed class PlayerDetailsProvider : IPlayerDetailsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public PlayerDetailsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<PlayerDetailsData> GetPlayerDetailsAsync(GetPlayerDetailsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<PlayerDetailsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }

    /// <inheritdoc/>
    public async Task<PlayerDetailsData> PlaceBidAsync(PlaceBidRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<PlayerDetailsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
