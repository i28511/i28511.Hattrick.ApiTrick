namespace i28511.Hattrick.ApiTrick.Files.StaffList;

/// <summary>Request for the CHPP file <c>stafflist</c>.</summary>
public sealed record GetStaffListRequest : HattrickRequest
{
    internal override string FileName => "stafflist";

    /// <summary>The team to read. Null reads the user's primary team.</summary>
    [QueryParameter("teamID")]
    public long? TeamId { get; init; }
}
