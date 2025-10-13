namespace i28511.Hattrick.ApiTrick
{
    /// <summary>
    /// Provides OAuth 1.0a authentication for Hattrick API.
    /// </summary>
    public interface IOAuthProvider
    {
        /// <summary>
        /// Gets a request token from Hattrick.
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Request token and secret.</returns>
        Task<(string Token, string TokenSecret)> GetRequestTokenAsync(CancellationToken ct = default);
        /// <summary>
        /// Exchanges a request token for an access token.
        /// </summary>
        /// <param name="requestToken">The request token.</param>
        /// <param name="requestTokenSecret">The request token secret.</param>
        /// <param name="verifier">The verification code from Hattrick.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Access token and secret.</returns>
        Task<(string AccessToken, string AccessTokenSecret)> GetAccessTokenAsync(
            string requestToken, 
            string requestTokenSecret, 
            string verifier, 
            CancellationToken ct = default);
        /// <summary>
        /// Gets the authorization URL where the user should authenticate.
        /// </summary>
        /// <param name="requestToken">The request token.</param>
        /// <returns>Authorization URL.</returns>
        string GetAuthorizationUrl(string requestToken);
    }
}
