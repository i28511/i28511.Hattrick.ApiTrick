namespace i28511.Hattrick.ApiTrick.Files.StaffAvatars;

/// <summary>Provider for the CHPP file <c>staffavatars</c>.</summary>
public interface IStaffAvatarsProvider
{
    /// <summary>Reads <c>staffavatars</c>.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The parsed data.</returns>
    Task<StaffAvatarsData> GetStaffAvatarsAsync(GetStaffAvatarsRequest request, CancellationToken cancellationToken = default);
}
