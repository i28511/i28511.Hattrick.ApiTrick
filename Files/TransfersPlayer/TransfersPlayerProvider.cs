namespace i28511.Hattrick.ApiTrick.Files.TransfersPlayer;

/// <summary>Default implementation of <see cref="ITransfersPlayerProvider"/>.</summary>
public sealed class TransfersPlayerProvider : ITransfersPlayerProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public TransfersPlayerProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<TransfersPlayerData> GetTransfersPlayerAsync(GetTransfersPlayerRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<TransfersPlayerData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
