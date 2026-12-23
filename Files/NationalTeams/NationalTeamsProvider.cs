namespace i28511.Hattrick.ApiTrick.Files.NationalTeams;

/// <summary>Default implementation of <see cref="INationalTeamsProvider"/>.</summary>
public sealed class NationalTeamsProvider : INationalTeamsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public NationalTeamsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<NationalTeamsData> GetNationalTeamsAsync(
        GetNationalTeamsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<NationalTeamsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
