namespace i28511.Hattrick.ApiTrick.Files.TransfersPlayer;

/// <summary>Provider for the transfersplayer file: the transfer history of a player.</summary>
public interface ITransfersPlayerProvider
{
    /// <summary>Gets the transfersplayer data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The transfersplayer data.</returns>
    Task<TransfersPlayerData> GetTransfersPlayerAsync(GetTransfersPlayerRequest request, CancellationToken cancellationToken = default);
}
