namespace i28511.Hattrick.ApiTrick.Files.PlayerEvents;

/// <summary>Request for the playerevents file: the history events of a player.</summary>
public sealed record GetPlayerEventsRequest : HattrickRequest
{
    internal override string FileName => "playerevents";

    /// <summary>Player ID (mandatory for CHPP).</summary>
    [QueryParameter("playerID")]
    public long? PlayerId { get; init; }
}
