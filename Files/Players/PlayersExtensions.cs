namespace i28511.Hattrick.ApiTrick.Files.Players;

/// <summary>Registration of the players file.</summary>
public static class PlayersExtensions
{
    /// <summary>Adds the players provider (<see cref="IPlayersProvider"/>), version 2.8.</summary>
    public static IHattrickApiBuilder AddPlayersFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IPlayersProvider, PlayersProvider, PlayersData, V2_8.PlayersParser>();
}
