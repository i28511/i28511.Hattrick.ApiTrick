namespace i28511.Hattrick.ApiTrick.Files.TransfersPlayer;

/// <summary>Registration of the transfersplayer file.</summary>
public static class TransfersPlayerExtensions
{
    /// <summary>Adds the transfersplayer provider (<see cref="ITransfersPlayerProvider"/>), version 1.1.</summary>
    public static IHattrickApiBuilder AddTransfersPlayerFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ITransfersPlayerProvider, TransfersPlayerProvider, TransfersPlayerData, V1_1.TransfersPlayerParser>();
}
