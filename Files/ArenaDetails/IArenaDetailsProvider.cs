namespace i28511.Hattrick.ApiTrick.Files.ArenaDetails;

/// <summary>Provider for the CHPP file <c>arenadetails</c>.</summary>
public interface IArenaDetailsProvider
{
    /// <summary>Reads <c>arenadetails</c>.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The parsed data.</returns>
    Task<ArenaDetailsData> GetArenaDetailsAsync(GetArenaDetailsRequest request, CancellationToken cancellationToken = default);
}
