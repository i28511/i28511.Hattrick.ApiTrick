namespace i28511.Hattrick.ApiTrick.Files.LeagueLevels;

/// <summary>Default implementation of <see cref="ILeagueLevelsProvider"/>.</summary>
public sealed class LeagueLevelsProvider : ILeagueLevelsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public LeagueLevelsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<LeagueLevelsData> GetLeagueLevelsAsync(
        GetLeagueLevelsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<LeagueLevelsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
