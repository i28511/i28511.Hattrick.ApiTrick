namespace i28511.Hattrick.ApiTrick.Files.YouthPlayerDetails;

/// <summary>Default implementation of <see cref="IYouthPlayerDetailsProvider"/>.</summary>
public sealed class YouthPlayerDetailsProvider : IYouthPlayerDetailsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public YouthPlayerDetailsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<YouthPlayerDetailsData> GetYouthPlayerDetailsAsync(
        GetYouthPlayerDetailsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<YouthPlayerDetailsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
