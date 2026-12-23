namespace i28511.Hattrick.ApiTrick.Files.Avatars;

/// <summary>Provider for the CHPP file <c>avatars</c>.</summary>
public interface IAvatarsProvider
{
    /// <summary>Reads <c>avatars</c>.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The parsed data.</returns>
    Task<AvatarsData> GetAvatarsAsync(GetAvatarsRequest request, CancellationToken cancellationToken = default);
}
