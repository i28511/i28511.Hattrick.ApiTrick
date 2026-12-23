namespace i28511.Hattrick.ApiTrick.Files.NationalPlayers;

/// <summary>Request for the nationalplayers file: the players of a national team.</summary>
public sealed record GetNationalPlayersRequest : HattrickRequest
{
    internal override string FileName => "nationalplayers";

    /// <summary>National team ID (mandatory for CHPP).</summary>
    [QueryParameter("teamID")]
    public long? TeamId { get; init; }
}
