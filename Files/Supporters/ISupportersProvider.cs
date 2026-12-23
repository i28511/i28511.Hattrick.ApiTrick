namespace i28511.Hattrick.ApiTrick.Files.Supporters;

/// <summary>Provider for the CHPP file <c>supporters</c>.</summary>
public interface ISupportersProvider
{
    /// <summary>Reads <c>supporters</c>.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The parsed data.</returns>
    Task<SupportersData> GetSupportersAsync(GetSupportersRequest request, CancellationToken cancellationToken = default);
}
