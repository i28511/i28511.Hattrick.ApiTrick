namespace i28511.Hattrick.ApiTrick.Files.PlayerDetails;

/// <summary>Registration of the playerdetails file.</summary>
public static class PlayerDetailsExtensions
{
    /// <summary>Adds the playerdetails provider (<see cref="IPlayerDetailsProvider"/>), version 3.3.</summary>
    public static IHattrickApiBuilder AddPlayerDetailsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IPlayerDetailsProvider, PlayerDetailsProvider, PlayerDetailsData, V3_3.PlayerDetailsParser>();
}
