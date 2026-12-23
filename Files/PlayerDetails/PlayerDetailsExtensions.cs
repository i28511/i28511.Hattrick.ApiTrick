using i28511.Hattrick.ApiTrick.Files.PlayerDetails;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the playerdetails file.</summary>
public static class PlayerDetailsExtensions
{
    /// <summary>Adds the playerdetails provider (<see cref="IPlayerDetailsProvider"/>), version 3.3.</summary>
    public static IHattrickApiBuilder AddPlayerDetailsFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IPlayerDetailsProvider, PlayerDetailsProvider, PlayerDetailsData, i28511.Hattrick.ApiTrick.Files.PlayerDetails.V3_3.PlayerDetailsParser>();
}
