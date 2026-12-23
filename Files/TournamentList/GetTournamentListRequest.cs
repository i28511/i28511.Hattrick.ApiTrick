namespace i28511.Hattrick.ApiTrick.Files.TournamentList;

/// <summary>Request for the tournamentlist file: the tournaments the user's team takes part in. It has no parameters.</summary>
public sealed record GetTournamentListRequest : HattrickRequest
{
    internal override string FileName => "tournamentlist";
}
