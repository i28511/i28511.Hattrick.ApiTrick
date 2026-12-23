namespace i28511.Hattrick.ApiTrick.Files.NationalPlayers;

/// <summary>Default implementation of <see cref="INationalPlayersProvider"/>.</summary>
public sealed class NationalPlayersProvider : INationalPlayersProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public NationalPlayersProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<NationalPlayersData> GetNationalPlayersAsync(GetNationalPlayersRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<NationalPlayersData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
