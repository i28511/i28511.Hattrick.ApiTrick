namespace i28511.Hattrick.ApiTrick.Files.NationalPlayers;

/// <summary>Registration of the nationalplayers file.</summary>
public static class NationalPlayersExtensions
{
    /// <summary>Adds the nationalplayers provider (<see cref="INationalPlayersProvider"/>), version 1.5.</summary>
    public static IHattrickApiBuilder AddNationalPlayersFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<INationalPlayersProvider, NationalPlayersProvider, NationalPlayersData, V1_5.NationalPlayersParser>();
}
