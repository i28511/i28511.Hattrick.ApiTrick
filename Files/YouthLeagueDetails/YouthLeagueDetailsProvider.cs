namespace i28511.Hattrick.ApiTrick.Files.YouthLeagueDetails;

/// <summary>Default implementation of <see cref="IYouthLeagueDetailsProvider"/>.</summary>
public sealed class YouthLeagueDetailsProvider : IYouthLeagueDetailsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public YouthLeagueDetailsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<YouthLeagueDetailsData> GetYouthLeagueDetailsAsync(
        GetYouthLeagueDetailsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<YouthLeagueDetailsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
