namespace i28511.Hattrick.ApiTrick.Files.StaffList;

/// <summary>Default implementation of <see cref="IStaffListProvider"/>.</summary>
public sealed class StaffListProvider : IStaffListProvider
{
    private readonly IHattrickApiClient _client;

    /// <summary>Creates the provider.</summary>
    public StaffListProvider(IHattrickApiClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <inheritdoc/>
    public async Task<StaffListData> GetStaffListAsync(GetStaffListRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await _client.ExecuteAsync<StaffListData>(request, cancellationToken).ConfigureAwait(false)).Data;
    }
}
