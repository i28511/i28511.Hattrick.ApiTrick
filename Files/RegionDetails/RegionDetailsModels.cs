namespace i28511.Hattrick.ApiTrick.Files.RegionDetails;

/// <summary>regiondetails: a region and its league.</summary>
public sealed record RegionDetailsData
{
    /// <summary>League (country) ID.</summary>
    public long? LeagueId { get; init; }

    /// <summary>League (country) name.</summary>
    public string? LeagueName { get; init; }

    /// <summary>The region.</summary>
    public required RegionDetailsRegion Region { get; init; }
}

/// <summary>A region.</summary>
public sealed record RegionDetailsRegion
{
    /// <summary>Region ID.</summary>
    public required long RegionId { get; init; }

    /// <summary>Region name.</summary>
    public string? RegionName { get; init; }

    /// <summary>Today's weather (0 = rain, 1 = overcast, 2 = partially cloudy, 3 = sunny).</summary>
    public int? WeatherId { get; init; }

    /// <summary>Tomorrow's weather forecast (same codes as <see cref="WeatherId"/>).</summary>
    public int? TomorrowWeatherId { get; init; }

    /// <summary>Number of users in the region.</summary>
    public int? NumberOfUsers { get; init; }

    /// <summary>Number of users of the region online now.</summary>
    public int? NumberOfOnline { get; init; }
}
