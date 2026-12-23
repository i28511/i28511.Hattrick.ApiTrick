namespace i28511.Hattrick.ApiTrick.Files.MatchOrders;

/// <summary>Registration of the matchorders file.</summary>
public static class MatchOrdersExtensions
{
    /// <summary>Adds the matchorders provider (<see cref="IMatchOrdersProvider"/>), version 3.1.</summary>
    public static IHattrickApiBuilder AddMatchOrdersFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IMatchOrdersProvider, MatchOrdersProvider, MatchOrdersData, V3_1.MatchOrdersParser>();
}
