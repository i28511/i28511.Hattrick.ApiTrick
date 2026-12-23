namespace i28511.Hattrick.ApiTrick.Files.Avatars;

/// <summary>avatars: the avatars of a team's players.</summary>
public sealed record AvatarsData
{
    /// <summary>Team ID.</summary>
    public required long TeamId { get; init; }

    /// <summary>The players and their avatars.</summary>
    public required IReadOnlyList<AvatarsPlayer> Players { get; init; }
}

/// <summary>A player and his avatar.</summary>
public sealed record AvatarsPlayer
{
    /// <summary>Player ID.</summary>
    public required long PlayerId { get; init; }

    /// <summary>The avatar.</summary>
    public AvatarsAvatar? Avatar { get; init; }
}

/// <summary>An avatar: a background and image layers drawn in order.</summary>
public sealed record AvatarsAvatar
{
    /// <summary>Background image (relative URL).</summary>
    public string? BackgroundImage { get; init; }

    /// <summary>Image layers, bottom to top.</summary>
    public required IReadOnlyList<AvatarsAvatarLayer> Layers { get; init; }
}

/// <summary>One image layer of an avatar.</summary>
/// <param name="X">Horizontal offset in pixels.</param>
/// <param name="Y">Vertical offset in pixels.</param>
/// <param name="Image">Image (relative URL).</param>
public sealed record AvatarsAvatarLayer(int? X, int? Y, string? Image);
