namespace i28511.Hattrick.ApiTrick.Files.TransfersTeam;

/// <summary>Provider for the transfersteam file: the transfer history of a team.</summary>
public interface ITransfersTeamProvider
{
    /// <summary>Gets the transfersteam data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The transfersteam data.</returns>
    Task<TransfersTeamData> GetTransfersTeamAsync(GetTransfersTeamRequest request, CancellationToken cancellationToken = default);
}
