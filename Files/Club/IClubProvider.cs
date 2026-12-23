namespace i28511.Hattrick.ApiTrick.Files.Club;

/// <summary>Provider for the CHPP file <c>club</c>.</summary>
public interface IClubProvider
{
    /// <summary>Reads <c>club</c>.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The parsed data.</returns>
    Task<ClubData> GetClubAsync(GetClubRequest request, CancellationToken cancellationToken = default);
}
