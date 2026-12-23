namespace i28511.Hattrick.ApiTrick.Files.ManagerCompendium;

/// <summary>Provider for the CHPP file <c>managercompendium</c>.</summary>
public interface IManagerCompendiumProvider
{
    /// <summary>Reads <c>managercompendium</c>.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The parsed data.</returns>
    Task<ManagerCompendiumData> GetManagerCompendiumAsync(GetManagerCompendiumRequest request, CancellationToken cancellationToken = default);
}
