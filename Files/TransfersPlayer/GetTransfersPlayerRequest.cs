namespace i28511.Hattrick.ApiTrick.Files.TransfersPlayer;

/// <summary>Request for the transfersplayer file: the transfer history of a player.</summary>
public sealed record GetTransfersPlayerRequest : HattrickRequest
{
    internal override string FileName => "transfersplayer";

    /// <summary>Player ID (mandatory for CHPP).</summary>
    [QueryParameter("playerID")]
    public long? PlayerId { get; init; }
}
