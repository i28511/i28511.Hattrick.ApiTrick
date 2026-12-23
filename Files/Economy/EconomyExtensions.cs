namespace i28511.Hattrick.ApiTrick.Files.Economy;

/// <summary>Registration of the economy file.</summary>
public static class EconomyExtensions
{
    /// <summary>Adds the economy provider (<see cref="IEconomyProvider"/>), version 1.4.</summary>
    public static IHattrickApiBuilder AddEconomyFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IEconomyProvider, EconomyProvider, EconomyData, V1_4.EconomyParser>();
}
