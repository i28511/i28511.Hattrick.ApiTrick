namespace i28511.Hattrick.ApiTrick.Files.ManagerCompendium;

/// <summary>Default implementation of <see cref="IManagerCompendiumProvider"/>.</summary>
public sealed class ManagerCompendiumProvider : IManagerCompendiumProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public ManagerCompendiumProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<ManagerCompendiumData> GetManagerCompendiumAsync(GetManagerCompendiumRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<ManagerCompendiumData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
