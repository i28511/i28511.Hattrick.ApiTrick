namespace i28511.Hattrick.ApiTrick.Files.Challenges;

/// <summary>Default implementation of <see cref="IChallengesProvider"/>.</summary>
public sealed class ChallengesProvider : IChallengesProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public ChallengesProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<ChallengesData> GetChallengesAsync(GetChallengesRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<ChallengesData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
