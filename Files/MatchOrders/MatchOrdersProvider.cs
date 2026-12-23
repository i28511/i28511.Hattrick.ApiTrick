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

    /// <inheritdoc/>
    public async Task<MatchOrdersSetResult> SetMatchOrderAsync(SetMatchOrderRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<MatchOrdersSetResult>(request, cancellationToken).ConfigureAwait(false)).Data;
    }

    /// <inheritdoc/>
    public async Task<MatchOrdersRatingsPrediction> PredictRatingsAsync(PredictRatingsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<MatchOrdersRatingsPrediction>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
