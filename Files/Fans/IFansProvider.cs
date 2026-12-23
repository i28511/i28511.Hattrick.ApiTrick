namespace i28511.Hattrick.ApiTrick.Files.Fans;

/// <summary>Provider for the CHPP file <c>fans</c>.</summary>
public interface IFansProvider
{
    /// <summary>Reads <c>fans</c>.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The parsed data.</returns>
    Task<FansData> GetFansAsync(GetFansRequest request, CancellationToken cancellationToken = default);
}
