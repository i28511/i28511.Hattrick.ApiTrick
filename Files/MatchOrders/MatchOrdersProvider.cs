namespace i28511.Hattrick.ApiTrick.Files.MatchOrders;

/// <summary>Default implementation of <see cref="IMatchOrdersProvider"/>.</summary>
public sealed class MatchOrdersProvider : IMatchOrdersProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public MatchOrdersProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<MatchOrdersData> GetMatchOrdersAsync(GetMatchOrdersRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<MatchOrdersData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
