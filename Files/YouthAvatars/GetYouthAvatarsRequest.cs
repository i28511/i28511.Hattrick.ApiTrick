namespace i28511.Hattrick.ApiTrick.Files.YouthAvatars;

/// <summary>Request for youthavatars: the avatars of the players of a youth team.</summary>
public sealed record GetYouthAvatarsRequest : HattrickRequest
{
    internal override string FileName => "youthavatars";

    /// <summary>Youth team ID. If null, returns the authenticated user's youth team.</summary>
    [QueryParameter("youthTeamId")]
    public long? YouthTeamId { get; init; }
}
