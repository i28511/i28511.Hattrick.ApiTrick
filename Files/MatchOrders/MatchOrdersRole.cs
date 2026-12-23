namespace i28511.Hattrick.ApiTrick.Files.MatchOrders;

/// <summary>
/// Lineup role (CHPP <c>RoleID</c>): field positions, bench slots, set pieces taker, captain and penalty
/// takers. Used by matchorders and matchlineup.
/// </summary>
public enum MatchOrdersRole
{
    /// <summary>Set pieces taker.</summary>
    SetPieces = 17,

    /// <summary>Captain.</summary>
    Captain = 18,

    /// <summary>Replaced player 1 (matchlineup).</summary>
    ReplacedPlayer1 = 19,

    /// <summary>Replaced player 2 (matchlineup).</summary>
    ReplacedPlayer2 = 20,

    /// <summary>Replaced player 3 (matchlineup).</summary>
    ReplacedPlayer3 = 21,

    /// <summary>Penalty taker 1.</summary>
    PenaltyTaker1 = 22,

    /// <summary>Penalty taker 2.</summary>
    PenaltyTaker2 = 23,

    /// <summary>Penalty taker 3.</summary>
    PenaltyTaker3 = 24,

    /// <summary>Penalty taker 4.</summary>
    PenaltyTaker4 = 25,

    /// <summary>Penalty taker 5.</summary>
    PenaltyTaker5 = 26,

    /// <summary>Penalty taker 6.</summary>
    PenaltyTaker6 = 27,

    /// <summary>Penalty taker 7.</summary>
    PenaltyTaker7 = 28,

    /// <summary>Penalty taker 8.</summary>
    PenaltyTaker8 = 29,

    /// <summary>Penalty taker 9.</summary>
    PenaltyTaker9 = 30,

    /// <summary>Penalty taker 10.</summary>
    PenaltyTaker10 = 31,

    /// <summary>Penalty taker 11.</summary>
    PenaltyTaker11 = 32,

    /// <summary>Keeper.</summary>
    Keeper = 100,

    /// <summary>Right back.</summary>
    RightBack = 101,

    /// <summary>Right central defender.</summary>
    RightCentralDefender = 102,

    /// <summary>Middle central defender.</summary>
    MiddleCentralDefender = 103,

    /// <summary>Left central defender.</summary>
    LeftCentralDefender = 104,

    /// <summary>Left back.</summary>
    LeftBack = 105,

    /// <summary>Right winger.</summary>
    RightWinger = 106,

    /// <summary>Right inner midfielder.</summary>
    RightInnerMidfield = 107,

    /// <summary>Middle inner midfielder.</summary>
    MiddleInnerMidfield = 108,

    /// <summary>Left inner midfielder.</summary>
    LeftInnerMidfield = 109,

    /// <summary>Left winger.</summary>
    LeftWinger = 110,

    /// <summary>Right forward.</summary>
    RightForward = 111,

    /// <summary>Middle forward.</summary>
    MiddleForward = 112,

    /// <summary>Left forward.</summary>
    LeftForward = 113,

    /// <summary>Substitute keeper (old bench layout).</summary>
    OldSubstituteKeeper = 114,

    /// <summary>Substitute defender (old bench layout).</summary>
    OldSubstituteDefender = 115,

    /// <summary>Substitute inner midfielder (old bench layout).</summary>
    OldSubstituteInnerMidfield = 116,

    /// <summary>Substitute winger (old bench layout).</summary>
    OldSubstituteWinger = 117,

    /// <summary>Substitute forward (old bench layout).</summary>
    OldSubstituteForward = 118,

    /// <summary>Bench: keeper.</summary>
    SubstituteKeeper1 = 200,

    /// <summary>Bench: central defender.</summary>
    SubstituteCentralDefender1 = 201,

    /// <summary>Bench: wing back.</summary>
    SubstituteWingBack1 = 202,

    /// <summary>Bench: inner midfielder.</summary>
    SubstituteInnerMidfield1 = 203,

    /// <summary>Bench: forward.</summary>
    SubstituteForward1 = 204,

    /// <summary>Bench: winger.</summary>
    SubstituteWinger1 = 205,

    /// <summary>Bench: extra substitute.</summary>
    SubstituteExtra1 = 206,

    /// <summary>Bench: second keeper.</summary>
    SubstituteKeeper2 = 207,

    /// <summary>Bench: second central defender.</summary>
    SubstituteCentralDefender2 = 208,

    /// <summary>Bench: second wing back.</summary>
    SubstituteWingBack2 = 209,

    /// <summary>Bench: second inner midfielder.</summary>
    SubstituteInnerMidfield2 = 210,

    /// <summary>Bench: second forward.</summary>
    SubstituteForward2 = 211,

    /// <summary>Bench: second winger.</summary>
    SubstituteWinger2 = 212,

    /// <summary>Bench: second extra substitute.</summary>
    SubstituteExtra2 = 213
}
