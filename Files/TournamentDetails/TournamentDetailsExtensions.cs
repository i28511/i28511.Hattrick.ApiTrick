namespace i28511.Hattrick.ApiTrick.Files.TournamentDetails;

/// <summary>Registration of the tournamentdetails file.</summary>
public static class TournamentDetailsExtensions
{
    /// <summary>Adds the tournamentdetails provider (<see cref="ITournamentDetailsProvider"/>), version 1.0.</summary>
    public static IHattrickApiBuilder AddTournamentDetailsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ITournamentDetailsProvider, TournamentDetailsProvider, TournamentDetailsData, V1_0.TournamentDetailsParser>();
}
