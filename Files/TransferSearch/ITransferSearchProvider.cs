namespace i28511.Hattrick.ApiTrick.Files.TransferSearch;

/// <summary>Provider for the transfersearch file: players on the transfer market.</summary>
public interface ITransferSearchProvider
{
    /// <summary>Gets the transfersearch data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The transfersearch data.</returns>
    Task<TransferSearchData> GetTransferSearchAsync(GetTransferSearchRequest request, CancellationToken cancellationToken = default);
}
