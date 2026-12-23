namespace i28511.Hattrick.ApiTrick.Files.YouthPlayerList;

/// <summary>Provider for youthplayerlist data.</summary>
public interface IYouthPlayerListProvider
{
    /// <summary>Gets the players of the user's youth academy.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The youth player list.</returns>
    Task<YouthPlayerListData> GetYouthPlayerListAsync(
        GetYouthPlayerListRequest request,
        CancellationToken cancellationToken = default);
}
