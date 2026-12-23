namespace i28511.Hattrick.ApiTrick.Files.CurrentBids;

/// <summary>Default implementation of <see cref="ICurrentBidsProvider"/>.</summary>
public sealed class CurrentBidsProvider : ICurrentBidsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public CurrentBidsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<CurrentBidsData> GetCurrentBidsAsync(GetCurrentBidsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<CurrentBidsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
