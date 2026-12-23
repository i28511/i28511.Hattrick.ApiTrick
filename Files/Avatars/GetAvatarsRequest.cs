namespace i28511.Hattrick.ApiTrick.Files.Avatars;

/// <summary>Request for the CHPP file <c>avatars</c>.</summary>
public sealed record GetAvatarsRequest : HattrickRequest
{
    internal override string FileName => "avatars";

    /// <summary>The team to read. Null reads the user's primary team. Only the user's own teams are allowed.</summary>
    [QueryParameter("teamID")]
    public long? TeamId { get; init; }
}
