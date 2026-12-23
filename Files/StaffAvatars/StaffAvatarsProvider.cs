namespace i28511.Hattrick.ApiTrick.Files.StaffAvatars;

/// <summary>Default implementation of <see cref="IStaffAvatarsProvider"/>.</summary>
public sealed class StaffAvatarsProvider : IStaffAvatarsProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public StaffAvatarsProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<StaffAvatarsData> GetStaffAvatarsAsync(GetStaffAvatarsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<StaffAvatarsData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
