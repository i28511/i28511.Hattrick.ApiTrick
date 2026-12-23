namespace i28511.Hattrick.ApiTrick.Files.TeamDetails;

/// <summary>Default implementation of <see cref="ITeamDetailsProvider"/>.</summary>
public sealed class TeamDetailsProvider : ITeamDetailsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public TeamDetailsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<TeamDetailsData> GetTeamDetailsAsync(
        GetTeamDetailsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<TeamDetailsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
