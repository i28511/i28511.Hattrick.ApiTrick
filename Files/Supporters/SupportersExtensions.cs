using i28511.Hattrick.ApiTrick.Files.Supporters;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the supporters file.</summary>
public static class SupportersExtensions
{
    /// <summary>Adds the supporters provider (<see cref="ISupportersProvider"/>), version 1.1.</summary>
    public static IHattrickApiBuilder AddSupportersFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ISupportersProvider, SupportersProvider, SupportersData, i28511.Hattrick.ApiTrick.Files.Supporters.V1_1.SupportersParser>();
}
