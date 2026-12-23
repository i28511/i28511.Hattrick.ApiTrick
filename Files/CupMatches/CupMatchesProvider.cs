namespace i28511.Hattrick.ApiTrick.Files.CupMatches;

/// <summary>Default implementation of <see cref="ICupMatchesProvider"/>.</summary>
public sealed class CupMatchesProvider : ICupMatchesProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public CupMatchesProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<CupMatchesData> GetCupMatchesAsync(
        GetCupMatchesRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<CupMatchesData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
