namespace i28511.Hattrick.ApiTrick.Files.NationalPlayers;

/// <summary>Provider for the nationalplayers file: the players of a national team.</summary>
public interface INationalPlayersProvider
{
    /// <summary>Gets the nationalplayers data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The nationalplayers data.</returns>
    Task<NationalPlayersData> GetNationalPlayersAsync(GetNationalPlayersRequest request, CancellationToken cancellationToken = default);
}
