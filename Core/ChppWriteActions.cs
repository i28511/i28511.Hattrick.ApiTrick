using i28511.Hattrick.OAuth.Models;

namespace i28511.Hattrick.ApiTrick.Core;

/// <summary>A CHPP action that changes the user's game.</summary>
/// <param name="FileName">The CHPP file.</param>
/// <param name="ActionType">The <c>actionType</c> parameter.</param>
/// <param name="RequiredScope">The extended permission the access token needs, or null when none is needed.</param>
/// <param name="UsesPost">Whether the action sends a signed POST with a form body.</param>
public sealed record ChppWriteAction(string FileName, string ActionType, OAuthScope? RequiredScope, bool UsesPost = false);

/// <summary>
/// The write actions ApiTrick supports, with the extended permission each one needs. Check
/// <see cref="ChppWriteAction.RequiredScope"/> against the token's permissions (IOAuthService.CheckTokenAsync)
/// before calling the action, and request the missing scopes when authorizing the user. When the token
/// lacks the permission, Hattrick answers HTTP 401 and ApiTrick throws <see cref="InsufficientPermissionException"/>.
/// </summary>
public static class ChppWriteActions
{
    /// <summary>training: set the training type, intensity and stamina share.</summary>
    public static ChppWriteAction SetTraining { get; } = new("training", "setTraining", OAuthScope.SetTraining);

    /// <summary>playerdetails: bid on a player on the transfer list.</summary>
    public static ChppWriteAction PlaceBid { get; } = new("playerdetails", "placeBid", OAuthScope.PlaceBid);

    /// <summary>matchorders: send the lineup and orders of a match (POST).</summary>
    public static ChppWriteAction SetMatchOrder { get; } = new("matchorders", "setmatchorder", OAuthScope.SetMatchOrder, UsesPost: true);

    /// <summary>matchorders: predict the ratings of a lineup without saving it (POST, no permission needed).</summary>
    public static ChppWriteAction PredictRatings { get; } = new("matchorders", "predictratings", null, UsesPost: true);

    /// <summary>challenges: challenge a team to a friendly.</summary>
    public static ChppWriteAction Challenge { get; } = new("challenges", "challenge", OAuthScope.ManageChallenges);

    /// <summary>challenges: accept a challenge.</summary>
    public static ChppWriteAction AcceptChallenge { get; } = new("challenges", "accept", OAuthScope.ManageChallenges);

    /// <summary>challenges: decline a challenge.</summary>
    public static ChppWriteAction DeclineChallenge { get; } = new("challenges", "decline", OAuthScope.ManageChallenges);

    /// <summary>challenges: withdraw a challenge the user made.</summary>
    public static ChppWriteAction WithdrawChallenge { get; } = new("challenges", "withdraw", OAuthScope.ManageChallenges);

    /// <summary>live: add a match to the user's live list (no permission needed).</summary>
    public static ChppWriteAction AddLiveMatch { get; } = new("live", "addMatch", null);

    /// <summary>live: remove a match from the user's live list (no permission needed).</summary>
    public static ChppWriteAction DeleteLiveMatch { get; } = new("live", "deleteMatch", null);

    /// <summary>youthplayerlist: unlock the skills the youth coach can reveal.</summary>
    public static ChppWriteAction UnlockYouthSkills { get; } = new("youthplayerlist", "unlockskills", OAuthScope.ManageYouthPlayers);

    /// <summary>Every supported write action.</summary>
    public static IReadOnlyList<ChppWriteAction> All { get; } =
    [
        SetTraining, PlaceBid, SetMatchOrder, PredictRatings, Challenge, AcceptChallenge, DeclineChallenge,
        WithdrawChallenge, AddLiveMatch, DeleteLiveMatch, UnlockYouthSkills
    ];

    /// <summary>Finds the action for a file and <c>actionType</c>, or null.</summary>
    public static ChppWriteAction? Find(string fileName, string actionType) =>
        All.FirstOrDefault(a =>
            a.FileName.Equals(fileName, StringComparison.OrdinalIgnoreCase)
            && a.ActionType.Equals(actionType, StringComparison.OrdinalIgnoreCase));

    /// <summary>The extended permission an action needs, or null (e.g. <c>RequiredScope("training", "setTraining")</c> is <c>set_training</c>).</summary>
    public static OAuthScope? RequiredScope(string fileName, string actionType) => Find(fileName, actionType)?.RequiredScope;
}
