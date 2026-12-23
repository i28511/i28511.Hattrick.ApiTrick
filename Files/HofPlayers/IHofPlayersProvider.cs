namespace i28511.Hattrick.ApiTrick.Files.HofPlayers;

/// <summary>Provider for the CHPP file <c>hofplayers</c>.</summary>
public interface IHofPlayersProvider
{
    /// <summary>Reads <c>hofplayers</c>.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The parsed data.</returns>
    Task<HofPlayersData> GetHofPlayersAsync(GetHofPlayersRequest request, CancellationToken cancellationToken = default);
}
