namespace i28511.Hattrick.ApiTrick.Files.TournamentList;

/// <summary>Default implementation of <see cref="ITournamentListProvider"/>.</summary>
public sealed class TournamentListProvider : ITournamentListProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public TournamentListProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<TournamentListData> GetTournamentListAsync(
        GetTournamentListRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<TournamentListData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
