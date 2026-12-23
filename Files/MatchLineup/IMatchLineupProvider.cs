namespace i28511.Hattrick.ApiTrick.Files.MatchLineup;

/// <summary>Provider for the matchlineup file (a team's lineup in one match).</summary>
public interface IMatchLineupProvider
{
    /// <summary>Gets the matchlineup data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The matchlineup data.</returns>
    Task<MatchLineupData> GetMatchLineupAsync(GetMatchLineupRequest request, CancellationToken cancellationToken = default);
}
