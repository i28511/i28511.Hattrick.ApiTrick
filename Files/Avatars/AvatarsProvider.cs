namespace i28511.Hattrick.ApiTrick.Files.Avatars;

/// <summary>Default implementation of <see cref="IAvatarsProvider"/>.</summary>
public sealed class AvatarsProvider : IAvatarsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public AvatarsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<AvatarsData> GetAvatarsAsync(GetAvatarsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<AvatarsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
