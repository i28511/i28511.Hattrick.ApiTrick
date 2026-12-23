namespace i28511.Hattrick.ApiTrick.Files.PlayerDetails;

/// <summary>Provider for the playerdetails file: the details of one player.</summary>
public interface IPlayerDetailsProvider
{
    /// <summary>Gets the playerdetails data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The playerdetails data.</returns>
    Task<PlayerDetailsData> GetPlayerDetailsAsync(GetPlayerDetailsRequest request, CancellationToken cancellationToken = default);

    /// <summary>Bids on a player (write action, needs <c>place_bid</c>) and returns the player after the bid.</summary>
    /// <exception cref="InsufficientPermissionException">The access token lacks <c>place_bid</c>.</exception>
    Task<PlayerDetailsData> PlaceBidAsync(PlaceBidRequest request, CancellationToken cancellationToken = default);
}
