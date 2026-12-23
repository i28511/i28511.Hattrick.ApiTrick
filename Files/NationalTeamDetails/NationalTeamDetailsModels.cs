using i28511.Hattrick.ApiTrick.Enums;

namespace i28511.Hattrick.ApiTrick.Files.NationalTeamDetails;

/// <summary>nationalteamdetails: a national team, its staff and its state.</summary>
public sealed record NationalTeamDetailsData
{
    /// <summary>Supporter tier of the user as Hattrick names it (<c>none</c>, <c>silver</c>, ...).</summary>
    public string? UserSupporterTier { get; init; }

    /// <summary>Whether the team is playing a match now.</summary>
    public bool? IsPlayingMatch { get; init; }

    /// <summary>The national team.</summary>
    public required NationalTeamDetailsTeam Team { get; init; }
}

/// <summary>A national team.</summary>
public sealed record NationalTeamDetailsTeam
{
    /// <summary>National team ID.</summary>
    public required long TeamId { get; init; }

    /// <summary>Team name.</summary>
    public string? TeamName { get; init; }

    /// <summary>Short team name.</summary>
    public string? ShortTeamName { get; init; }

    /// <summary>The national coach.</summary>
    public NationalTeamDetailsUser? NationalCoach { get; init; }

    /// <summary>The assistant coach.</summary>
    public NationalTeamDetailsUser? AssistantCoach { get; init; }

    /// <summary>The scouts.</summary>
    public required IReadOnlyList<NationalTeamDetailsUser> Scouts { get; init; }

    /// <summary>League (country) ID.</summary>
    public long? LeagueId { get; init; }

    /// <summary>League (country) name.</summary>
    public string? LeagueName { get; init; }

    /// <summary>Home page.</summary>
    public string? HomePage { get; init; }

    /// <summary>Logo URL.</summary>
    public string? Logo { get; init; }

    /// <summary>Kit image URI.</summary>
    public string? DressUri { get; init; }

    /// <summary>Alternate kit image URI.</summary>
    public string? DressAlternateUri { get; init; }

    /// <summary>Experience in each formation.</summary>
    public required NationalTeamDetailsFormationExperience FormationExperience { get; init; }

    /// <summary>Team spirit (<c>Morale</c> in the XML).</summary>
    public TeamSpirit? Morale { get; init; }

    /// <summary>Self confidence.</summary>
    public SelfConfidence? SelfConfidence { get; init; }

    /// <summary>Supporters' mood.</summary>
    public SupportersPopularity? SupportersPopularity { get; init; }

    /// <summary>Rating score (used for the ranking).</summary>
    public int? RatingScore { get; init; }

    /// <summary>Number of fan club members.</summary>
    public int? FanClubSize { get; init; }

    /// <summary>Position in the national team ranking.</summary>
    public int? Rank { get; init; }
}

/// <summary>A user in a national team role.</summary>
public sealed record NationalTeamDetailsUser(long UserId, string? Loginname);

/// <summary>Experience level of the team in each formation.</summary>
public sealed record NationalTeamDetailsFormationExperience
{
    /// <summary>5-5-0.</summary>
    public int? Formation550 { get; init; }

    /// <summary>5-4-1.</summary>
    public int? Formation541 { get; init; }

    /// <summary>5-3-2.</summary>
    public int? Formation532 { get; init; }

    /// <summary>5-2-3.</summary>
    public int? Formation523 { get; init; }

    /// <summary>4-5-1.</summary>
    public int? Formation451 { get; init; }

    /// <summary>4-4-2.</summary>
    public int? Formation442 { get; init; }

    /// <summary>4-3-3.</summary>
    public int? Formation433 { get; init; }

    /// <summary>3-5-2.</summary>
    public int? Formation352 { get; init; }

    /// <summary>3-4-3.</summary>
    public int? Formation343 { get; init; }

    /// <summary>2-5-3.</summary>
    public int? Formation253 { get; init; }
}
