namespace i28511.Hattrick.ApiTrick.Files.CupMatches;

/// <summary>Request for the cupmatches file: the matches of a cup round.</summary>
public sealed record GetCupMatchesRequest : HattrickRequest
{
    internal override string FileName => "cupmatches";

    /// <summary>Cup ID.</summary>
    [QueryParameter("cupID")]
    public long? CupId { get; init; }

    /// <summary>Season (by default the current one).</summary>
    [QueryParameter("season")]
    public int? Season { get; init; }

    /// <summary>Cup round (by default the latest round).</summary>
    [QueryParameter("cupRound")]
    public int? CupRound { get; init; }

    /// <summary>Returns only the matches after this match ID, to page through large rounds.</summary>
    [QueryParameter("startAfterMatchID")]
    public long? StartAfterMatchId { get; init; }
}
