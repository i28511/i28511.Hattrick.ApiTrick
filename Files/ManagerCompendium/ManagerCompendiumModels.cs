namespace i28511.Hattrick.ApiTrick.Files.ManagerCompendium;

/// <summary>managercompendium: a manager's profile, teams and avatar.</summary>
public sealed record ManagerCompendiumData
{
    /// <summary>User ID.</summary>
    public required long UserId { get; init; }

    /// <summary>Login name.</summary>
    public string? LoginName { get; init; }

    /// <summary>Supporter tier as CHPP sends it (<c>none</c>, <c>silver</c>, <c>gold</c>, <c>platinum</c>, <c>diamond</c>).</summary>
    public string? SupporterTier { get; init; }

    /// <summary>The latest logins, most recent first.</summary>
    public required IReadOnlyList<ManagerCompendiumLogin> LastLogins { get; init; }

    /// <summary>The user's language.</summary>
    public ManagerCompendiumRef? Language { get; init; }

    /// <summary>The user's country.</summary>
    public ManagerCompendiumRef? Country { get; init; }

    /// <summary>The user's currency.</summary>
    public ManagerCompendiumCurrency? Currency { get; init; }

    /// <summary>Whether the user has the manager license.</summary>
    public bool? HasManagerLicense { get; init; }

    /// <summary>The user's teams.</summary>
    public required IReadOnlyList<ManagerCompendiumTeam> Teams { get; init; }

    /// <summary>National teams the user coaches.</summary>
    public required IReadOnlyList<ManagerCompendiumRef> NationalTeamCoach { get; init; }

    /// <summary>National teams the user assists.</summary>
    public required IReadOnlyList<ManagerCompendiumRef> NationalTeamAssistant { get; init; }

    /// <summary>The manager's avatar.</summary>
    public ManagerCompendiumAvatar? Avatar { get; init; }
}

/// <summary>An ID and a name.</summary>
/// <param name="Id">ID.</param>
/// <param name="Name">Name.</param>
public sealed record ManagerCompendiumRef(long Id, string? Name);

/// <summary>A login.</summary>
/// <param name="Time">When the login happened, when it could be read from <paramref name="Raw"/>.</param>
/// <param name="Ip">The (masked) IP address, when present.</param>
/// <param name="Raw">The text as CHPP sends it (<c>yyyy-MM-dd HH:mm:ss : ip</c>).</param>
public sealed record ManagerCompendiumLogin(DateTime? Time, string? Ip, string Raw);

/// <summary>The user's currency.</summary>
public sealed record ManagerCompendiumCurrency
{
    /// <summary>Currency name or symbol.</summary>
    public string? CurrencyName { get; init; }

    /// <summary>Value of one unit of the currency in Swedish krona (CHPP's base currency).</summary>
    public decimal? CurrencyRate { get; init; }
}

/// <summary>One of the user's teams.</summary>
public sealed record ManagerCompendiumTeam
{
    /// <summary>Team ID.</summary>
    public required long TeamId { get; init; }

    /// <summary>Team name.</summary>
    public string? TeamName { get; init; }

    /// <summary>Gender of the team (1 male, 2 female).</summary>
    public int? GenderId { get; init; }

    /// <summary>League system ID.</summary>
    public int? LeagueSystemId { get; init; }

    /// <summary>The team's arena.</summary>
    public ManagerCompendiumRef? Arena { get; init; }

    /// <summary>The team's league (country).</summary>
    public ManagerCompendiumRef? League { get; init; }

    /// <summary>Current season of the league.</summary>
    public int? Season { get; init; }

    /// <summary>The team's country.</summary>
    public ManagerCompendiumRef? Country { get; init; }

    /// <summary>The team's league level unit (series).</summary>
    public ManagerCompendiumRef? LeagueLevelUnit { get; init; }

    /// <summary>The team's region.</summary>
    public ManagerCompendiumRef? Region { get; init; }

    /// <summary>The team's youth team, or null.</summary>
    public ManagerCompendiumYouthTeam? YouthTeam { get; init; }
}

/// <summary>A youth team.</summary>
public sealed record ManagerCompendiumYouthTeam
{
    /// <summary>Youth team ID.</summary>
    public required long YouthTeamId { get; init; }

    /// <summary>Youth team name.</summary>
    public string? YouthTeamName { get; init; }

    /// <summary>The youth league, or null.</summary>
    public ManagerCompendiumRef? YouthLeague { get; init; }
}

/// <summary>An avatar: a background and image layers drawn in order.</summary>
public sealed record ManagerCompendiumAvatar
{
    /// <summary>Background image (relative URL).</summary>
    public string? BackgroundImage { get; init; }

    /// <summary>Image layers, bottom to top.</summary>
    public required IReadOnlyList<ManagerCompendiumAvatarLayer> Layers { get; init; }
}

/// <summary>One image layer of an avatar.</summary>
/// <param name="X">Horizontal offset in pixels.</param>
/// <param name="Y">Vertical offset in pixels.</param>
/// <param name="Image">Image (relative URL).</param>
public sealed record ManagerCompendiumAvatarLayer(int? X, int? Y, string? Image);
