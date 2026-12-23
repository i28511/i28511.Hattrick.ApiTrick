namespace i28511.Hattrick.ApiTrick.Files.TournamentDetails;

/// <summary>Provider for the tournamentdetails file.</summary>
public interface ITournamentDetailsProvider
{
    /// <summary>Gets the tournamentdetails data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The tournamentdetails data.</returns>
    Task<TournamentDetailsData> GetTournamentDetailsAsync(GetTournamentDetailsRequest request, CancellationToken cancellationToken = default);
}
