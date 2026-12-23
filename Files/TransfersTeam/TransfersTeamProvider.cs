namespace i28511.Hattrick.ApiTrick.Files.TransfersTeam;

/// <summary>Default implementation of <see cref="ITransfersTeamProvider"/>.</summary>
public sealed class TransfersTeamProvider : ITransfersTeamProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public TransfersTeamProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<TransfersTeamData> GetTransfersTeamAsync(GetTransfersTeamRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<TransfersTeamData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
