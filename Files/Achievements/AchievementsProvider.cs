namespace i28511.Hattrick.ApiTrick.Files.Achievements;

/// <summary>
/// Default implementation of the achievements provider.
/// </summary>
public sealed class AchievementsProvider : IAchievementsProvider
{
    private readonly IHattrickApiClient _client;    /// <inheritdoc/>

    public AchievementsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }    /// <inheritdoc/>

    public async Task<AchievementsData> GetAchievementsAsync(
        GetAchievementsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var response = await _client.ExecuteAsync<AchievementsData>(request, cancellationToken);

        if (response.IsError)
        {
            throw new HattrickApiException(response.Error!);
        }

        return response.Data!;
    }
}
