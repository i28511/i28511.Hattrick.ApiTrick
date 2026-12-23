namespace i28511.Hattrick.ApiTrick.Files.YouthPlayerList;

/// <summary>Provider for youthplayerlist data.</summary>
public interface IYouthPlayerListProvider
{
    /// <summary>Gets the players of the academy given by <see cref="GetYouthPlayerListRequest.YouthTeamId"/>, or of the primary club's academy.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The youth player list.</returns>
    Task<YouthPlayerListData> GetYouthPlayerListAsync(
        GetYouthPlayerListRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Unlocks the youth skills the coach may reveal (write action, needs <c>manage_youthplayers</c>) and returns the players.</summary>
    /// <exception cref="InsufficientPermissionException">The access token lacks <c>manage_youthplayers</c>.</exception>
    Task<YouthPlayerListData> UnlockSkillsAsync(UnlockYouthSkillsRequest request, CancellationToken cancellationToken = default);
}
