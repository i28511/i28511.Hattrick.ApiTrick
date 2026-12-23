namespace i28511.Hattrick.ApiTrick.Files.TransfersTeam;

/// <summary>Request for the transfersteam file: the transfer history of a team.</summary>
public sealed record GetTransfersTeamRequest : HattrickRequest
{
    internal override string FileName => "transfersteam";

    /// <summary>Team ID. Null uses the authenticated user's primary team.</summary>
    [QueryParameter("teamID")]
    public long? TeamId { get; init; }

    /// <summary>Page of the transfer list, starting at 1. Null returns the first page.</summary>
    [QueryParameter("pageIndex")]
    public int? PageIndex { get; init; }
}
