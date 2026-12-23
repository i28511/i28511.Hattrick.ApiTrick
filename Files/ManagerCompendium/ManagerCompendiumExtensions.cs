namespace i28511.Hattrick.ApiTrick.Files.ManagerCompendium;

/// <summary>Registration of the managercompendium file.</summary>
public static class ManagerCompendiumExtensions
{
    /// <summary>Adds the managercompendium provider (<see cref="IManagerCompendiumProvider"/>), version 1.8.</summary>
    public static IHattrickApiBuilder AddManagerCompendiumFile(this IHattrickApiBuilder builder) =>
        builder.AddChppFile<IManagerCompendiumProvider, ManagerCompendiumProvider, ManagerCompendiumData, V1_8.ManagerCompendiumParser>();
}
