using i28511.Hattrick.ApiTrick.Enums;

namespace i28511.Hattrick.ApiTrick.Files.NationalPlayers;

/// <summary>nationalplayers: the players of a national team.</summary>
public sealed record NationalPlayersData
{
    /// <summary>National team ID.</summary>
    public required long TeamId { get; init; }

    /// <summary>National team name.</summary>
    public string? TeamName { get; init; }

    /// <summary>The action the server answered (<c>view</c>).</summary>
    public string? ActionType { get; init; }

    /// <summary>The players.</summary>
    public required IReadOnlyList<NationalPlayersPlayer> Players { get; init; }
}

/// <summary>A player of the national team.</summary>
public sealed record NationalPlayersPlayer
{
    /// <summary>Player ID.</summary>
    public required long PlayerId { get; init; }

    /// <summary>Player name.</summary>
    public string? PlayerName { get; init; }

    /// <summary>Cards (yellow card count; 3 = suspended).</summary>
    public int? Cards { get; init; }

    /// <summary>Specialty.</summary>
    public SpecialtyType? Specialty { get; init; }

    /// <summary>The player's avatar.</summary>
    public NationalPlayersAvatar? Avatar { get; init; }
}

/// <summary>A player avatar: a background and image layers drawn in order.</summary>
public sealed record NationalPlayersAvatar
{
    /// <summary>Background image path.</summary>
    public string? BackgroundImage { get; init; }

    /// <summary>The layers, bottom first.</summary>
    public required IReadOnlyList<NationalPlayersAvatarLayer> Layers { get; init; }
}

/// <summary>An image layer of an avatar.</summary>
/// <param name="X">Horizontal offset in pixels.</param>
/// <param name="Y">Vertical offset in pixels.</param>
/// <param name="Image">Image path or URL.</param>
public sealed record NationalPlayersAvatarLayer(int? X, int? Y, string? Image);
