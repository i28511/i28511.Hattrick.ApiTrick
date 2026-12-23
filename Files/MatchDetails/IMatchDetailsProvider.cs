namespace i28511.Hattrick.ApiTrick.Files.MatchDetails;

/// <summary>Provider for the matchdetails file (the details and events of one match).</summary>
public interface IMatchDetailsProvider
{
    /// <summary>Gets the matchdetails data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The matchdetails data.</returns>
    Task<MatchDetailsData> GetMatchDetailsAsync(GetMatchDetailsRequest request, CancellationToken cancellationToken = default);
}
