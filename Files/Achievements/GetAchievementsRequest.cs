namespace i28511.Hattrick.ApiTrick.Files.Achievements;

/// <summary>
/// Request for achievements data.
/// </summary>
public sealed record GetAchievementsRequest : HattrickRequest
{
    internal override string FileName => "achievements";

    /// <summary>
    /// User ID to get achievements for. If null, returns achievements for the authenticated user.
    /// </summary>
    [QueryParameter("userID")]
    public int? UserId { get; init; }
}
