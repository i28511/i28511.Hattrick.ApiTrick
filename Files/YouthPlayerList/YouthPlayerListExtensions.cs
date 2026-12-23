namespace i28511.Hattrick.ApiTrick.Files.YouthPlayerList;

/// <summary>Registration of the youthplayerlist file.</summary>
public static class YouthPlayerListExtensions
{
    /// <summary>Adds the youthplayerlist provider (<see cref="IYouthPlayerListProvider"/>), version 1.4.</summary>
    public static IHattrickApiBuilder AddYouthPlayerListFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IYouthPlayerListProvider, YouthPlayerListProvider, YouthPlayerListData, V1_4.YouthPlayerListParser>();
}
