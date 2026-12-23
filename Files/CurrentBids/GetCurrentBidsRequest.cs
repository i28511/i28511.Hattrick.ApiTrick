namespace i28511.Hattrick.ApiTrick.Files.CurrentBids;

/// <summary>Request for the CHPP file <c>currentbids</c>.</summary>
public sealed record GetCurrentBidsRequest : HattrickRequest
{
    internal override string FileName => "currentbids";

    /// <summary>The team to read. Null reads the user's primary team.</summary>
    [QueryParameter("teamId")]
    public long? TeamId { get; init; }
}
