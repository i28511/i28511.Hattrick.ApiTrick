namespace i28511.Hattrick.ApiTrick.Files.Achievements;

/// <summary>Default implementation of <see cref="IAchievementsProvider"/>.</summary>
public sealed class AchievementsProvider : IAchievementsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public AchievementsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<AchievementsData> GetAchievementsAsync(
        GetAchievementsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<AchievementsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
