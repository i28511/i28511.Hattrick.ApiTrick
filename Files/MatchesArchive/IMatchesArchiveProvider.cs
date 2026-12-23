namespace i28511.Hattrick.ApiTrick.Files.MatchesArchive;

/// <summary>Provider for the matchesarchive file (a team's past matches).</summary>
public interface IMatchesArchiveProvider
{
    /// <summary>Gets the matchesarchive data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The matchesarchive data.</returns>
    Task<MatchesArchiveData> GetMatchesArchiveAsync(GetMatchesArchiveRequest request, CancellationToken cancellationToken = default);
}
