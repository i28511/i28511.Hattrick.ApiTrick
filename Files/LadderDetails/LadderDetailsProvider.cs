namespace i28511.Hattrick.ApiTrick.Files.LadderDetails;

/// <summary>Default implementation of <see cref="ILadderDetailsProvider"/>.</summary>
public sealed class LadderDetailsProvider : ILadderDetailsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public LadderDetailsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<LadderDetailsData> GetLadderDetailsAsync(
        GetLadderDetailsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<LadderDetailsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
