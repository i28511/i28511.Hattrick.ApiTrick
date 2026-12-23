namespace i28511.Hattrick.ApiTrick.Files.LadderList;

/// <summary>Default implementation of <see cref="ILadderListProvider"/>.</summary>
public sealed class LadderListProvider : ILadderListProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public LadderListProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<LadderListData> GetLadderListAsync(
        GetLadderListRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<LadderListData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
