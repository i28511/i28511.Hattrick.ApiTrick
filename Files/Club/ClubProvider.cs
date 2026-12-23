namespace i28511.Hattrick.ApiTrick.Files.Club;

/// <summary>Default implementation of <see cref="IClubProvider"/>.</summary>
public sealed class ClubProvider : IClubProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public ClubProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<ClubData> GetClubAsync(GetClubRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<ClubData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
