namespace i28511.Hattrick.ApiTrick.Files.TournamentLeagueTables;

/// <summary>Request for the tournamentleaguetables file: the group tables of a tournament.</summary>
public sealed record GetTournamentLeagueTablesRequest : HattrickRequest
{
    internal override string FileName => "tournamentleaguetables";

    /// <summary>Tournament ID.</summary>
    [QueryParameter("tournamentId")]
    public long? TournamentId { get; init; }
}
