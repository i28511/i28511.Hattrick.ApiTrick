namespace i28511.Hattrick.ApiTrick.Enums;

/// <summary>
/// Match type identifiers.
/// </summary>
public enum MatchType
{
    /// <summary>League match</summary>
    LeagueMatch = 1,
    
    /// <summary>Qualification match</summary>
    QualificationMatch = 2,
    
    /// <summary>Cup match (standard league match)</summary>
    CupMatch = 3,
    
    /// <summary>Friendly (normal rules)</summary>
    FriendlyNormalRules = 4,
    
    /// <summary>Friendly (cup rules)</summary>
    FriendlyCupRules = 5,
    
    /// <summary>Reserved for future use</summary>
    Reserved1 = 6,
    
    /// <summary>Hattrick Masters</summary>
    HattrickMasters = 7,
    
    /// <summary>International friendly (normal rules)</summary>
    InternationalFriendlyNormalRules = 8,
    
    /// <summary>International friendly (cup rules)</summary>
    InternationalFriendlyCupRules = 9,
    
    /// <summary>National teams competition match (normal rules)</summary>
    NationalTeamsCompetitionMatchNormalRules = 10,
    
    /// <summary>National teams competition match (cup rules)</summary>
    NationalTeamsCompetitionMatchCupRules = 11,
    
    /// <summary>National teams friendly</summary>
    NationalTeamsFriendly = 12,
    
    /// <summary>Tournament league match</summary>
    TournamentLeagueMatch = 50,
    
    /// <summary>Tournament playoff match</summary>
    TournamentPlayoffMatch = 51,
    
    /// <summary>Duel</summary>
    Duel = 61,
    
    /// <summary>Ladder match</summary>
    LadderMatch = 62,
    
    /// <summary>Preparation match</summary>
    PreparationMatch = 80,
    
    /// <summary>Youth league match</summary>
    YouthLeagueMatch = 100,
    
    /// <summary>Youth friendly match</summary>
    YouthFriendlyMatch = 101,
    
    /// <summary>Reserved</summary>
    Reserved2 = 102,
    
    /// <summary>Youth friendly match (cup rules)</summary>
    YouthFriendlyMatchCupRules = 103,
    
    /// <summary>Reserved</summary>
    Reserved3 = 104,
    
    /// <summary>Youth international friendly match</summary>
    YouthInternationalFriendlyMatch = 105,
    
    /// <summary>Youth international friendly match (cup rules)</summary>
    YouthInternationalFriendlyMatchCupRules = 106,
    
    /// <summary>Reserved</summary>
    Reserved4 = 107
}

/// <summary>
/// Match status.
/// </summary>
public enum MatchStatus
{
    /// <summary>Not started</summary>
    NotStarted = 0,
    
    /// <summary>Ongoing</summary>
    Ongoing = 1,
    
    /// <summary>Finished</summary>
    Finished = 2
}

/// <summary>
/// Match tactics.
/// </summary>
public enum MatchTacticType
{
    /// <summary>Normal</summary>
    Normal = 0,
    
    /// <summary>Pressing</summary>
    Pressing = 1,
    
    /// <summary>Counter-attacks</summary>
    CounterAttacks = 2,
    
    /// <summary>Attack in the middle</summary>
    AttackInTheMiddle = 3,
    
    /// <summary>Attack in wings</summary>
    AttackInWings = 4,
    
    /// <summary>Play creatively</summary>
    PlayCreatively = 7,
    
    /// <summary>Long shots</summary>
    LongShots = 8
}

/// <summary>
/// Match team attitude.
/// </summary>
public enum MatchTeamAttitude
{
    /// <summary>Play it cool</summary>
    PlayItCool = -1,
    
    /// <summary>Normal</summary>
    Normal = 0,
    
    /// <summary>Match of the season</summary>
    MatchOfTheSeason = 1
}

/// <summary>
/// Match part.
/// </summary>
public enum MatchPart
{
    /// <summary>Before the match started</summary>
    BeforeMatchStarted = 0,
    
    /// <summary>First half</summary>
    FirstHalf = 1,
    
    /// <summary>Second half (including added time)</summary>
    SecondHalf = 2,
    
    /// <summary>Overtime</summary>
    Overtime = 3,
    
    /// <summary>Penalty contest</summary>
    PenaltyContest = 4
}

/// <summary>
/// Match rules.
/// </summary>
public enum MatchRuleType
{
    /// <summary>No rules</summary>
    NoRules = 0,
    
    /// <summary>Homegrown players</summary>
    HomegrownPlayers = 1,
    
    /// <summary>Under 20 (including 20)</summary>
    Under20 = 2,
    
    /// <summary>Over 33 (including 33)</summary>
    Over33 = 3
}

/// <summary>
/// Match position behaviour.
/// </summary>
public enum MatchBehaviour
{
    /// <summary>No change</summary>
    NoChange = -1,
    
    /// <summary>Normal</summary>
    Normal = 0,
    
    /// <summary>Offensive</summary>
    Offensive = 1,
    
    /// <summary>Defensive</summary>
    Defensive = 2,
    
    /// <summary>Towards middle</summary>
    TowardsMiddle = 3,
    
    /// <summary>Towards wing</summary>
    TowardsWing = 4,
    
    /// <summary>Extra forward</summary>
    ExtraForward = 5,
    
    /// <summary>Extra inner midfield</summary>
    ExtraInnerMidfield = 6,
    
    /// <summary>Extra defender</summary>
    ExtraDefender = 7
}

/// <summary>
/// Match order types.
/// </summary>
public enum MatchOrderType
{
    /// <summary>Normal substitution or behaviour change</summary>
    Substitution = 1,
    
    /// <summary>Player swap</summary>
    PlayerSwap = 3
}
