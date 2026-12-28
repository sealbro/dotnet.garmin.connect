using System;

namespace Garmin.Connect.Auth.External;

public class GarminConnectAuthenticationException : Exception
{
    public Code Code { get; init; } = Code.None;

    public GarminConnectAuthenticationException(string message) : base(message)
    {
    }

    public GarminConnectAuthenticationException(string message, Exception innerException) : base(message,
        innerException)
    {
    }
}

public enum Code : byte
{
    None = 0,
    CookiesNotFound = 1,
    CsrfTokenNotFound = 2,
    OAuth1TicketNotFound = 3,
    OAuth1TokenNotFound = 4,
    OAuth2TokenNotFound = 5,
    MfaBlockedCloudflare = 6,
    MfaInvalidCode = 7,
    OAuth1TokenRejected = 8,

    /// <summary>Garmin rejected the email or password.</summary>
    InvalidCredentials = 9,

    /// <summary>Garmin rate limited the login (HTTP 429 or 427).</summary>
    LoginRateLimited = 10,

    /// <summary>Garmin blocked or challenged the login (Cloudflare, captcha) or did not answer it.</summary>
    LoginBlocked = 11,

    /// <summary>Garmin accepted the login but its DI token service did not issue a token.</summary>
    DiTokenNotFound = 12,

    /// <summary>Garmin refused the saved DI refresh token, so a new login is needed.</summary>
    DiRefreshTokenRejected = 13
}