using i28511.Hattrick.OAuth.Models;

namespace i28511.Hattrick.ApiTrick.Files.YouthPlayerList;

/// <summary>
/// Write action <c>youthplayerlist/unlockskills</c>: reveals the skills the youth coach may unlock and returns
/// the youth players with their details. Needs the extended permission <c>manage_youthplayers</c>
/// (<see cref="ChppWriteActions.UnlockYouthSkills"/>).
/// </summary>
public sealed record UnlockYouthSkillsRequest : HattrickRequest
{
    internal override string FileName => "youthplayerlist";

    internal override OAuthScope? RequiredScope => ChppWriteActions.UnlockYouthSkills.RequiredScope;

    /// <summary>The CHPP action: <c>unlockskills</c>.</summary>
    [QueryParameter("actionType")]
    public string ActionType => ChppWriteActions.UnlockYouthSkills.ActionType;

    /// <summary>Youth team ID. Null uses the user's youth team.</summary>
    [QueryParameter("youthTeamID")]
    public long? YouthTeamId { get; init; }

    /// <summary>Whether to include the scout call of each player.</summary>
    [QueryParameter("showScoutCall")]
    public bool? ShowScoutCall { get; init; }

    /// <summary>Whether to include each player's last match.</summary>
    [QueryParameter("showLastMatch")]
    public bool? ShowLastMatch { get; init; }
}
