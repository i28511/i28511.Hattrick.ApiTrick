namespace i28511.Hattrick.ApiTrick.Files.YouthAvatars;

/// <summary>youthavatars: the avatars of the players of a youth team.</summary>
public sealed record YouthAvatarsData
{
    /// <summary>Youth team ID.</summary>
    public required long YouthTeamId { get; init; }

    /// <summary>The youth players and their avatars.</summary>
    public required IReadOnlyList<YouthAvatarsPlayer> Players { get; init; }
}

/// <summary>A youth player's avatar.</summary>
/// <param name="YouthPlayerId">Youth player ID.</param>
/// <param name="Avatar">The avatar, or null when missing.</param>
public sealed record YouthAvatarsPlayer(long YouthPlayerId, YouthAvatarsAvatar? Avatar);

/// <summary>An avatar: a background and image layers drawn in order.</summary>
/// <param name="BackgroundImage">Relative URL of the background image.</param>
/// <param name="Layers">Image layers, bottom first.</param>
public sealed record YouthAvatarsAvatar(string? BackgroundImage, IReadOnlyList<YouthAvatarsLayer> Layers);

/// <summary>An avatar layer.</summary>
/// <param name="X">Horizontal offset in pixels.</param>
/// <param name="Y">Vertical offset in pixels.</param>
/// <param name="Image">Relative URL of the image.</param>
public sealed record YouthAvatarsLayer(int? X, int? Y, string? Image);
