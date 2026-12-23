namespace i28511.Hattrick.ApiTrick.Files.Economy;

/// <summary>Default implementation of <see cref="IEconomyProvider"/>.</summary>
public sealed class EconomyProvider : IEconomyProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public EconomyProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<EconomyData> GetEconomyAsync(GetEconomyRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<EconomyData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
