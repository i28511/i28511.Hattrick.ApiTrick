namespace i28511.Hattrick.ApiTrick.Files.ArenaDetails;

/// <summary>Request for the CHPP file <c>arenadetails</c>.</summary>
public sealed record GetArenaDetailsRequest : HattrickRequest
{
    internal override string FileName => "arenadetails";

    /// <summary>The arena to read. Null reads the arena of the user's primary team.</summary>
    [QueryParameter("arenaID")]
    public long? ArenaId { get; init; }
}
