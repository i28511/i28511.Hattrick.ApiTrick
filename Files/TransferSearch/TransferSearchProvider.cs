namespace i28511.Hattrick.ApiTrick.Files.TransferSearch;

/// <summary>Default implementation of <see cref="ITransferSearchProvider"/>.</summary>
public sealed class TransferSearchProvider : ITransferSearchProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public TransferSearchProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<TransferSearchData> GetTransferSearchAsync(GetTransferSearchRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<TransferSearchData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
