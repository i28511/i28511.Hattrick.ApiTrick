namespace i28511.Hattrick.ApiTrick.Files.WorldCup;

/// <summary>
/// Request for World Cup data: the group tables or the matches.
/// </summary>
public sealed record GetWorldCupRequest : HattrickRequest
{
    internal override string FileName => "worldcup";

    /// <summary>
    /// What to view; the groups by default. CHPP requires the action: without it the server answers HTTP 404.
    /// </summary>
    public WorldCupAction? Action { get; init; } = WorldCupAction.ViewGroups;

    /// <summary>The CHPP <c>actionType</c> parameter derived from <see cref="Action"/>.</summary>
    [QueryParameter("actionType")]
    public string? ActionType => Action switch
    {
        WorldCupAction.ViewGroups => "viewGroups",
        WorldCupAction.ViewMatches => "viewMatches",
        null => null,
        _ => throw new ArgumentOutOfRangeException(nameof(Action), Action, "Unknown World Cup action.")
    };

    /// <summary>
    /// Cup ID (the World Cup or the U21 World Cup). If null, the current senior World Cup.
    /// </summary>
    [QueryParameter("cupID")]
    public long? CupId { get; init; }

    /// <summary>
    /// Season. If null, the current season.
    /// </summary>
    [QueryParameter("season")]
    public int? Season { get; init; }

    /// <summary>
    /// Match round to view (with <see cref="WorldCupAction.ViewMatches"/>).
    /// </summary>
    [QueryParameter("matchRound")]
    public int? MatchRound { get; init; }

    /// <summary>
    /// Group (cup series unit) ID to restrict the result to.
    /// </summary>
    [QueryParameter("cupSeriesUnitID")]
    public long? CupSeriesUnitId { get; init; }
}

/// <summary>The view requested from the worldcup file.</summary>
public enum WorldCupAction
{
    /// <summary>The group tables (<c>viewGroups</c>).</summary>
    ViewGroups,

    /// <summary>The matches (<c>viewMatches</c>).</summary>
    ViewMatches
}
