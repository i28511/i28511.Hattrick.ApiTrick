namespace i28511.Hattrick.ApiTrick.Files.WorldLanguages;

/// <summary>Default implementation of <see cref="IWorldLanguagesProvider"/>.</summary>
public sealed class WorldLanguagesProvider : IWorldLanguagesProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public WorldLanguagesProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<WorldLanguagesData> GetWorldLanguagesAsync(
        GetWorldLanguagesRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<WorldLanguagesData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
