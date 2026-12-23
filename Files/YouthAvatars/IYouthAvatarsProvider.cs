namespace i28511.Hattrick.ApiTrick.Files.YouthAvatars;

/// <summary>Provider for youthavatars data.</summary>
public interface IYouthAvatarsProvider
{
    /// <summary>Gets the avatars of the players of a youth team.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The youthavatars data.</returns>
    Task<YouthAvatarsData> GetYouthAvatarsAsync(
        GetYouthAvatarsRequest request,
        CancellationToken cancellationToken = default);
}
