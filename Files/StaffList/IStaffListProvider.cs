namespace i28511.Hattrick.ApiTrick.Files.StaffList;

/// <summary>Provider for the CHPP file <c>stafflist</c>.</summary>
public interface IStaffListProvider
{
    /// <summary>Reads <c>stafflist</c>.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The parsed data.</returns>
    Task<StaffListData> GetStaffListAsync(GetStaffListRequest request, CancellationToken cancellationToken = default);
}
