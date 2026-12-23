namespace i28511.Hattrick.ApiTrick.Files.Supporters;

/// <summary>Request for the CHPP file <c>supporters</c>.</summary>
public sealed record GetSupportersRequest : HattrickRequest
{
    internal override string FileName => "supporters";

    /// <summary>What to read. Null uses the CHPP default (the teams the user supports).</summary>
    public SupportersAction? Action { get; init; }

    /// <summary>The <c>actionType</c> sent to CHPP, derived from <see cref="Action"/>.</summary>
    [QueryParameter("actionType")]
    public string? ActionType => Action switch
    {
        null => null,
        SupportersAction.SupportedTeams => "supportedteams",
        SupportersAction.MySupporters => "mysupporters",
        _ => throw new ArgumentOutOfRangeException(nameof(Action), Action, "Unknown supporters action.")
    };

    /// <summary>The user whose supported teams to read (<see cref="SupportersAction.SupportedTeams"/>). Null reads the authenticated user.</summary>
    [QueryParameter("userID")]
    public long? UserId { get; init; }

    /// <summary>The team whose supporters to read (<see cref="SupportersAction.MySupporters"/>). Null reads the user's primary team.</summary>
    [QueryParameter("teamID")]
    public long? TeamId { get; init; }

    /// <summary>Zero-based page to read.</summary>
    [QueryParameter("pageIndex")]
    public int? PageIndex { get; init; }

    /// <summary>Number of items per page.</summary>
    [QueryParameter("pageSize")]
    public int? PageSize { get; init; }
}

/// <summary>The read actions of the supporters file.</summary>
public enum SupportersAction
{
    /// <summary>The teams a user supports (<c>supportedteams</c>).</summary>
    SupportedTeams,

    /// <summary>The supporters of a team (<c>mysupporters</c>).</summary>
    MySupporters
}
