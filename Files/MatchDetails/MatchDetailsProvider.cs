namespace i28511.Hattrick.ApiTrick.Files.MatchDetails;

/// <summary>Default implementation of <see cref="IMatchDetailsProvider"/>.</summary>
public sealed class MatchDetailsProvider : IMatchDetailsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public MatchDetailsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<MatchDetailsData> GetMatchDetailsAsync(GetMatchDetailsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<MatchDetailsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
