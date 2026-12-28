using System;
using System.Text.Json.Serialization;

namespace Garmin.Connect.Auth;

/// <summary>
/// Token pair issued by Garmin's DI OAuth2 service, the login the Garmin Connect mobile app uses.
/// Garmin rotates the refresh token on every refresh, so a cache must store the latest one.
/// </summary>
public record DiOAuthToken
{
    [JsonPropertyName("access_token")]
    public string AccessToken { get; init; }

    [JsonPropertyName("refresh_token")]
    public string RefreshToken { get; init; }

    /// <summary>The DI client the token was issued to. A refresh must name the same client.</summary>
    [JsonPropertyName("client_id")]
    public string ClientId { get; init; }

    [JsonPropertyName("expires_at")]
    public DateTimeOffset ExpiresAt { get; init; }

    [JsonPropertyName("refresh_token_expires_at")]
    public DateTimeOffset RefreshTokenExpiresAt { get; init; }
}