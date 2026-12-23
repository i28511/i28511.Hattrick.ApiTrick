namespace i28511.Hattrick.ApiTrick.Files.ManagerCompendium;

/// <summary>Request for the CHPP file <c>managercompendium</c>.</summary>
public sealed record GetManagerCompendiumRequest : HattrickRequest
{
    internal override string FileName => "managercompendium";

    /// <summary>The user to read. Null reads the authenticated user.</summary>
    [QueryParameter("userId")]
    public long? UserId { get; init; }
}
