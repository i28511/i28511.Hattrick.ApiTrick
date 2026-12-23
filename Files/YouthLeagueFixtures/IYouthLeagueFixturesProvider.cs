namespace i28511.Hattrick.ApiTrick.Files.YouthLeagueFixtures;

/// <summary>Provider for youthleaguefixtures data.</summary>
public interface IYouthLeagueFixturesProvider
{
    /// <summary>Gets the matches of a youth league season.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The youthleaguefixtures data.</returns>
    Task<YouthLeagueFixturesData> GetYouthLeagueFixturesAsync(
        GetYouthLeagueFixturesRequest request,
        CancellationToken cancellationToken = default);
}
