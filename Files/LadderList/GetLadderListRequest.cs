namespace i28511.Hattrick.ApiTrick.Files.LadderList;

/// <summary>Request for the ladderlist file: the ladders the user's team plays in. It has no parameters.</summary>
public sealed record GetLadderListRequest : HattrickRequest
{
    internal override string FileName => "ladderlist";
}
