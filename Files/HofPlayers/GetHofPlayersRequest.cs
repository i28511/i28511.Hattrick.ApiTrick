namespace i28511.Hattrick.ApiTrick.Files.HofPlayers;

/// <summary>Request for the CHPP file <c>hofplayers</c>.</summary>
public sealed record GetHofPlayersRequest : HattrickRequest
{
    internal override string FileName => "hofplayers";

    /// <summary>The team whose Hall of Fame to read. Null reads the user's primary team.</summary>
    [QueryParameter("teamID")]
    public long? TeamId { get; init; }
}
