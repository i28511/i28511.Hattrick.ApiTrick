namespace i28511.Hattrick.ApiTrick.Files.NationalTeamDetails;

/// <summary>Default implementation of <see cref="INationalTeamDetailsProvider"/>.</summary>
public sealed class NationalTeamDetailsProvider : INationalTeamDetailsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public NationalTeamDetailsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<NationalTeamDetailsData> GetNationalTeamDetailsAsync(
        GetNationalTeamDetailsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<NationalTeamDetailsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
