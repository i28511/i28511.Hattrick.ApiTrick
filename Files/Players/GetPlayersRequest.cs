namespace i28511.Hattrick.ApiTrick.Files.Players;

/// <summary>Request for the players file: the players of a team.</summary>
public sealed record GetPlayersRequest : HattrickRequest
{
    internal override string FileName => "players";

    /// <summary>
    /// What to list: <see cref="PlayersActionTypes.View"/> (current players, the default),
    /// <see cref="PlayersActionTypes.ViewOldies"/> (former players) or
    /// <see cref="PlayersActionTypes.ViewOldCoaches"/> (former coaches). Null uses the CHPP default.
    /// </summary>
    [QueryParameter("actionType")]
    public string? ActionType { get; init; }

    /// <summary>Team ID. Null lists the authenticated user's primary team.</summary>
    [QueryParameter("teamID")]
    public long? TeamId { get; init; }

    /// <summary>Sort order of the players, as CHPP names it. Null uses the CHPP default.</summary>
    [QueryParameter("orderBy")]
    public string? OrderBy { get; init; }

    /// <summary>Whether to include each player's last match (<see cref="PlayersPlayer.LastMatch"/>).</summary>
    [QueryParameter("includeMatchInfo")]
    public bool? IncludeMatchInfo { get; init; }
}

/// <summary>Values of <see cref="GetPlayersRequest.ActionType"/>.</summary>
public static class PlayersActionTypes
{
    /// <summary>Current players of the team.</summary>
    public const string View = "view";

    /// <summary>Former players of the team.</summary>
    public const string ViewOldies = "viewOldies";

    /// <summary>Former coaches of the team.</summary>
    public const string ViewOldCoaches = "viewOldCoaches";
}
