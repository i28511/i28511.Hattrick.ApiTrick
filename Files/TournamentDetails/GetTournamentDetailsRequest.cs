namespace i28511.Hattrick.ApiTrick.Files.TournamentDetails;

/// <summary>Request for the tournamentdetails file: details of a tournament.</summary>
public sealed record GetTournamentDetailsRequest : HattrickRequest
{
    internal override string FileName => "tournamentdetails";

    /// <summary>Tournament ID.</summary>
    [QueryParameter("tournamentId")]
    public long? TournamentId { get; init; }
}
