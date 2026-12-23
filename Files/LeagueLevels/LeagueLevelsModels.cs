namespace i28511.Hattrick.ApiTrick.Files.LeagueLevels;

/// <summary>leaguelevels: the structure of the divisions of a league (country).</summary>
public sealed record LeagueLevelsData
{
    /// <summary>League (country) ID.</summary>
    public required long LeagueId { get; init; }

    /// <summary>Season.</summary>
    public int? Season { get; init; }

    /// <summary>Number of levels (divisions).</summary>
    public int? NrOfLeagueLevels { get; init; }

    /// <summary>The levels, from the top division down.</summary>
    public required IReadOnlyList<LeagueLevelsLevel> LeagueLevels { get; init; }
}

/// <summary>One level (division) of the league.</summary>
public sealed record LeagueLevelsLevel
{
    /// <summary>Level (1 = top division).</summary>
    public required int LeagueLevel { get; init; }

    /// <summary>Number of series in the level.</summary>
    public int? NrOfLeagueLevelUnits { get; init; }

    /// <summary>IDs of the series in the level.</summary>
    public required IReadOnlyList<long> LeagueLevelUnitIds { get; init; }

    /// <summary>Number of teams in the level.</summary>
    public int? NrOfTeams { get; init; }

    /// <summary>Promotion slots per series shared with other series.</summary>
    public int? NrOfSharedPromotionSlotsPerSeries { get; init; }

    /// <summary>Direct promotion slots per series.</summary>
    public int? NrOfDirectPromotionSlotsPerSeries { get; init; }

    /// <summary>Promotion slots per series through qualification matches.</summary>
    public int? NrOfQualificationPromotionSlotsPerSeries { get; init; }

    /// <summary>Direct demotion slots per series.</summary>
    public int? NrOfDirectDemotionSlotsPerSeries { get; init; }

    /// <summary>Demotion slots per series through qualification matches.</summary>
    public int? NrOfQualificationDemotionSlotsPerSeries { get; init; }
}
