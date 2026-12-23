namespace i28511.Hattrick.ApiTrick.Files.TransfersTeam;

/// <summary>Registration of the transfersteam file.</summary>
public static class TransfersTeamExtensions
{
    /// <summary>Adds the transfersteam provider (<see cref="ITransfersTeamProvider"/>), version 1.2.</summary>
    public static IHattrickApiBuilder AddTransfersTeamFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<ITransfersTeamProvider, TransfersTeamProvider, TransfersTeamData, V1_2.TransfersTeamParser>();
}
