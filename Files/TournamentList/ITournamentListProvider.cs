namespace i28511.Hattrick.ApiTrick.Files.TournamentList;

/// <summary>Provider for the tournamentlist file.</summary>
public interface ITournamentListProvider
{
    /// <summary>Gets the tournamentlist data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The tournamentlist data.</returns>
    Task<TournamentListData> GetTournamentListAsync(GetTournamentListRequest request, CancellationToken cancellationToken = default);
}
