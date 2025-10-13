namespace i28511.Hattrick.ApiTrick.Enums;

/// <summary>
/// Team spirit levels.
/// </summary>
public enum TeamSpirit
{
    /// <summary>Like the Cold War</summary>
    LikeColdWar = 0,
    
    /// <summary>Murderous</summary>
    Murderous = 1,
    
    /// <summary>Furious</summary>
    Furious = 2,
    
    /// <summary>Irritated</summary>
    Irritated = 3,
    
    /// <summary>Composed</summary>
    Composed = 4,
    
    /// <summary>Calm</summary>
    Calm = 5,
    
    /// <summary>Content</summary>
    Content = 6,
    
    /// <summary>Satisfied</summary>
    Satisfied = 7,
    
    /// <summary>Delirious</summary>
    Delirious = 8,
    
    /// <summary>Walking on clouds</summary>
    WalkingOnClouds = 9,
    
    /// <summary>Paradise on Earth!</summary>
    ParadiseOnEarth = 10
}

/// <summary>
/// Supporters popularity levels.
/// </summary>
public enum SupportersPopularity
{
    /// <summary>Murderous</summary>
    Murderous = 0,
    
    /// <summary>Furious</summary>
    Furious = 1,
    
    /// <summary>Irritated</summary>
    Irritated = 2,
    
    /// <summary>Calm</summary>
    Calm = 3,
    
    /// <summary>Content</summary>
    Content = 4,
    
    /// <summary>Satisfied</summary>
    Satisfied = 5,
    
    /// <summary>Delirious</summary>
    Delirious = 6,
    
    /// <summary>High on life</summary>
    HighOnLife = 7,
    
    /// <summary>Dancing in the streets</summary>
    DancingInTheStreets = 8,
    
    /// <summary>Sending you love poems</summary>
    SendingYouLovePoems = 9
}

/// <summary>
/// Self confidence levels.
/// </summary>
public enum SelfConfidence
{
    /// <summary>Non-existent</summary>
    NonExistent = 0,
    
    /// <summary>Disastrous</summary>
    Disastrous = 1,
    
    /// <summary>Wretched</summary>
    Wretched = 2,
    
    /// <summary>Poor</summary>
    Poor = 3,
    
    /// <summary>Decent</summary>
    Decent = 4,
    
    /// <summary>Strong</summary>
    Strong = 5,
    
    /// <summary>Wonderful</summary>
    Wonderful = 6,
    
    /// <summary>Slightly exaggerated</summary>
    SlightlyExaggerated = 7,
    
    /// <summary>Exaggerated</summary>
    Exaggerated = 8,
    
    /// <summary>Completely exaggerated</summary>
    CompletelyExaggerated = 9
}

/// <summary>
/// Supporter tier types.
/// </summary>
public enum SupporterTier
{
    /// <summary>Silver</summary>
    Silver = 0,
    
    /// <summary>Gold</summary>
    Gold = 1,
    
    /// <summary>Platinum</summary>
    Platinum = 2,
    
    /// <summary>Diamond</summary>
    Diamond = 3
}

/// <summary>
/// Training types.
/// </summary>
public enum TrainingType
{
    /// <summary>General (deprecated)</summary>
    [Obsolete("General training is deprecated")]
    General = 0,
    
    /// <summary>Stamina (deprecated)</summary>
    [Obsolete("Stamina training is deprecated")]
    Stamina = 1,
    
    /// <summary>Set pieces</summary>
    SetPieces = 2,
    
    /// <summary>Defending</summary>
    Defending = 3,
    
    /// <summary>Scoring</summary>
    Scoring = 4,
    
    /// <summary>Winger</summary>
    Winger = 5,
    
    /// <summary>Scoring and set pieces</summary>
    ScoringAndSetPieces = 6,
    
    /// <summary>Passing</summary>
    Passing = 7,
    
    /// <summary>Playmaking</summary>
    Playmaking = 8,
    
    /// <summary>Keeper</summary>
    Keeper = 9,
    
    /// <summary>Passing (defenders and midfielders)</summary>
    PassingDefendersMidfielders = 10,
    
    /// <summary>Defending (defenders and midfielders)</summary>
    DefendingDefendersMidfielders = 11,
    
    /// <summary>Winger (winger and attackers)</summary>
    WingerAttackers = 12
}

/// <summary>
/// Coach modifier levels.
/// </summary>
public enum CoachModifier
{
    /// <summary>100% defensive</summary>
    Defensive100 = -10,
    
    /// <summary>90% defensive</summary>
    Defensive90 = -9,
    
    /// <summary>80% defensive</summary>
    Defensive80 = -8,
    
    /// <summary>70% defensive</summary>
    Defensive70 = -7,
    
    /// <summary>60% defensive</summary>
    Defensive60 = -6,
    
    /// <summary>50% defensive</summary>
    Defensive50 = -5,
    
    /// <summary>40% defensive</summary>
    Defensive40 = -4,
    
    /// <summary>30% defensive</summary>
    Defensive30 = -3,
    
    /// <summary>20% defensive</summary>
    Defensive20 = -2,
    
    /// <summary>10% defensive</summary>
    Defensive10 = -1,
    
    /// <summary>Neutral</summary>
    Neutral = 0,
    
    /// <summary>10% offensive</summary>
    Offensive10 = 1,
    
    /// <summary>20% offensive</summary>
    Offensive20 = 2,
    
    /// <summary>30% offensive</summary>
    Offensive30 = 3,
    
    /// <summary>40% offensive</summary>
    Offensive40 = 4,
    
    /// <summary>50% offensive</summary>
    Offensive50 = 5,
    
    /// <summary>60% offensive</summary>
    Offensive60 = 6,
    
    /// <summary>70% offensive</summary>
    Offensive70 = 7,
    
    /// <summary>80% offensive</summary>
    Offensive80 = 8,
    
    /// <summary>90% offensive</summary>
    Offensive90 = 9,
    
    /// <summary>100% offensive</summary>
    Offensive100 = 10
}
