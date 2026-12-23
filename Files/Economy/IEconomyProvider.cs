namespace i28511.Hattrick.ApiTrick.Files.Economy;

/// <summary>Provider for the CHPP file <c>economy</c>.</summary>
public interface IEconomyProvider
{
    /// <summary>Reads <c>economy</c>.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The parsed data.</returns>
    Task<EconomyData> GetEconomyAsync(GetEconomyRequest request, CancellationToken cancellationToken = default);
}
