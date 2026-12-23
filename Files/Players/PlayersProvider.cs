namespace i28511.Hattrick.ApiTrick.Files.Players;

/// <summary>Default implementation of <see cref="IPlayersProvider"/>.</summary>
public sealed class PlayersProvider : IPlayersProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public PlayersProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<PlayersData> GetPlayersAsync(GetPlayersRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<PlayersData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
