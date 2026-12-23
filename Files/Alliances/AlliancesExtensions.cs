using i28511.Hattrick.ApiTrick.Files.Alliances;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the alliances file.</summary>
public static class AlliancesExtensions
{
    /// <summary>Adds the alliances provider (<see cref="IAlliancesProvider"/>), version 1.5.</summary>
    public static IHattrickApiBuilder AddAlliancesFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IAlliancesProvider, AlliancesProvider, AlliancesData, i28511.Hattrick.ApiTrick.Files.Alliances.V1_5.AlliancesParser>();
}
