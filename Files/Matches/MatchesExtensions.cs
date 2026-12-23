using i28511.Hattrick.ApiTrick.Files.Matches;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the matches file.</summary>
public static class MatchesExtensions
{
    /// <summary>Adds the matches provider (<see cref="IMatchesProvider"/>), version 3.1.</summary>
    public static IHattrickApiBuilder AddMatchesFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IMatchesProvider, MatchesProvider, MatchesData, i28511.Hattrick.ApiTrick.Files.Matches.V3_1.MatchesParser>();
}
