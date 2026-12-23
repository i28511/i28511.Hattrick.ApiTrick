namespace i28511.Hattrick.ApiTrick.Files.NationalTeams;

/// <summary>nationalteams: the national teams and the cups they play.</summary>
public sealed record NationalTeamsData
{
    /// <summary>Supporter tier of the user as Hattrick names it (<c>none</c>, <c>silver</c>, ...).</summary>
    public string? UserSupporterTier { get; init; }

    /// <summary>The kind of national teams listed.</summary>
    public NationalTeamsLeagueOfficeType? LeagueOfficeType { get; init; }

    /// <summary>The national teams.</summary>
    public required IReadOnlyList<NationalTeamsTeam> NationalTeams { get; init; }

    /// <summary>The national team cups and their teams.</summary>
    public required IReadOnlyList<NationalTeamsCup> Cups { get; init; }
}

/// <summary>A national team.</summary>
public sealed record NationalTeamsTeam
{
    /// <summary>National team ID.</summary>
    public required long NationalTeamId { get; init; }

    /// <summary>National team name.</summary>
    public string? NationalTeamName { get; init; }

    /// <summary>Kit code.</summary>
    public string? Dress { get; init; }

    /// <summary>Rating score (used for the national team ranking).</summary>
    public int? RatingScores { get; init; }

    /// <summary>League (country) ID.</summary>
    public long? LeagueId { get; init; }
}

/// <summary>A national team cup.</summary>
public sealed record NationalTeamsCup
{
    /// <summary>Cup ID.</summary>
    public required long CupId { get; init; }

    /// <summary>The teams in the cup.</summary>
    public required IReadOnlyList<NationalTeamsCupTeam> Teams { get; init; }
}

/// <summary>A national team taking part in a cup.</summary>
public sealed record NationalTeamsCupTeam(long NationalTeamId, string? NationalTeamName);

/// <summary>The kind of national teams (CHPP <c>LeagueOfficeTypeID</c>). Codes not listed are kept as numbers.</summary>
public enum NationalTeamsLeagueOfficeType
{
    /// <summary>Senior national teams.</summary>
    NationalTeam = 2,

    /// <summary>U21 national teams.</summary>
    U21 = 4
}
