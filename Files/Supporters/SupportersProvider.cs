namespace i28511.Hattrick.ApiTrick.Files.Supporters;

/// <summary>Default implementation of <see cref="ISupportersProvider"/>.</summary>
public sealed class SupportersProvider : ISupportersProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public SupportersProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<SupportersData> GetSupportersAsync(GetSupportersRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<SupportersData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
