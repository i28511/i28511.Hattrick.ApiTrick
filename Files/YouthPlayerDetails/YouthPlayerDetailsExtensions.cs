namespace i28511.Hattrick.ApiTrick.Files.YouthPlayerDetails;

/// <summary>Registration of the youthplayerdetails file.</summary>
public static class YouthPlayerDetailsExtensions
{
    /// <summary>Adds the youthplayerdetails provider (<see cref="IYouthPlayerDetailsProvider"/>), version 1.4.</summary>
    public static IHattrickApiBuilder AddYouthPlayerDetailsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IYouthPlayerDetailsProvider, YouthPlayerDetailsProvider, YouthPlayerDetailsData, V1_4.YouthPlayerDetailsParser>();
}
