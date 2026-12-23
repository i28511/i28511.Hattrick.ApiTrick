namespace i28511.Hattrick.ApiTrick.Files.MatchOrders;

/// <summary>Provider for the matchorders file (the orders for an upcoming match).</summary>
public interface IMatchOrdersProvider
{
    /// <summary>Gets the matchorders data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The matchorders data.</returns>
    Task<MatchOrdersData> GetMatchOrdersAsync(GetMatchOrdersRequest request, CancellationToken cancellationToken = default);
}
