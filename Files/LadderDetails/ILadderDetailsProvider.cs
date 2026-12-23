namespace i28511.Hattrick.ApiTrick.Files.LadderDetails;

/// <summary>Provider for the ladderdetails file.</summary>
public interface ILadderDetailsProvider
{
    /// <summary>Gets the ladderdetails data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The ladderdetails data.</returns>
    Task<LadderDetailsData> GetLadderDetailsAsync(GetLadderDetailsRequest request, CancellationToken cancellationToken = default);
}
