namespace i28511.Hattrick.ApiTrick.Files.AllianceDetails;

/// <summary>Default implementation of <see cref="IAllianceDetailsProvider"/>.</summary>
public sealed class AllianceDetailsProvider : IAllianceDetailsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public AllianceDetailsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<AllianceDetailsData> GetAllianceDetailsAsync(
        GetAllianceDetailsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<AllianceDetailsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
