namespace i28511.Hattrick.ApiTrick.Files.TeamDetails;

/// <summary>
/// Default implementation of the team details provider.
/// </summary>
public sealed class TeamDetailsProvider : ITeamDetailsProvider
{
    private readonly IHattrickApiClient _client;

    /// <inheritdoc/>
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

        var response = await _client.ExecuteAsync<TeamDetailsData>(request, cancellationToken);

        if (response.IsError)
        {
            throw new HattrickApiException(response.Error!);
        }

        return response.Data!;
    }
}
