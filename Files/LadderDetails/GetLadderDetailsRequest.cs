namespace i28511.Hattrick.ApiTrick.Files.LadderDetails;

/// <summary>Request for the ladderdetails file: the standings of a ladder.</summary>
public sealed record GetLadderDetailsRequest : HattrickRequest
{
    internal override string FileName => "ladderdetails";

    /// <summary>Ladder ID.</summary>
    [QueryParameter("ladderId")]
    public long? LadderId { get; init; }

    /// <summary>Team whose page of the standings is returned (by default the user's team).</summary>
    [QueryParameter("teamId")]
    public long? TeamId { get; init; }

    /// <summary>Number of teams per page.</summary>
    [QueryParameter("pageSize")]
    public int? PageSize { get; init; }

    /// <summary>Zero-based page of the standings.</summary>
    [QueryParameter("pageIndex")]
    public int? PageIndex { get; init; }
}
