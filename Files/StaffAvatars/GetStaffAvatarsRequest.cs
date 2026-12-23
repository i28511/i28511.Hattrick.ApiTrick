namespace i28511.Hattrick.ApiTrick.Files.StaffAvatars;

/// <summary>Request for the CHPP file <c>staffavatars</c>.</summary>
public sealed record GetStaffAvatarsRequest : HattrickRequest
{
    internal override string FileName => "staffavatars";

    /// <summary>The team to read. Null reads the user's primary team.</summary>
    [QueryParameter("teamID")]
    public long? TeamId { get; init; }
}
