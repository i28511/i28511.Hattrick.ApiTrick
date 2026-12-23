namespace i28511.Hattrick.ApiTrick.Files.YouthPlayerList;

/// <summary>Default implementation of <see cref="IYouthPlayerListProvider"/>.</summary>
public sealed class YouthPlayerListProvider : IYouthPlayerListProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public YouthPlayerListProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<YouthPlayerListData> GetYouthPlayerListAsync(
        GetYouthPlayerListRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<YouthPlayerListData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }

    /// <inheritdoc/>
    public async Task<YouthPlayerListData> UnlockSkillsAsync(UnlockYouthSkillsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<YouthPlayerListData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
