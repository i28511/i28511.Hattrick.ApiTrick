namespace i28511.Hattrick.ApiTrick.Files.StaffAvatars;

/// <summary>staffavatars: the avatars of a team's trainer and staff.</summary>
public sealed record StaffAvatarsData
{
    /// <summary>The trainer, or null.</summary>
    public StaffAvatarsTrainer? Trainer { get; init; }

    /// <summary>The staff members.</summary>
    public required IReadOnlyList<StaffAvatarsStaff> Staff { get; init; }
}

/// <summary>The trainer and his avatar.</summary>
public sealed record StaffAvatarsTrainer
{
    /// <summary>Trainer ID (a player ID).</summary>
    public required long TrainerId { get; init; }

    /// <summary>The avatar.</summary>
    public StaffAvatarsAvatar? Avatar { get; init; }
}

/// <summary>A staff member and his avatar.</summary>
public sealed record StaffAvatarsStaff
{
    /// <summary>Staff ID.</summary>
    public required long StaffId { get; init; }

    /// <summary>The avatar.</summary>
    public StaffAvatarsAvatar? Avatar { get; init; }
}

/// <summary>An avatar: a background and image layers drawn in order.</summary>
public sealed record StaffAvatarsAvatar
{
    /// <summary>Background image (relative URL).</summary>
    public string? BackgroundImage { get; init; }

    /// <summary>Image layers, bottom to top.</summary>
    public required IReadOnlyList<StaffAvatarsAvatarLayer> Layers { get; init; }
}

/// <summary>One image layer of an avatar.</summary>
/// <param name="X">Horizontal offset in pixels.</param>
/// <param name="Y">Vertical offset in pixels.</param>
/// <param name="Image">Image (relative URL).</param>
public sealed record StaffAvatarsAvatarLayer(int? X, int? Y, string? Image);
