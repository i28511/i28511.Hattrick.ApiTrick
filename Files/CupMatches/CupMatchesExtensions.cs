using i28511.Hattrick.ApiTrick.Files.CupMatches;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the cupmatches file.</summary>
public static class CupMatchesExtensions
{
    /// <summary>Adds the cupmatches provider (<see cref="ICupMatchesProvider"/>), version 1.4.</summary>
    public static IHattrickApiBuilder AddCupMatchesFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ICupMatchesProvider, CupMatchesProvider, CupMatchesData, i28511.Hattrick.ApiTrick.Files.CupMatches.V1_4.CupMatchesParser>();
}
