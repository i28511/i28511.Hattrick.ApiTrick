using i28511.Hattrick.OAuth.Models;

namespace i28511.Hattrick.ApiTrick.Core;

/// <summary>A CHPP action that changes the user's game.</summary>
/// <param name="FileName">The CHPP file.</param>
/// <param name="ActionType">The <c>actionType</c> parameter.</param>
/// <param name="RequiredScope">The extended permission the access token needs, or null when none is needed.</param>
public sealed record ChppWriteAction(string FileName, string ActionType, OAuthScope? RequiredScope);

/// <summary>
/// The write actions ApiTrick supports, with the extended permission each one needs. Check
/// <see cref="ChppWriteAction.RequiredScope"/> against the token's permissions (IOAuthService.CheckTokenAsync)
/// before calling the action, and request missing scopes when authorizing the user.
/// </summary>
public static class ChppWriteActions
{
    /// <summary>CHPP error codes Hattrick returns when the token lacks the extended permission.</summary>
    internal static readonly IReadOnlySet<int> PermissionErrorCodes = new HashSet<int>();

    /// <summary>Every supported write action.</summary>
    public static IReadOnlyList<ChppWriteAction> All { get; } = [];

    /// <summary>Finds the action for a file and <c>actionType</c>, or null.</summary>
    public static ChppWriteAction? Find(string fileName, string actionType) =>
        All.FirstOrDefault(a =>
            a.FileName.Equals(fileName, StringComparison.OrdinalIgnoreCase)
            && a.ActionType.Equals(actionType, StringComparison.OrdinalIgnoreCase));

    /// <summary>Whether a CHPP error means the token lacks an extended permission.</summary>
    internal static bool IsPermissionError(HattrickError error) => PermissionErrorCodes.Contains(error.Code);
}
