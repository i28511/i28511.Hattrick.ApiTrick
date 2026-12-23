namespace i28511.Hattrick.ApiTrick.Files.TournamentFixtures;

/// <summary>Provider for the tournamentfixtures file.</summary>
public interface ITournamentFixturesProvider
{
    /// <summary>Gets the tournamentfixtures data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The tournamentfixtures data.</returns>
    Task<TournamentFixturesData> GetTournamentFixturesAsync(GetTournamentFixturesRequest request, CancellationToken cancellationToken = default);
}
