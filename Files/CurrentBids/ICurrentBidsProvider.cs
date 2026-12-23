namespace i28511.Hattrick.ApiTrick.Files.CurrentBids;

/// <summary>Provider for the CHPP file <c>currentbids</c>.</summary>
public interface ICurrentBidsProvider
{
    /// <summary>Reads <c>currentbids</c>.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The parsed data.</returns>
    Task<CurrentBidsData> GetCurrentBidsAsync(GetCurrentBidsRequest request, CancellationToken cancellationToken = default);
}
