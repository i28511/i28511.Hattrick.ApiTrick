namespace i28511.Hattrick.ApiTrick.Files.Players;

/// <summary>Provider for the players file: the players of a team.</summary>
public interface IPlayersProvider
{
    /// <summary>Gets the players data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The players data.</returns>
    Task<PlayersData> GetPlayersAsync(GetPlayersRequest request, CancellationToken cancellationToken = default);
}
