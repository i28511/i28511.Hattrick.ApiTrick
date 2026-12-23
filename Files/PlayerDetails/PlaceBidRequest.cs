using i28511.Hattrick.OAuth.Models;

namespace i28511.Hattrick.ApiTrick.Files.PlayerDetails;

/// <summary>
/// Write action <c>playerdetails/placeBid</c>: bids on a player on the transfer list. Needs the extended
/// permission <c>place_bid</c> (<see cref="ChppWriteActions.PlaceBid"/>); the response is the player's
/// details after the bid. Bids cannot be withdrawn.
/// </summary>
public sealed record PlaceBidRequest : HattrickRequest
{
    internal override string FileName => "playerdetails";

    internal override OAuthScope? RequiredScope => ChppWriteActions.PlaceBid.RequiredScope;

    /// <summary>The CHPP action: <c>placeBid</c>.</summary>
    [QueryParameter("actionType")]
    public string ActionType => ChppWriteActions.PlaceBid.ActionType;

    /// <summary>The player to bid on.</summary>
    [QueryParameter("playerID")]
    public required long PlayerId { get; init; }

    /// <summary>The bidding team. Null uses the user's primary team.</summary>
    [QueryParameter("teamId")]
    public long? TeamId { get; init; }

    /// <summary>The bid, in the user's currency.</summary>
    [QueryParameter("placeBid")]
    public decimal? BidAmount { get; init; }

    /// <summary>Maximum automatic bid, in the user's currency.</summary>
    [QueryParameter("maxBidAmount")]
    public decimal? MaxBidAmount { get; init; }
}
