namespace i28511.Hattrick.ApiTrick.Files.HofPlayers;

/// <summary>Default implementation of <see cref="IHofPlayersProvider"/>.</summary>
public sealed class HofPlayersProvider : IHofPlayersProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public HofPlayersProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<HofPlayersData> GetHofPlayersAsync(GetHofPlayersRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<HofPlayersData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
