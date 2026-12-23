namespace i28511.Hattrick.ApiTrick.Files.CupMatches;

/// <summary>Provider for the cupmatches file.</summary>
public interface ICupMatchesProvider
{
    /// <summary>Gets the cupmatches data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The cupmatches data.</returns>
    Task<CupMatchesData> GetCupMatchesAsync(GetCupMatchesRequest request, CancellationToken cancellationToken = default);
}
