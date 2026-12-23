using i28511.Hattrick.ApiTrick.Files.Players;

namespace i28511.Hattrick.ApiTrick;

/// <summary>Registration of the players file.</summary>
public static class PlayersExtensions
{
    /// <summary>Adds the players provider (<see cref="IPlayersProvider"/>), version 2.8.</summary>
    public static IHattrickApiBuilder AddPlayersFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IPlayersProvider, PlayersProvider, PlayersData, i28511.Hattrick.ApiTrick.Files.Players.V2_8.PlayersParser>();
}
