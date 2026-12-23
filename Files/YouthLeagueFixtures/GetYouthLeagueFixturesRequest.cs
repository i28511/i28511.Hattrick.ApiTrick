namespace i28511.Hattrick.ApiTrick.Files.YouthLeagueFixtures;

/// <summary>Request for youthleaguefixtures: the matches of a youth league season.</summary>
public sealed record GetYouthLeagueFixturesRequest : HattrickRequest
{
    internal override string FileName => "youthleaguefixtures";

    /// <summary>Youth league ID. If null, returns the league of the user's youth team.</summary>
    [QueryParameter("youthleagueid")]
    public long? YouthLeagueId { get; init; }

    /// <summary>Season of the youth league. If null, the current season.</summary>
    [QueryParameter("season")]
    public int? Season { get; init; }
}
