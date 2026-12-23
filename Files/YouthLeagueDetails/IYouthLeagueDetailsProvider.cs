namespace i28511.Hattrick.ApiTrick.Files.YouthLeagueDetails;

/// <summary>Provider for youthleaguedetails data.</summary>
public interface IYouthLeagueDetailsProvider
{
    /// <summary>Gets a youth league and its table.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The youthleaguedetails data.</returns>
    Task<YouthLeagueDetailsData> GetYouthLeagueDetailsAsync(
        GetYouthLeagueDetailsRequest request,
        CancellationToken cancellationToken = default);
}
