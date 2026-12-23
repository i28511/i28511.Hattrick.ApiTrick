namespace i28511.Hattrick.ApiTrick.Files.Live;

/// <summary>Default implementation of <see cref="ILiveProvider"/>.</summary>
public sealed class LiveProvider : ILiveProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public LiveProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<LiveData> GetLiveAsync(GetLiveRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<LiveData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }

    /// <inheritdoc/>
    public async Task<LiveData> AddMatchAsync(AddLiveMatchRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<LiveData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }

    /// <inheritdoc/>
    public async Task<LiveData> DeleteMatchAsync(DeleteLiveMatchRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<LiveData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
