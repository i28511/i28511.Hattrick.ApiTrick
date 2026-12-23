namespace i28511.Hattrick.ApiTrick.Files.Alliances;

/// <summary>Provider for the alliances file.</summary>
public interface IAlliancesProvider
{
    /// <summary>Gets the alliances data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The alliances data.</returns>
    Task<AlliancesData> GetAlliancesAsync(GetAlliancesRequest request, CancellationToken cancellationToken = default);
}
