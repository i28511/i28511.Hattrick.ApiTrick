namespace i28511.Hattrick.ApiTrick.Files.Challenges;

/// <summary>Provider for the challenges file (friendly challenges).</summary>
public interface IChallengesProvider
{
    /// <summary>Gets the challenges data.</summary>
    /// <param name="request">The request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The challenges data.</returns>
    Task<ChallengesData> GetChallengesAsync(GetChallengesRequest request, CancellationToken cancellationToken = default);

    /// <summary>Challenges a team to a friendly (write action, needs <c>manage_challenges</c>) and returns the challenges.</summary>
    /// <exception cref="InsufficientPermissionException">The access token lacks <c>manage_challenges</c>.</exception>
    Task<ChallengesData> ChallengeAsync(ChallengeTeamRequest request, CancellationToken cancellationToken = default);

    /// <summary>Accepts a challenge (write action, needs <c>manage_challenges</c>).</summary>
    /// <exception cref="InsufficientPermissionException">The access token lacks <c>manage_challenges</c>.</exception>
    Task<ChallengesData> AcceptAsync(AcceptChallengeRequest request, CancellationToken cancellationToken = default);

    /// <summary>Declines a challenge (write action, needs <c>manage_challenges</c>).</summary>
    /// <exception cref="InsufficientPermissionException">The access token lacks <c>manage_challenges</c>.</exception>
    Task<ChallengesData> DeclineAsync(DeclineChallengeRequest request, CancellationToken cancellationToken = default);

    /// <summary>Withdraws a challenge the user made (write action, needs <c>manage_challenges</c>).</summary>
    /// <exception cref="InsufficientPermissionException">The access token lacks <c>manage_challenges</c>.</exception>
    Task<ChallengesData> WithdrawAsync(WithdrawChallengeRequest request, CancellationToken cancellationToken = default);
}
