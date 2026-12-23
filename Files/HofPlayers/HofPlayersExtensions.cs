using i28511.Hattrick.ApiTrick.Files.HofPlayers;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the hofplayers file.</summary>
public static class HofPlayersExtensions
{
    /// <summary>Adds the hofplayers provider (<see cref="IHofPlayersProvider"/>), version 1.3.</summary>
    public static IHattrickApiBuilder AddHofPlayersFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IHofPlayersProvider, HofPlayersProvider, HofPlayersData, i28511.Hattrick.ApiTrick.Files.HofPlayers.V1_3.HofPlayersParser>();
}
