namespace i28511.Hattrick.ApiTrick.Files.Challenges;

/// <summary>Provider for the challenges file (friendly challenges).</summary>
public interface IChallengesProvider
{
    /// <summary>Gets the challenges data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The challenges data.</returns>
    Task<ChallengesData> GetChallengesAsync(GetChallengesRequest request, CancellationToken cancellationToken = default);
}
