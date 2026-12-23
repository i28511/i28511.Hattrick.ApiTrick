namespace i28511.Hattrick.ApiTrick.Files.Economy;

/// <summary>Request for the CHPP file <c>economy</c>.</summary>
public sealed record GetEconomyRequest : HattrickRequest
{
    internal override string FileName => "economy";

    /// <summary>The team to read. Null reads the user's primary team.</summary>
    [QueryParameter("teamID")]
    public long? TeamId { get; init; }
}
