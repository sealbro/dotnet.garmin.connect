using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Garmin.Connect.Auth.External;

namespace Garmin.Connect.Auth;

/// <summary>
/// Logs in the way the Garmin Connect iOS app does: credentials to the mobile SSO API, then the
/// service ticket is exchanged for DI OAuth2 tokens, which refresh without another login.
/// </summary>
internal sealed class GarminMobileAuthenticationService
{
    private const string IosSsoClientId = "GCM_IOS_DARK";
    private const string IosLoginUserAgent =
        "Mozilla/5.0 (iPhone; CPU iPhone OS 18_7 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Mobile/15E148";
    private const string NativeApiUserAgent = "GCM-Android-5.23";
    // A grant type name, not a host: it stays on garmin.com for China accounts too.
    private const string ServiceTicketGrantType =
        "https://connectapi.garmin.com/di-oauth2-service/oauth/grant/service_ticket";

    // Garmin retires DI client ids over time, so newer ones go first.
    private static readonly string[] DiClientIds =
    [
        "GARMIN_CONNECT_MOBILE_ANDROID_DI_2025Q2",
        "GARMIN_CONNECT_MOBILE_ANDROID_DI_2024Q4",
        "GARMIN_CONNECT_MOBILE_ANDROID_DI",
        "GARMIN_CONNECT_MOBILE_IOS_DI"
    ];

    private readonly HttpClient _httpClient;
    private readonly IAuthParameters _authParameters;
    private readonly IMfaCodeProvider _mfaCodeProvider;

    /// <summary>
    /// Pause between loading the sign-in page and posting credentials. Cloudflare flags an
    /// immediate GET then POST as a bot.
    /// </summary>
    internal (TimeSpan Min, TimeSpan Max) CredentialsDelay { get; set; } =
        (TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5));

    public GarminMobileAuthenticationService(HttpClient httpClient, IAuthParameters authParameters,
        IMfaCodeProvider mfaCodeProvider)
    {
        _httpClient = httpClient;
        _authParameters = authParameters;
        _mfaCodeProvider = mfaCodeProvider;
    }

    private string SsoUrl => $"https://sso.{_authParameters.Domain}";
    private string ServiceUrl => $"https://mobile.integration.{_authParameters.Domain}/gcm/ios";
    private string TokenUrl => $"https://diauth.{_authParameters.Domain}/di-oauth2-service/oauth/token";
    private string SignInPageUrl => $"{SsoUrl}/mobile/sso/en_US/sign-in?{Query(("clientId", IosSsoClientId), ("service", ServiceUrl))}";
    private string MobileApiQuery => Query(("clientId", IosSsoClientId), ("locale", "en-US"), ("service", ServiceUrl));

    public async Task<DiOAuthToken> LoginAsync(CancellationToken cancellationToken)
    {
        var cookies = new CookieHeader();

        // Without the cookies and Referer of the sign-in page, Garmin answers the credentials with 429.
        await LoadSignInPage(cookies, cancellationToken);
        await Task.Delay(RandomCredentialsDelay(), cancellationToken);

        var ticket = await PostCredentials(cookies, cancellationToken);

        return await ExchangeServiceTicket(ticket, cancellationToken);
    }

    public async Task<DiOAuthToken> RefreshAsync(DiOAuthToken token, CancellationToken cancellationToken)
    {
        using var response = await PostToTokenService(token.ClientId, new Dictionary<string, string>
        {
            ["grant_type"] = "refresh_token",
            ["client_id"] = token.ClientId,
            ["refresh_token"] = token.RefreshToken
        }, cancellationToken);

        if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            throw new GarminConnectAuthenticationException($"Garmin rejected the DI token refresh. {(int)response.StatusCode}")
            { Code = Code.DiRefreshTokenRejected };

        if (!response.IsSuccessStatusCode)
            throw new GarminConnectAuthenticationException($"DI token refresh failed. {(int)response.StatusCode}")
            { Code = IsRateLimited(response.StatusCode) ? Code.LoginRateLimited : Code.DiTokenNotFound };

        var refreshed = await ReadToken(response, token.ClientId, cancellationToken);

        return refreshed ?? throw new GarminConnectAuthenticationException("DI token refresh returned no access token.")
        { Code = Code.DiTokenNotFound };
    }

    private async Task LoadSignInPage(CookieHeader cookies, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, SignInPageUrl);
        request.Headers.TryAddWithoutValidation("User-Agent", IosLoginUserAgent);
        request.Headers.TryAddWithoutValidation("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");
        request.Headers.TryAddWithoutValidation("Accept-Language", "en-US,en;q=0.9");

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        ThrowIfBlocked(response.StatusCode, "Mobile sign-in page");

        if (!response.IsSuccessStatusCode)
            throw new GarminConnectAuthenticationException($"Mobile sign-in page failed. {(int)response.StatusCode}")
            { Code = Code.LoginBlocked };

        cookies.AddFrom(response);
    }

    private async Task<string> PostCredentials(CookieHeader cookies, CancellationToken cancellationToken)
    {
        var credentials = _authParameters.GetFormParameters();
        var body = new Dictionary<string, object>
        {
            ["username"] = credentials["username"],
            ["password"] = credentials["password"],
            ["rememberMe"] = true,
            ["captchaToken"] = ""
        };

        using var document = await PostMobileApi("/mobile/api/login", body, cookies, cancellationToken);
        var root = document.RootElement;

        switch (ResponseStatus(root))
        {
            case "SUCCESSFUL":
                return ServiceTicket(root);
            case "MFA_REQUIRED":
                return await VerifyMfaCode(MfaMethod(root), cookies, cancellationToken);
            case "INVALID_USERNAME_PASSWORD":
                throw new GarminConnectAuthenticationException("Garmin rejected the email or password.")
                { Code = Code.InvalidCredentials };
            case "CAPTCHA_REQUIRED":
                throw new GarminConnectAuthenticationException("Garmin asked for a captcha.")
                { Code = Code.LoginBlocked };
            case var status:
                throw new GarminConnectAuthenticationException($"Mobile login failed. responseStatus={status ?? "unknown"}")
                { Code = Code.LoginBlocked };
        }
    }

    private async Task<string> VerifyMfaCode(string mfaMethod, CookieHeader cookies, CancellationToken cancellationToken)
    {
        var mfaCode = await _mfaCodeProvider.GetMfaCodeAsync();
        if (string.IsNullOrWhiteSpace(mfaCode))
            throw new GarminConnectAuthenticationException("MFA Code provided is empty!") { Code = Code.MfaInvalidCode };

        var body = new Dictionary<string, object>
        {
            ["mfaMethod"] = mfaMethod,
            ["mfaVerificationCode"] = mfaCode.Trim(),
            ["rememberMyBrowser"] = true,
            ["reconsentList"] = Array.Empty<string>(),
            ["mfaSetup"] = false
        };

        using var document = await PostMobileApi("/mobile/api/mfa/verifyCode", body, cookies, cancellationToken);
        var root = document.RootElement;

        if (ResponseStatus(root) == "SUCCESSFUL")
            return ServiceTicket(root);

        throw new GarminConnectAuthenticationException("MFA: MFA Code rejected by Garmin.") { Code = Code.MfaInvalidCode };
    }

    private async Task<JsonDocument> PostMobileApi(string path, object body, CookieHeader cookies,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, $"{SsoUrl}{path}?{MobileApiQuery}");
        request.Headers.TryAddWithoutValidation("User-Agent", IosLoginUserAgent);
        request.Headers.TryAddWithoutValidation("Accept", "application/json, text/plain, */*");
        request.Headers.TryAddWithoutValidation("Accept-Language", "en-US,en;q=0.9");
        request.Headers.TryAddWithoutValidation("Origin", SsoUrl);
        request.Headers.TryAddWithoutValidation("Referer", SignInPageUrl);
        if (!cookies.IsEmpty)
            request.Headers.TryAddWithoutValidation("Cookie", cookies.ToString());
        request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        ThrowIfBlocked(response.StatusCode, "Mobile login");
        cookies.AddFrom(response);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(content);
        }
        catch (JsonException)
        {
            // An HTML page instead of JSON is a Cloudflare challenge or an outage page.
            throw new GarminConnectAuthenticationException($"Mobile login answered without JSON. {(int)response.StatusCode}")
            { Code = Code.LoginBlocked };
        }

        if (IsRateLimitedInBody(document.RootElement))
        {
            document.Dispose();
            throw new GarminConnectAuthenticationException("Mobile login rate limited.") { Code = Code.LoginRateLimited };
        }

        return document;
    }

    private async Task<DiOAuthToken> ExchangeServiceTicket(string ticket, CancellationToken cancellationToken)
    {
        HttpStatusCode? lastStatus = null;

        foreach (var clientId in DiClientIds)
        {
            using var response = await PostToTokenService(clientId, new Dictionary<string, string>
            {
                ["client_id"] = clientId,
                ["service_ticket"] = ticket,
                ["grant_type"] = ServiceTicketGrantType,
                ["service_url"] = ServiceUrl
            }, cancellationToken);

            if (IsRateLimited(response.StatusCode))
                throw new GarminConnectAuthenticationException("DI token exchange rate limited.") { Code = Code.LoginRateLimited };

            lastStatus = response.StatusCode;
            if (!response.IsSuccessStatusCode)
                continue;

            var token = await ReadToken(response, clientId, cancellationToken);
            if (token is not null)
                return token;
        }

        throw new GarminConnectAuthenticationException(
            $"Garmin accepted the login but issued no DI token. {(int?)lastStatus}")
        { Code = Code.DiTokenNotFound };
    }

    private async Task<HttpResponseMessage> PostToTokenService(string clientId, Dictionary<string, string> form,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, TokenUrl);
        request.Headers.TryAddWithoutValidation("User-Agent", NativeApiUserAgent);
        request.Headers.TryAddWithoutValidation("Accept", "application/json");
        request.Headers.TryAddWithoutValidation("Cache-Control", "no-cache");
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic",
            Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientId}:")));
        request.Content = new FormUrlEncodedContent(form);

        return await _httpClient.SendAsync(request, cancellationToken);
    }

    private static async Task<DiOAuthToken> ReadToken(HttpResponseMessage response, string requestedClientId,
        CancellationToken cancellationToken)
    {
        OAuth2Token token;
        try
        {
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            token = JsonSerializer.Deserialize<OAuth2Token>(content);
        }
        catch (JsonException)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(token?.AccessToken))
            return null;

        var now = DateTimeOffset.UtcNow;
        return new DiOAuthToken
        {
            AccessToken = token.AccessToken,
            RefreshToken = token.RefreshToken,
            ClientId = ClientIdFromJwt(token.AccessToken) ?? requestedClientId,
            ExpiresAt = now.AddSeconds(token.ExpiresIn),
            RefreshTokenExpiresAt = now.AddSeconds(token.RefreshTokenExpiresIn)
        };
    }

    /// <summary>
    /// The token service can issue the token to a different client than the one asked for, and a
    /// refresh must name the client in the token. The signature is not checked: the value only picks
    /// which client to refresh as, and Garmin validates the token itself.
    /// </summary>
    private static string ClientIdFromJwt(string jwt)
    {
        var parts = jwt.Split('.');
        if (parts.Length < 2)
            return null;

        try
        {
            var payload = parts[1].Replace('-', '+').Replace('_', '/');
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');

            using var document = JsonDocument.Parse(Convert.FromBase64String(payload));
            return document.RootElement.TryGetProperty("client_id", out var clientId)
                   && clientId.ValueKind == JsonValueKind.String
                ? clientId.GetString()
                : null;
        }
        catch (Exception e) when (e is FormatException or JsonException)
        {
            return null;
        }
    }

    private static void ThrowIfBlocked(HttpStatusCode status, string step)
    {
        if (IsRateLimited(status))
            throw new GarminConnectAuthenticationException($"{step} rate limited. {(int)status}") { Code = Code.LoginRateLimited };

        if (status == HttpStatusCode.Forbidden)
            throw new GarminConnectAuthenticationException($"{step} blocked by Cloudflare. 403") { Code = Code.LoginBlocked };
    }

    // 427 is not a standard status, but Garmin's SSO answers with it when it blocks a login.
    private static bool IsRateLimited(HttpStatusCode status) => status is HttpStatusCode.TooManyRequests or (HttpStatusCode)427;

    private static bool IsRateLimitedInBody(JsonElement root) =>
        root.ValueKind == JsonValueKind.Object
        && root.TryGetProperty("error", out var error)
        && error.ValueKind == JsonValueKind.Object
        && error.TryGetProperty("status-code", out var statusCode)
        && statusCode.ToString() == "429";

    private static string ResponseStatus(JsonElement root) =>
        root.ValueKind == JsonValueKind.Object
        && root.TryGetProperty("responseStatus", out var status)
        && status.ValueKind == JsonValueKind.Object
        && status.TryGetProperty("type", out var type)
            ? type.GetString()
            : null;

    private static string ServiceTicket(JsonElement root) =>
        root.TryGetProperty("serviceTicketId", out var ticket) && !string.IsNullOrWhiteSpace(ticket.GetString())
            ? ticket.GetString()
            : throw new GarminConnectAuthenticationException("Mobile login succeeded but returned no service ticket.")
            { Code = Code.OAuth1TicketNotFound };

    private static string MfaMethod(JsonElement root) =>
        root.TryGetProperty("customerMfaInfo", out var info)
        && info.ValueKind == JsonValueKind.Object
        && info.TryGetProperty("mfaLastMethodUsed", out var method)
        && method.ValueKind == JsonValueKind.String
            ? method.GetString()
            : "email";

    private TimeSpan RandomCredentialsDelay()
    {
        var (min, max) = CredentialsDelay;
        return max <= min ? min : min + TimeSpan.FromMilliseconds(Random.Shared.NextDouble() * (max - min).TotalMilliseconds);
    }

    private static string Query(params (string Key, string Value)[] parameters)
    {
        var pairs = new List<string>(parameters.Length);
        foreach (var (key, value) in parameters)
            pairs.Add($"{Uri.EscapeDataString(key)}={Uri.EscapeDataString(value)}");

        return string.Join("&", pairs);
    }
}