namespace i28511.Hattrick.ApiTrick.Files.Achievements;

/// <summary>
/// Provider for achievements data.
/// </summary>
public interface IAchievementsProvider
{
    /// <summary>
    /// Gets achievements for a user.
    /// </summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The achievements data.</returns>
    Task<AchievementsData> GetAchievementsAsync(
        GetAchievementsRequest request,
        CancellationToken cancellationToken = default);
}
