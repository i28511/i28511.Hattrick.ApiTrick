namespace i28511.Hattrick.ApiTrick.Files.Club;

/// <summary>Request for the CHPP file <c>club</c>.</summary>
public sealed record GetClubRequest : HattrickRequest
{
    internal override string FileName => "club";

    /// <summary>The team to read. Null reads the user's primary team.</summary>
    [QueryParameter("teamID")]
    public long? TeamId { get; init; }
}
