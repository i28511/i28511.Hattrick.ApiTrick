namespace i28511.Hattrick.ApiTrick.Files.PlayerEvents;

/// <summary>Default implementation of <see cref="IPlayerEventsProvider"/>.</summary>
public sealed class PlayerEventsProvider : IPlayerEventsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public PlayerEventsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<PlayerEventsData> GetPlayerEventsAsync(GetPlayerEventsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<PlayerEventsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
