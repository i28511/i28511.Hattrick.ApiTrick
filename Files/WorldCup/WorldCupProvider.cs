namespace i28511.Hattrick.ApiTrick.Files.WorldCup;

/// <summary>Default implementation of <see cref="IWorldCupProvider"/>.</summary>
public sealed class WorldCupProvider : IWorldCupProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public WorldCupProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<WorldCupData> GetWorldCupAsync(
        GetWorldCupRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<WorldCupData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
