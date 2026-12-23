namespace i28511.Hattrick.ApiTrick.Files.TournamentDetails;

/// <summary>Default implementation of <see cref="ITournamentDetailsProvider"/>.</summary>
public sealed class TournamentDetailsProvider : ITournamentDetailsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public TournamentDetailsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<TournamentDetailsData> GetTournamentDetailsAsync(
        GetTournamentDetailsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<TournamentDetailsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
