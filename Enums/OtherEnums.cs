namespace i28511.Hattrick.ApiTrick.Enums;

/// <summary>
/// Source system.
/// </summary>
public enum SourceSystem
{
    /// <summary>Hattrick main system</summary>
    Hattrick = 0,
    
    /// <summary>Youth system</summary>
    Youth = 1,
    
    /// <summary>HTO integrated (for tournaments, etc.)</summary>
    HtoIntegrated = 2
}

/// <summary>
/// Bookmark types.
/// </summary>
public enum BookmarkType
{
    /// <summary>Teams and users</summary>
    TeamsAndUsers = 1,
    
    /// <summary>Players</summary>
    Players = 2,
    
    /// <summary>Matches</summary>
    Matches = 3,
    
    /// <summary>Forum users</summary>
    ForumUsers = 4,
    
    /// <summary>League units</summary>
    LeagueUnits = 5,
    
    /// <summary>Youth teams</summary>
    YouthTeams = 6,
    
    /// <summary>Youth players</summary>
    YouthPlayers = 7,
    
    /// <summary>Youth matches</summary>
    YouthMatches = 8,
    
    /// <summary>Youth leagues</summary>
    YouthLeagues = 9,
    
    /// <summary>Forum posts</summary>
    ForumPosts = 10,
    
    /// <summary>Forum threads</summary>
    ForumThreads = 11
}

/// <summary>
/// Staff types.
/// </summary>
public enum StaffType
{
    /// <summary>Assistant trainer</summary>
    AssistantTrainer = 1,
    
    /// <summary>Medic</summary>
    Medic = 2,
    
    /// <summary>Spokesperson</summary>
    Spokesperson = 3,
    
    /// <summary>Sport psychologist</summary>
    SportPsychologist = 4,
    
    /// <summary>Form coach</summary>
    FormCoach = 5,
    
    /// <summary>Financial director</summary>
    FinancialDirector = 6,
    
    /// <summary>Tactical assistant</summary>
    TacticalAssistant = 7
}

/// <summary>
/// Tournament types.
/// </summary>
public enum TournamentType
{
    /// <summary>Single match</summary>
    SingleMatch = 1,
    
    /// <summary>League</summary>
    League = 2,
    
    /// <summary>League with playoffs</summary>
    LeagueWithPlayoffs = 3,
    
    /// <summary>Cup</summary>
    Cup = 4,
    
    /// <summary>Double elimination cup</summary>
    DoubleEliminationCup = 5,
    
    /// <summary>Ladder</summary>
    Ladder = 6,
    
    /// <summary>Swiss tournament</summary>
    SwissTournament = 8,
    
    /// <summary>Division battle</summary>
    DivisionBattle = 10,
    
    /// <summary>Wildcards</summary>
    Wildcards = 11,
    
    /// <summary>World Cup</summary>
    WorldCup = 12
}

/// <summary>
/// Cup levels.
/// </summary>
public enum CupLevel
{
    /// <summary>National cup</summary>
    NationalCup = 1,
    
    /// <summary>Challenger cup</summary>
    ChallengerCup = 2,
    
    /// <summary>Consolation cup</summary>
    ConsolationCup = 3
}

/// <summary>
/// Cup level index.
/// </summary>
public enum CupLevelIndex
{
    /// <summary>Emerald</summary>
    Emerald = 1,
    
    /// <summary>Ruby</summary>
    Ruby = 2,
    
    /// <summary>Sapphire</summary>
    Sapphire = 3
}
