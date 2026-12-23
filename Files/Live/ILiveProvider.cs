namespace i28511.Hattrick.ApiTrick.Files.Live;

/// <summary>Provider for the live file (the matches followed live).</summary>
public interface ILiveProvider
{
    /// <summary>Gets the live data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The live data.</returns>
    Task<LiveData> GetLiveAsync(GetLiveRequest request, CancellationToken cancellationToken = default);
}
