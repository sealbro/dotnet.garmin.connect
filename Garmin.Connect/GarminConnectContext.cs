using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Garmin.Connect.Auth;
using Garmin.Connect.Auth.External;
using Garmin.Connect.Converters;
using Garmin.Connect.Exceptions;
using Garmin.Connect.Models;

namespace Garmin.Connect;

public class GarminConnectContext
{
    private readonly HttpClient _httpClient;
    private readonly IAuthParameters _authParameters;
    private readonly ITokenCache _tokenCache;
    private readonly SemaphoreSlim _authLock = new(1, 1);

    private const int Attempts = 3;
    private const int DelayAfterFailAuth = 300;
    private const string DiBackend = "connectapi.garmin.com";
    private static readonly TimeSpan RefreshBeforeExpiry = TimeSpan.FromMinutes(15);
    private readonly GarminAuthenticationService _garminAuthenticationService;

    // Read on every request, so it lives here and the cache is only read once per instance.
    private DiOAuthToken _diToken;
    private bool _diTokenLoaded;

    internal GarminMobileAuthenticationService MobileAuthentication { get; }

    public GarminConnectContext(HttpClient httpClient, IAuthParameters authParameters)
        : this(httpClient, authParameters, new NotImplementedMfaCode())
    {
    }

    public GarminConnectContext(HttpClient httpClient, IAuthParameters authParameters, IMfaCodeProvider userMfaService)
        : this(httpClient, authParameters, userMfaService, new InMemoryTokenCache())
    {
    }

    public GarminConnectContext(HttpClient httpClient, IAuthParameters authParameters, IMfaCodeProvider userMfaService, ITokenCache tokenCache)
    {
        _httpClient = httpClient;
        _authParameters = authParameters;
        _tokenCache = tokenCache;
        _garminAuthenticationService = new GarminAuthenticationService(_httpClient, authParameters, userMfaService);
        MobileAuthentication = new GarminMobileAuthenticationService(_httpClient, authParameters, userMfaService);
    }

    /// <param name="rejectedAccessToken">
    /// The access token the API just refused, or null. Compared by value, so a request that failed
    /// with a token another thread has already replaced just retries with the new one.
    /// </param>
    private async Task<string> GetAccessTokenAsync(string rejectedAccessToken, CancellationToken cancellationToken)
    {
        if (_diTokenLoaded)
        {
            if (IsUsable(_diToken, rejectedAccessToken))
                return _diToken.AccessToken;

            if (_diToken is null && rejectedAccessToken is null)
            {
                var legacy = await _tokenCache.GetOAuth2Token(cancellationToken);
                if (!string.IsNullOrWhiteSpace(legacy?.AccessToken))
                    return legacy.AccessToken;
            }
        }

        await _authLock.WaitAsync(cancellationToken);
        try
        {
            if (!_diTokenLoaded)
            {
                _diToken = await _tokenCache.GetDiToken(cancellationToken);
                _diTokenLoaded = true;
            }

            if (IsUsable(_diToken, rejectedAccessToken))
                return _diToken.AccessToken;

            if (CanRefresh(_diToken))
            {
                try
                {
                    return await SaveDiToken(await MobileAuthentication.RefreshAsync(_diToken, cancellationToken), cancellationToken);
                }
                catch (GarminConnectAuthenticationException ex) when (ex.Code == Code.DiRefreshTokenRejected)
                {
                    // the refresh token is dead, only a new login helps
                }
            }

            if (_diToken is null)
            {
                var legacyAccessToken = await GetLegacyAccessTokenAsync(rejectedAccessToken, cancellationToken);
                if (legacyAccessToken is not null)
                    return legacyAccessToken;
            }

            return await LoginAsync(cancellationToken);
        }
        finally
        {
            _authLock.Release();
        }
    }

    private static bool IsUsable(DiOAuthToken token, string rejectedAccessToken) =>
        !string.IsNullOrWhiteSpace(token?.AccessToken)
        && token.AccessToken != rejectedAccessToken
        && DateTimeOffset.UtcNow < token.ExpiresAt - RefreshBeforeExpiry;

    private static bool CanRefresh(DiOAuthToken token) =>
        !string.IsNullOrWhiteSpace(token?.RefreshToken)
        && !string.IsNullOrWhiteSpace(token.ClientId)
        && DateTimeOffset.UtcNow < token.RefreshTokenExpiresAt;

    private async Task<string> SaveDiToken(DiOAuthToken token, CancellationToken cancellationToken)
    {
        _diToken = token;
        await _tokenCache.SetDiToken(token, cancellationToken);
        return token.AccessToken;
    }

    /// <summary>
    /// Keeps tokens from the OAuth1 login working, so upgrading needs no new login. That matters
    /// most for MFA accounts running unattended, where a new login would wait for a code.
    /// </summary>
    private async Task<string> GetLegacyAccessTokenAsync(string rejectedAccessToken, CancellationToken cancellationToken)
    {
        var cachedOAuth2Token = await _tokenCache.GetOAuth2Token(cancellationToken);
        if (!string.IsNullOrWhiteSpace(cachedOAuth2Token?.AccessToken) && cachedOAuth2Token.AccessToken != rejectedAccessToken)
            return cachedOAuth2Token.AccessToken;

        var cachedOAuth1Token = await _tokenCache.GetOAuth1Token(cancellationToken);
        if (cachedOAuth1Token is null
            || string.IsNullOrWhiteSpace(cachedOAuth1Token.Token)
            || string.IsNullOrWhiteSpace(cachedOAuth1Token.TokenSecret))
            return null;

        try
        {
            var renewed = await _garminAuthenticationService.ExchangeOAuth1TokenAsync(cachedOAuth1Token, cancellationToken);
            await _tokenCache.SetOAuth2Token(renewed, cancellationToken);
            return renewed.AccessToken;
        }
        catch (GarminConnectAuthenticationException ex) when (ex.Code == Code.OAuth1TokenRejected)
        {
            // Rejected outright (401/403), so log in again. Any other failure (429, 5xx) is
            // transient and propagates, so a rate-limited exchange does not compound into a login.
            return null;
        }
    }

    private async Task<string> LoginAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await SaveDiToken(await MobileAuthentication.LoginAsync(cancellationToken), cancellationToken);
        }
        catch (Exception ex) when (ShouldFallBackToOAuth1Login(ex))
        {
            try
            {
                var (oAuth1Token, oAuth2Token) = await _garminAuthenticationService.RefreshGarminAuthenticationAsync(cancellationToken);
                await _tokenCache.SetOAuth1Token(oAuth1Token, cancellationToken);
                await _tokenCache.SetOAuth2Token(oAuth2Token, cancellationToken);
                return oAuth2Token.AccessToken;
            }
            catch (Exception fallbackException) when (fallbackException is not OperationCanceledException)
            {
                var mobileCode = (ex as GarminConnectAuthenticationException)?.Code ?? Code.LoginBlocked;
                throw new GarminConnectAuthenticationException(
                    $"Mobile login failed ({ex.Message}) and the OAuth1 login fallback failed too ({fallbackException.Message}).",
                    fallbackException)
                { Code = mobileCode };
            }
        }
    }

    /// <summary>
    /// The older OAuth1 login is only worth trying when the mobile login was blocked or Garmin was
    /// unreachable. A wrong password or MFA code would fail there too.
    /// </summary>
    private static bool ShouldFallBackToOAuth1Login(Exception exception) => exception switch
    {
        GarminConnectAuthenticationException auth => auth.Code is Code.LoginRateLimited or Code.LoginBlocked or Code.DiTokenNotFound,
        HttpRequestException => true,
        _ => false
    };

    internal GarminSocialProfile Profile { get; set; }

    public async Task<T> GetAndDeserialize<T>(string url, CancellationToken cancellationToken = default)
    {
        using var response = await MakeHttpGet(url, cancellationToken: cancellationToken);

        return await Deserialize<T>(url, response, cancellationToken);
    }

    public async Task<T> Deserialize<T>(string url, HttpResponseMessage response, CancellationToken cancellationToken = default)
    {
        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            return default;
        }

        var json = await response.Content.ReadAsByteArrayAsync(cancellationToken);
#if DEBUG
        try
        {
            return GarminSerializer.To<T>(json);
        }
        catch (FormatException ex)
        {
            throw new FormatException($"Error deserializing JSON for {url}:\n{System.Text.Encoding.UTF8.GetString(json)}", ex);
        }
#else
        return GarminSerializer.To<T>(json);
#endif
    }

    public Task<HttpResponseMessage> MakeHttpGet(string url,
        IReadOnlyDictionary<string, string> headers = null, CancellationToken cancellationToken = default) =>
        MakeHttpRequest(url, HttpMethod.Get, headers, null, cancellationToken);

    public Task<HttpResponseMessage> MakeHttpPut<TBody>(string url, TBody body,
        IReadOnlyDictionary<string, string> headers = null, CancellationToken cancellationToken = default) =>
        MakeHttpRequest(url, HttpMethod.Put, headers, () => JsonContent.Create(body), cancellationToken);

    public Task<HttpResponseMessage> MakeHttpPost<TBody>(string url, TBody body,
        IReadOnlyDictionary<string, string> headers = null, CancellationToken cancellationToken = default) =>
        MakeHttpRequest(url, HttpMethod.Post, headers, () => JsonContent.Create(body), cancellationToken);

    public Task<HttpResponseMessage> MakeHttpDelete(string url,
        IReadOnlyDictionary<string, string> headers = null, CancellationToken cancellationToken = default) =>
        MakeHttpRequest(url, HttpMethod.Delete, headers, null, cancellationToken);

    /// <param name="contentFactory">
    /// Builds the request body. A retried attempt needs a fresh <see cref="HttpContent"/>: the
    /// previous attempt's request message — and with it its content — is already disposed.
    /// </param>
    internal async Task<HttpResponseMessage> MakeHttpRequest(string url, HttpMethod method,
        IReadOnlyDictionary<string, string> headers, Func<HttpContent> contentFactory,
        CancellationToken cancellationToken)
    {
        string rejectedAccessToken = null;
        Exception exception = null;

        for (var i = 0; i < Attempts; i++)
        {
            HttpResponseMessage response = null;
            string accessToken = null;
            try
            {
                accessToken = await GetAccessTokenAsync(rejectedAccessToken, cancellationToken);
                var requestUri = new Uri($"{_authParameters.BaseUrl}{url}");
                using var httpRequestMessage = new HttpRequestMessage(method, requestUri);

                if (headers != null)
                {
                    foreach (var (key, value) in headers)
                    {
                        httpRequestMessage.Headers.Add(key, value);
                    }
                }

                if (!string.IsNullOrEmpty(_authParameters.Cookies))
                    httpRequestMessage.Headers.Add("cookie", _authParameters.Cookies);
                httpRequestMessage.Headers.Add("authorization", $"Bearer {accessToken}");
                httpRequestMessage.Headers.Add("di-backend", DiBackend);
                httpRequestMessage.Content = contentFactory?.Invoke();

                response = await _httpClient.SendAsync(httpRequestMessage, cancellationToken);

                await RaiseForStatus(response, cancellationToken);

                return response;
            }
            catch (GarminConnectRequestException ex)
            {
                response?.Dispose();
                exception = ex;
                if (ex.Status is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                {
                    await Task.Delay(DelayAfterFailAuth, cancellationToken);
                    rejectedAccessToken = accessToken;
                    continue;
                }

                Debug.WriteLine(ex.Message);
                throw;
            }
            catch
            {
                response?.Dispose();
                throw;
            }
        }

        throw new GarminConnectAuthenticationException($"Authentication fail after {Attempts} attempts", exception);
    }

    private static async Task RaiseForStatus(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        switch (response.StatusCode)
        {
            case HttpStatusCode.TooManyRequests:
                throw new GarminConnectTooManyRequestsException();
            case HttpStatusCode.NoContent:
            case HttpStatusCode.OK:
                return;
            default:
                {
                    var requestUrl = response.RequestMessage?.RequestUri?.ToString() ?? string.Empty;
#if DEBUG
                    var debugContent = await response.Content.ReadAsStringAsync(cancellationToken);
                    throw new GarminConnectRequestException(requestUrl, response.StatusCode,
                        $"{response.RequestMessage?.Method.Method}: {requestUrl}\n{debugContent}");
#else
                    throw new GarminConnectRequestException(requestUrl, response.StatusCode);
#endif
                }
        }
    }
}