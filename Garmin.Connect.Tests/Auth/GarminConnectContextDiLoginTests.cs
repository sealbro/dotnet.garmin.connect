using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Garmin.Connect.Auth;
using Garmin.Connect.Auth.External;

namespace Garmin.Connect.Tests.Auth;

public class GarminConnectContextDiLoginTests
{
    private const string DiClientId = "GARMIN_CONNECT_MOBILE_ANDROID_DI_2025Q2";

    private sealed class StubTokenCache : ITokenCache
    {
        public OAuth2Token? OAuth2;
        public DiOAuthToken? Di;

        public Task<OAuth2Token> GetOAuth2Token(CancellationToken cancellationToken) => Task.FromResult(OAuth2!);

        public Task SetOAuth2Token(OAuth2Token token, CancellationToken cancellationToken)
        {
            OAuth2 = token;
            return Task.CompletedTask;
        }

        public Task<DiOAuthToken> GetDiToken(CancellationToken cancellationToken) => Task.FromResult(Di!);

        public Task SetDiToken(DiOAuthToken token, CancellationToken cancellationToken)
        {
            Di = token;
            return Task.CompletedTask;
        }
    }

    private sealed class StubMfaCode(string code) : IMfaCodeProvider
    {
        public int Calls;

        public Task<string> GetMfaCodeAsync()
        {
            Calls++;
            return Task.FromResult(code);
        }
    }

    /// <summary>Plays the mobile SSO, the DI token service and the API, and records what was asked.</summary>
    private sealed class FakeGarmin : HttpMessageHandler
    {
        public string LoginStatus = "SUCCESSFUL";
        public HttpStatusCode LoginHttpStatus = HttpStatusCode.OK;
        public HttpStatusCode RefreshStatus = HttpStatusCode.OK;
        public string ValidAccessToken = "";
        public int SignInPageCalls;
        public int LoginCalls;
        public int MfaCalls;
        public int ExchangeCalls;
        public int RefreshCalls;
        public int LegacyCalls;
        public readonly List<string> ApiAuthorizations = [];
        public string? LoginCookieHeader;
        public string? LastRefreshToken;
        private int _issued;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var url = request.RequestUri!.ToString();
            var body = request.Content is null ? "" : await request.Content.ReadAsStringAsync(cancellationToken);

            if (url.StartsWith("https://sso.garmin.com/mobile/sso/en_US/sign-in"))
            {
                SignInPageCalls++;
                var page = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("<html/>") };
                page.Headers.Add("Set-Cookie", "SESSION=abc; Path=/; HttpOnly");
                return page;
            }

            if (url.StartsWith("https://sso.garmin.com/mobile/api/login"))
            {
                LoginCalls++;
                LoginCookieHeader = request.Headers.TryGetValues("Cookie", out var cookies) ? cookies.Single() : null;
                if (LoginHttpStatus != HttpStatusCode.OK)
                    return new HttpResponseMessage(LoginHttpStatus) { Content = new StringContent("blocked") };

                return Json(LoginStatus == "MFA_REQUIRED"
                    ? "{\"responseStatus\":{\"type\":\"MFA_REQUIRED\"},\"customerMfaInfo\":{\"mfaLastMethodUsed\":\"email\"}}"
                    : $"{{\"responseStatus\":{{\"type\":\"{LoginStatus}\"}},\"serviceTicketId\":\"ST-1\"}}");
            }

            if (url.StartsWith("https://sso.garmin.com/mobile/api/mfa/verifyCode"))
            {
                MfaCalls++;
                return Json(body.Contains("\"mfaVerificationCode\":\"654321\"")
                    ? "{\"responseStatus\":{\"type\":\"SUCCESSFUL\"},\"serviceTicketId\":\"ST-2\"}"
                    : "{\"responseStatus\":{\"type\":\"INVALID_MFA_CODE\"}}");
            }

            if (url == "https://diauth.garmin.com/di-oauth2-service/oauth/token")
            {
                if (body.Contains("grant_type=refresh_token"))
                {
                    RefreshCalls++;
                    LastRefreshToken = body.Split('&').Single(p => p.StartsWith("refresh_token=")).Split('=')[1];
                    if (RefreshStatus != HttpStatusCode.OK)
                        return new HttpResponseMessage(RefreshStatus) { Content = new StringContent("{}") };
                }
                else
                {
                    ExchangeCalls++;
                }

                return Json(IssueToken());
            }

            if (url.StartsWith("https://connect.garmin.com/"))
            {
                var authorization = request.Headers.Authorization?.ToString() ?? "";
                ApiAuthorizations.Add(authorization);
                return authorization == $"Bearer {ValidAccessToken}"
                    ? Json("{}")
                    : new HttpResponseMessage(HttpStatusCode.Unauthorized) { Content = new StringContent("") };
            }

            LegacyCalls++;
            return new HttpResponseMessage(HttpStatusCode.InternalServerError) { Content = new StringContent("legacy") };
        }

        private string IssueToken()
        {
            _issued++;
            ValidAccessToken = Jwt(DiClientId, _issued);
            return $"{{\"access_token\":\"{ValidAccessToken}\",\"token_type\":\"Bearer\",\"refresh_token\":\"refresh-{_issued}\"," +
                   "\"expires_in\":107921,\"refresh_token_expires_in\":2591999,\"scope\":\"\",\"jti\":\"j\"}";
        }

        private static HttpResponseMessage Json(string json) =>
            new(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
    }

    private static string Jwt(string clientId, int serial)
    {
        static string Encode(string value) =>
            Convert.ToBase64String(Encoding.UTF8.GetBytes(value)).TrimEnd('=').Replace('+', '-').Replace('/', '_');

        return $"{Encode("{\"alg\":\"RS256\"}")}.{Encode($"{{\"client_id\":\"{clientId}\",\"n\":{serial}}}")}.sig";
    }

    private static GarminConnectContext CreateContext(FakeGarmin garmin, ITokenCache cache, IMfaCodeProvider? mfa = null)
    {
        var context = new GarminConnectContext(new HttpClient(garmin), new BasicAuthParameters("user", "pass"),
            mfa ?? new NotImplementedMfaCode(), cache);
        context.MobileAuthentication.CredentialsDelay = (TimeSpan.Zero, TimeSpan.Zero);
        return context;
    }

    private static DiOAuthToken ExpiredDiToken(string refreshToken = "saved-refresh") => new()
    {
        AccessToken = "expired-access",
        RefreshToken = refreshToken,
        ClientId = DiClientId,
        ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(-1),
        RefreshTokenExpiresAt = DateTimeOffset.UtcNow.AddDays(20)
    };

    [Test]
    public async Task MakeHttpGet_WithoutTokens_LogsInThroughMobileSsoAndSavesDiToken()
    {
        var garmin = new FakeGarmin();
        var cache = new StubTokenCache();
        var context = CreateContext(garmin, cache);

        using var response = await context.MakeHttpGet("/some/path");

        await Assert.That(garmin.SignInPageCalls).IsEqualTo(1);
        await Assert.That(garmin.LoginCookieHeader).IsEqualTo("SESSION=abc");
        await Assert.That(garmin.ExchangeCalls).IsEqualTo(1);
        await Assert.That(garmin.LegacyCalls).IsEqualTo(0);
        await Assert.That(cache.Di?.ClientId).IsEqualTo(DiClientId);
        await Assert.That(cache.Di?.RefreshToken).IsEqualTo("refresh-1");
        await Assert.That(garmin.ApiAuthorizations.Single()).IsEqualTo($"Bearer {cache.Di!.AccessToken}");
    }

    [Test]
    public async Task MakeHttpGet_WithExpiredDiToken_RefreshesWithoutLogin()
    {
        var garmin = new FakeGarmin();
        var cache = new StubTokenCache { Di = ExpiredDiToken() };
        var context = CreateContext(garmin, cache);

        using var response = await context.MakeHttpGet("/some/path");

        await Assert.That(garmin.RefreshCalls).IsEqualTo(1);
        await Assert.That(garmin.LastRefreshToken).IsEqualTo("saved-refresh");
        await Assert.That(garmin.LoginCalls).IsEqualTo(0);
        await Assert.That(cache.Di?.RefreshToken).IsEqualTo("refresh-1");
    }

    [Test]
    public async Task MakeHttpGet_WhenRefreshIsRejected_LogsInAgain()
    {
        var garmin = new FakeGarmin { RefreshStatus = HttpStatusCode.BadRequest };
        var cache = new StubTokenCache { Di = ExpiredDiToken() };
        var context = CreateContext(garmin, cache);

        using var response = await context.MakeHttpGet("/some/path");

        await Assert.That(garmin.RefreshCalls).IsEqualTo(1);
        await Assert.That(garmin.LoginCalls).IsEqualTo(1);
        await Assert.That(garmin.LegacyCalls).IsEqualTo(0);
    }

    [Test]
    public async Task MakeHttpGet_WhenApiRejectsDiToken_RefreshesAndRetries()
    {
        var garmin = new FakeGarmin();
        var cache = new StubTokenCache
        {
            Di = ExpiredDiToken() with { AccessToken = "revoked", ExpiresAt = DateTimeOffset.UtcNow.AddHours(10) }
        };
        var context = CreateContext(garmin, cache);

        using var response = await context.MakeHttpGet("/some/path");

        await Assert.That(garmin.ApiAuthorizations.Count).IsEqualTo(2);
        await Assert.That(garmin.ApiAuthorizations[0]).IsEqualTo("Bearer revoked");
        await Assert.That(garmin.RefreshCalls).IsEqualTo(1);
        await Assert.That(garmin.LoginCalls).IsEqualTo(0);
    }

    [Test]
    public async Task MakeHttpGet_WithValidLegacyOAuth2Token_KeepsUsingItWithoutLogin()
    {
        var garmin = new FakeGarmin { ValidAccessToken = "legacy-access" };
        var cache = new StubTokenCache { OAuth2 = new OAuth2Token { AccessToken = "legacy-access", ExpiresIn = 3600 } };
        var context = CreateContext(garmin, cache);

        using var response = await context.MakeHttpGet("/some/path");

        await Assert.That(garmin.LoginCalls).IsEqualTo(0);
        await Assert.That(garmin.ApiAuthorizations.Single()).IsEqualTo("Bearer legacy-access");
    }

    [Test]
    public async Task MakeHttpGet_WithWrongPassword_ThrowsWithoutTryingOAuth1Login()
    {
        var garmin = new FakeGarmin { LoginStatus = "INVALID_USERNAME_PASSWORD" };
        var context = CreateContext(garmin, new StubTokenCache());

        var exception = await Assert.That(async () => await context.MakeHttpGet("/some/path"))
            .Throws<GarminConnectAuthenticationException>();

        await Assert.That(exception!.Code).IsEqualTo(Code.InvalidCredentials);
        await Assert.That(garmin.LegacyCalls).IsEqualTo(0);
    }

    [Test]
    public async Task MakeHttpGet_WhenMobileLoginIsRateLimited_FallsBackToOAuth1Login()
    {
        var garmin = new FakeGarmin { LoginHttpStatus = HttpStatusCode.TooManyRequests };
        var context = CreateContext(garmin, new StubTokenCache());

        var exception = await Assert.That(async () => await context.MakeHttpGet("/some/path"))
            .Throws<GarminConnectAuthenticationException>();

        await Assert.That(exception!.Code).IsEqualTo(Code.LoginRateLimited);
        await Assert.That(garmin.LegacyCalls).IsGreaterThan(0);
    }

    [Test]
    public async Task MakeHttpGet_WhenMfaRequired_VerifiesCodeFromProvider()
    {
        var garmin = new FakeGarmin { LoginStatus = "MFA_REQUIRED" };
        var mfa = new StubMfaCode("654321");
        var cache = new StubTokenCache();
        var context = CreateContext(garmin, cache, mfa);

        using var response = await context.MakeHttpGet("/some/path");

        await Assert.That(mfa.Calls).IsEqualTo(1);
        await Assert.That(garmin.MfaCalls).IsEqualTo(1);
        await Assert.That(cache.Di).IsNotNull();
    }

    [Test]
    public async Task MakeHttpGet_WhenMfaCodeIsWrong_ThrowsInvalidMfaCode()
    {
        var garmin = new FakeGarmin { LoginStatus = "MFA_REQUIRED" };
        var context = CreateContext(garmin, new StubTokenCache(), new StubMfaCode("000000"));

        var exception = await Assert.That(async () => await context.MakeHttpGet("/some/path"))
            .Throws<GarminConnectAuthenticationException>();

        await Assert.That(exception!.Code).IsEqualTo(Code.MfaInvalidCode);
        await Assert.That(garmin.LegacyCalls).IsEqualTo(0);
    }
}