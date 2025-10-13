namespace i28511.Hattrick.ApiTrick.Enums;

/// <summary>
/// Achievement category types.
/// </summary>
public enum AchievementCategoryType
{
    /// <summary>Ranking achievements</summary>
    Ranking = 1,
    
    /// <summary>Team achievements</summary>
    Team = 2,
    
    /// <summary>Match achievements</summary>
    Matches = 3,
    
    /// <summary>Manager achievements</summary>
    Manager = 4,
    
    /// <summary>Special awards</summary>
    SpecialAwards = 5,
    
    /// <summary>Supporter achievements</summary>
    Supporter = 6
}

/// <summary>
/// Arena match statistics types.
/// </summary>
public enum ArenaMatchType
{
    /// <summary>Show statistics for all types of games</summary>
    All = 0,
    
    /// <summary>Shows statistics for all competition games</summary>
    CompOnly = 1,
    
    /// <summary>Shows statistics only for series games</summary>
    LeagueOnly = 2,
    
    /// <summary>Shows statistics only for friendly games</summary>
    FriendlyOnly = 3
}

/// <summary>
/// Weather conditions.
/// </summary>
public enum WeatherType
{
    /// <summary>Rain</summary>
    Rain = 0,
    
    /// <summary>Overcast</summary>
    Overcast = 1,
    
    /// <summary>Partially cloudy</summary>
    PartiallyCloudy = 2,
    
    /// <summary>Sunny</summary>
    Sunny = 3
}
