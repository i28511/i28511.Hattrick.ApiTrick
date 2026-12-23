namespace i28511.Hattrick.ApiTrick.Files.MatchOrders;

/// <summary>Provider for the matchorders file (the orders for an upcoming match).</summary>
public interface IMatchOrdersProvider
{
    /// <summary>Gets the matchorders data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The matchorders data.</returns>
    Task<MatchOrdersData> GetMatchOrdersAsync(GetMatchOrdersRequest request, CancellationToken cancellationToken = default);

    /// <summary>Sends the lineup and orders of a match (write action, signed POST, needs <c>set_matchorder</c>).</summary>
    /// <exception cref="InsufficientPermissionException">The access token lacks <c>set_matchorder</c>.</exception>
    Task<MatchOrdersSetResult> SetMatchOrderAsync(SetMatchOrderRequest request, CancellationToken cancellationToken = default);

    /// <summary>Predicts the ratings of a lineup without saving it (signed POST with the lineup; no permission needed).</summary>
    Task<MatchOrdersRatingsPrediction> PredictRatingsAsync(PredictRatingsRequest request, CancellationToken cancellationToken = default);
}
