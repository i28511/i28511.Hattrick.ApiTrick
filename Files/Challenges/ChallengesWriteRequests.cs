using i28511.Hattrick.OAuth.Models;

namespace i28511.Hattrick.ApiTrick.Files.Challenges;

/// <summary>Where a challenged friendly is played.</summary>
public enum ChallengesMatchPlace
{
    /// <summary>At the challenger's arena.</summary>
    Home = 0,

    /// <summary>At the opponent's arena.</summary>
    Away = 1,

    /// <summary>At a neutral arena (<see cref="ChallengeTeamRequest.NeutralArenaId"/>).</summary>
    Neutral = 2
}

/// <summary>Rules of a challenged friendly.</summary>
public enum ChallengesMatchRules
{
    /// <summary>Normal friendly.</summary>
    Normal = 0,

    /// <summary>Friendly with cup rules (extra time and penalties).</summary>
    CupRules = 1
}

/// <summary>
/// Write action <c>challenges/challenge</c>: challenges a team to a friendly. Needs the extended permission
/// <c>manage_challenges</c> (<see cref="ChppWriteActions.Challenge"/>); the response is the challenges list.
/// </summary>
public sealed record ChallengeTeamRequest : HattrickRequest
{
    internal override string FileName => "challenges";

    internal override OAuthScope? RequiredScope => ChppWriteActions.Challenge.RequiredScope;

    /// <summary>The CHPP action: <c>challenge</c>.</summary>
    [QueryParameter("actionType")]
    public string ActionType => ChppWriteActions.Challenge.ActionType;

    /// <summary>The challenging team. Null uses the user's primary team.</summary>
    [QueryParameter("teamId")]
    public long? TeamId { get; init; }

    /// <summary>The team to challenge.</summary>
    [QueryParameter("opponentTeamId")]
    public required long OpponentTeamId { get; init; }

    /// <summary>Normal friendly or cup rules.</summary>
    [QueryParameter("matchType")]
    public ChallengesMatchRules? MatchRules { get; init; }

    /// <summary>Where the match is played.</summary>
    [QueryParameter("matchPlace")]
    public ChallengesMatchPlace? MatchPlace { get; init; }

    /// <summary>Arena for a neutral match.</summary>
    [QueryParameter("neutralArenaId")]
    public long? NeutralArenaId { get; init; }

    /// <summary>Whether it is a weekend friendly (otherwise midweek).</summary>
    [QueryParameter("isWeekendFriendly")]
    public bool? IsWeekendFriendly { get; init; }
}

/// <summary>Base of the actions on an existing challenge (accept, decline, withdraw).</summary>
public abstract record ChallengeAnswerRequest : HattrickRequest
{
    internal override string FileName => "challenges";

    internal override OAuthScope? RequiredScope => OAuthScope.ManageChallenges;

    /// <summary>The team. Null uses the user's primary team.</summary>
    [QueryParameter("teamId")]
    public long? TeamId { get; init; }

    /// <summary>The challenge (training match) ID, from <c>GetChallengesAsync</c>.</summary>
    [QueryParameter("trainingMatchId")]
    public required long TrainingMatchId { get; init; }

    /// <summary>Whether it is a weekend friendly.</summary>
    [QueryParameter("isWeekendFriendly")]
    public bool? IsWeekendFriendly { get; init; }
}

/// <summary>Write action <c>challenges/accept</c> (needs <c>manage_challenges</c>).</summary>
public sealed record AcceptChallengeRequest : ChallengeAnswerRequest
{
    /// <summary>The CHPP action: <c>accept</c>.</summary>
    [QueryParameter("actionType")]
    public string ActionType => ChppWriteActions.AcceptChallenge.ActionType;
}

/// <summary>Write action <c>challenges/decline</c> (needs <c>manage_challenges</c>).</summary>
public sealed record DeclineChallengeRequest : ChallengeAnswerRequest
{
    /// <summary>The CHPP action: <c>decline</c>.</summary>
    [QueryParameter("actionType")]
    public string ActionType => ChppWriteActions.DeclineChallenge.ActionType;
}

/// <summary>Write action <c>challenges/withdraw</c>: withdraws a challenge the user made (needs <c>manage_challenges</c>).</summary>
public sealed record WithdrawChallengeRequest : ChallengeAnswerRequest
{
    /// <summary>The CHPP action: <c>withdraw</c>.</summary>
    [QueryParameter("actionType")]
    public string ActionType => ChppWriteActions.WithdrawChallenge.ActionType;
}
