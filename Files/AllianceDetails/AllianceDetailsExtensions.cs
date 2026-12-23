using i28511.Hattrick.ApiTrick.Files.AllianceDetails;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the alliancedetails file.</summary>
public static class AllianceDetailsExtensions
{
    /// <summary>Adds the alliancedetails provider (<see cref="IAllianceDetailsProvider"/>), version 1.5.</summary>
    public static IHattrickApiBuilder AddAllianceDetailsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IAllianceDetailsProvider, AllianceDetailsProvider, AllianceDetailsData, i28511.Hattrick.ApiTrick.Files.AllianceDetails.V1_5.AllianceDetailsParser>();
}
