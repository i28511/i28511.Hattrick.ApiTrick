namespace i28511.Hattrick.ApiTrick.Files.YouthLeagueDetails;

/// <summary>Request for youthleaguedetails: a youth league and its table.</summary>
public sealed record GetYouthLeagueDetailsRequest : HattrickRequest
{
    internal override string FileName => "youthleaguedetails";

    /// <summary>Youth league ID. If null, returns the league of the user's youth team.</summary>
    [QueryParameter("youthleagueid")]
    public long? YouthLeagueId { get; init; }
}
