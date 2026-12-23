namespace i28511.Hattrick.ApiTrick.Files.Alliances;

/// <summary>Default implementation of <see cref="IAlliancesProvider"/>.</summary>
public sealed class AlliancesProvider : IAlliancesProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public AlliancesProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<AlliancesData> GetAlliancesAsync(
        GetAlliancesRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<AlliancesData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
