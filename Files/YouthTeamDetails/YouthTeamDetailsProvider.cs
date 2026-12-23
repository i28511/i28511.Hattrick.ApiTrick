namespace i28511.Hattrick.ApiTrick.Files.YouthTeamDetails;

/// <summary>Default implementation of <see cref="IYouthTeamDetailsProvider"/>.</summary>
public sealed class YouthTeamDetailsProvider : IYouthTeamDetailsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public YouthTeamDetailsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<YouthTeamDetailsData> GetYouthTeamDetailsAsync(
        GetYouthTeamDetailsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<YouthTeamDetailsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
