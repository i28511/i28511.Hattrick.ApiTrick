namespace i28511.Hattrick.ApiTrick.Files.Fans;

/// <summary>Request for the CHPP file <c>fans</c>.</summary>
public sealed record GetFansRequest : HattrickRequest
{
    internal override string FileName => "fans";

    /// <summary>The team to read. Null reads the user's primary team.</summary>
    [QueryParameter("teamID")]
    public long? TeamId { get; init; }
}
