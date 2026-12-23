namespace i28511.Hattrick.ApiTrick.Files.Live;

/// <summary>Provider for the live file (the matches followed live).</summary>
public interface ILiveProvider
{
    /// <summary>Gets the live data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The live data.</returns>
    Task<LiveData> GetLiveAsync(GetLiveRequest request, CancellationToken cancellationToken = default);

    /// <summary>Adds a match to the live list and returns the list (no permission needed).</summary>
    Task<LiveData> AddMatchAsync(AddLiveMatchRequest request, CancellationToken cancellationToken = default);

    /// <summary>Removes a match from the live list and returns the list (no permission needed).</summary>
    Task<LiveData> DeleteMatchAsync(DeleteLiveMatchRequest request, CancellationToken cancellationToken = default);
}
