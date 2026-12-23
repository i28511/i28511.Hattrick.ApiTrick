using i28511.Hattrick.ApiTrick.Files.MatchOrders;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the matchorders file.</summary>
public static class MatchOrdersExtensions
{
    /// <summary>
    /// Adds the matchorders provider (<see cref="IMatchOrdersProvider"/>), version 3.1, with the parsers of the
    /// <c>setmatchorder</c> and <c>predictratings</c> responses.
    /// </summary>
    public static IHattrickApiBuilder AddMatchOrdersFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IMatchOrdersProvider, MatchOrdersProvider, MatchOrdersData, i28511.Hattrick.ApiTrick.Files.MatchOrders.V3_1.MatchOrdersParser>()
            .AddParser<MatchOrdersSetResult, i28511.Hattrick.ApiTrick.Files.MatchOrders.V3_1.MatchOrdersSetResultParser>()
            .AddParser<MatchOrdersRatingsPrediction, i28511.Hattrick.ApiTrick.Files.MatchOrders.V3_1.MatchOrdersRatingsPredictionParser>();
}
