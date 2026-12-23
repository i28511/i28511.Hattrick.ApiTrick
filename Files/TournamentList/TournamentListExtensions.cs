using i28511.Hattrick.ApiTrick.Files.TournamentList;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the tournamentlist file.</summary>
public static class TournamentListExtensions
{
    /// <summary>Adds the tournamentlist provider (<see cref="ITournamentListProvider"/>), version 1.0.</summary>
    public static IHattrickApiBuilder AddTournamentListFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ITournamentListProvider, TournamentListProvider, TournamentListData, i28511.Hattrick.ApiTrick.Files.TournamentList.V1_0.TournamentListParser>();
}
