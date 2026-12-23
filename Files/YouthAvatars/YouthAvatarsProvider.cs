namespace i28511.Hattrick.ApiTrick.Files.YouthAvatars;

/// <summary>Default implementation of <see cref="IYouthAvatarsProvider"/>.</summary>
public sealed class YouthAvatarsProvider : IYouthAvatarsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public YouthAvatarsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<YouthAvatarsData> GetYouthAvatarsAsync(
        GetYouthAvatarsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<YouthAvatarsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
