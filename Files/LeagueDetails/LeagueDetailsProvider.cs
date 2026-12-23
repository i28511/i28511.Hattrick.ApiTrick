namespace i28511.Hattrick.ApiTrick.Files.LeagueDetails;

/// <summary>Default implementation of <see cref="ILeagueDetailsProvider"/>.</summary>
public sealed class LeagueDetailsProvider : ILeagueDetailsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public LeagueDetailsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<LeagueDetailsData> GetLeagueDetailsAsync(
        GetLeagueDetailsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<LeagueDetailsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
