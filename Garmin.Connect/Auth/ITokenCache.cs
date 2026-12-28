using System.Threading;
using System.Threading.Tasks;

namespace Garmin.Connect.Auth;

public interface ITokenCache
{
    Task<OAuth2Token> GetOAuth2Token(CancellationToken cancellationToken);
    Task SetOAuth2Token(OAuth2Token token, CancellationToken cancellationToken);
    Task<OAuth1Token> GetOAuth1Token(CancellationToken cancellationToken) => Task.FromResult<OAuth1Token>(null);
    Task SetOAuth1Token(OAuth1Token token, CancellationToken cancellationToken) => Task.CompletedTask;

    /// <summary>
    /// Returns the saved DI token even when its access token has expired: its refresh token
    /// renews it without a new login.
    /// </summary>
    Task<DiOAuthToken> GetDiToken(CancellationToken cancellationToken) => Task.FromResult<DiOAuthToken>(null);

    /// <summary>
    /// Saves the DI token, replacing the previous one. Garmin issues a new refresh token on every
    /// refresh and the old one stops working, so a cache must never keep the older value.
    /// </summary>
    Task SetDiToken(DiOAuthToken token, CancellationToken cancellationToken) => Task.CompletedTask;
}
