namespace i28511.Hattrick.ApiTrick.Files.TournamentFixtures;

/// <summary>Request for the tournamentfixtures file: the matches of a tournament.</summary>
public sealed record GetTournamentFixturesRequest : HattrickRequest
{
    internal override string FileName => "tournamentfixtures";

    /// <summary>Tournament ID.</summary>
    [QueryParameter("tournamentId")]
    public long? TournamentId { get; init; }

    /// <summary>Tournament season (by default the current one).</summary>
    [QueryParameter("season")]
    public int? Season { get; init; }
}
