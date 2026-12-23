using i28511.Hattrick.ApiTrick.Files.Economy;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the economy file.</summary>
public static class EconomyExtensions
{
    /// <summary>Adds the economy provider (<see cref="IEconomyProvider"/>), version 1.4.</summary>
    public static IHattrickApiBuilder AddEconomyFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IEconomyProvider, EconomyProvider, EconomyData, i28511.Hattrick.ApiTrick.Files.Economy.V1_4.EconomyParser>();
}
