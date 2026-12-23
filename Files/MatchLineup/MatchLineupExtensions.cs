using i28511.Hattrick.ApiTrick.Files.MatchLineup;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the matchlineup file.</summary>
public static class MatchLineupExtensions
{
    /// <summary>Adds the matchlineup provider (<see cref="IMatchLineupProvider"/>), version 2.2.</summary>
    public static IHattrickApiBuilder AddMatchLineupFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IMatchLineupProvider, MatchLineupProvider, MatchLineupData, i28511.Hattrick.ApiTrick.Files.MatchLineup.V2_2.MatchLineupParser>();
}
