namespace i28511.Hattrick.ApiTrick.Files.Matches;

/// <summary>Provider for the matches file (the team's recent and upcoming matches).</summary>
public interface IMatchesProvider
{
    /// <summary>Gets the matches data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The matches data.</returns>
    Task<MatchesData> GetMatchesAsync(GetMatchesRequest request, CancellationToken cancellationToken = default);
}
