namespace i28511.Hattrick.ApiTrick.Files.LadderList;

/// <summary>Provider for the ladderlist file.</summary>
public interface ILadderListProvider
{
    /// <summary>Gets the ladderlist data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The ladderlist data.</returns>
    Task<LadderListData> GetLadderListAsync(GetLadderListRequest request, CancellationToken cancellationToken = default);
}
