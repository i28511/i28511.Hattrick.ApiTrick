namespace i28511.Hattrick.ApiTrick.Files.Matches;

/// <summary>Registration of the matches file.</summary>
public static class MatchesExtensions
{
    /// <summary>Adds the matches provider (<see cref="IMatchesProvider"/>), version 3.1.</summary>
    public static IHattrickApiBuilder AddMatchesFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IMatchesProvider, MatchesProvider, MatchesData, V3_1.MatchesParser>();
}
