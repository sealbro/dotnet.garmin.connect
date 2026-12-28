# Garmin.Connect

Unofficial dotnet garmin connect client

[![Build](https://github.com/pachman/dotnet.garmin.connect/actions/workflows/build.yml/badge.svg)](https://github.com/pachman/dotnet.garmin.connect/actions/workflows/build.yml)
[![NuGet Version](http://img.shields.io/nuget/v/Unofficial.Garmin.Connect.svg)](https://www.nuget.org/packages/Unofficial.Garmin.Connect/)
[![NuGet Downloads](http://img.shields.io/nuget/dt/Unofficial.Garmin.Connect.svg)](https://www.nuget.org/packages/Unofficial.Garmin.Connect/)

## About

This package allows you to request your device, activity and health data from your Garmin Connect account.

**WARNING!** Use the library only for personal automation without too many accounts. For other needs [request access](https://developer.garmin.com/gc-developer-program/overview/) to the developer program.

## Installation

```bash
dotnet add package Unofficial.Garmin.Connect
```

## Using

### Default authentication

```csharp
var authParameters = new BasicAuthParameters("<garmin login>", "<garmin password>");
var client = new GarminConnectClient(new GarminConnectContext(new HttpClient(), authParameters));
```

### Accounts registered in China

Garmin keeps these accounts on `garmin.cn`:

```csharp
var authParameters = new BasicAuthParameters("<garmin login>", "<garmin password>")
{
    Domain = BasicAuthParameters.ChinaDomain
};
```

### Authentication with MFA (multi-factor auth)

```csharp
var authParameters = new BasicAuthParameters("<garmin login>", "<garmin password>");
var mfaCode = new StaticMfaCode();

var client = new GarminConnectClient(new GarminConnectContext(new HttpClient(), authParameters, mfaCode));
```

Example `IMfaCodeProvider` implementation:

```csharp
public class StaticMfaCode : IMfaCodeProvider
{
    public Task<string> GetMfaCodeAsync()
    {
        // 1. static code
        var code = "123456";

        // 2. wait for input from console
        // var code = Console.ReadLine().Trim();

        // 3. any other approach: read from file, env var, form input, etc.

        return Task.FromResult(code);
    }
}
```

### How login works

The client logs in the way the Garmin Connect mobile app does and receives a DI OAuth2 token
pair. The access token lasts about a day, and the refresh token renews it for about 30 days
without another login or MFA code.

If Garmin blocks or rate limits that login, the client falls back to the older OAuth1 login.
A wrong password or MFA code fails right away, with `Code.InvalidCredentials` or
`Code.MfaInvalidCode` on the `GarminConnectAuthenticationException`.

Tokens saved by earlier versions keep working after an upgrade, so there is no forced login.
That matters for MFA accounts that run unattended.

The full flow, with diagrams, is in [docs/AUTH.md](docs/AUTH.md).

### Token caching

To avoid re-authenticating on every startup, pass an `ITokenCache` implementation.

**In-memory cache** (default, cleared on restart):

```csharp
// InMemoryTokenCache is used automatically when no cache is specified
var client = new GarminConnectClient(new GarminConnectContext(new HttpClient(), authParameters, mfaCode));
```

**File cache** (persists across restarts):

```csharp
var tokenCache = new FileTokenCache("/path/to/token.json");
var client = new GarminConnectClient(
    new GarminConnectContext(new HttpClient(), authParameters, mfaCode, tokenCache));
```

The file holds tokens that give access to the account, so keep it as private as a password.

**Custom cache** (Redis, database, etc.):

Implement `ITokenCache` to plug in any storage backend:

```csharp
public class RedisTokenCache : ITokenCache
{
    public async Task<DiOAuthToken> GetDiToken(CancellationToken cancellationToken)
    {
        // read and return the token from Redis, or null if missing.
        // Return it even when the access token has expired: its refresh token renews it.
    }

    public async Task SetDiToken(DiOAuthToken token, CancellationToken cancellationToken)
    {
        // overwrite the stored token. Garmin issues a new refresh token on every refresh
        // and the old one stops working, so never keep an older value.
        // Keep it until token.RefreshTokenExpiresAt.
    }

    // Used by the OAuth1 login fallback and by tokens saved before the mobile login.
    public async Task<OAuth2Token> GetOAuth2Token(CancellationToken cancellationToken)
    {
        // read and return token from Redis, or null if missing/expired
    }

    public async Task SetOAuth2Token(OAuth2Token token, CancellationToken cancellationToken)
    {
        // write token to Redis with TTL of token.ExpiresIn seconds
    }

    public async Task<OAuth1Token> GetOAuth1Token(CancellationToken cancellationToken)
    {
        // read and return the long-lived OAuth1 token from Redis, or null if missing
    }

    public async Task SetOAuth1Token(OAuth1Token token, CancellationToken cancellationToken)
    {
        // write the OAuth1 token to Redis (no TTL, it outlives the OAuth2 token)
    }
}
```

A cache that does not implement `GetDiToken` and `SetDiToken` still works, but the client then
logs in again after every restart.

## Build and publish

- build `./pack.sh`
- pack `./publish.sh`

## Tests

Tests are [TUnit](https://tunit.dev) integration tests running on Microsoft.Testing.Platform,
and they require real Garmin credentials.

### Credentials

Credentials are read from the `GARMIN_LOGIN` / `GARMIN_PASSWORD` environment variables, and
fall back to [.NET user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets)
when those are not set.

Because IDE test runners start the test host without your shell environment, user secrets are
the recommended way to run tests locally — they are stored in your home directory
(`~/.microsoft/usersecrets/<UserSecretsId>/secrets.json`), never inside the repository:

```bash
dotnet user-secrets set GARMIN_LOGIN your_login --project Garmin.Connect.Tests
dotnet user-secrets set GARMIN_PASSWORD your_password --project Garmin.Connect.Tests
```

In JetBrains Rider you can also manage them via right-click on `Garmin.Connect.Tests` →
`Tools | .NET User Secrets`.

Note that user secrets are stored in plain text — they are kept out of source control, but
they are not encrypted. Use environment variables in CI.

### Running

`global.json` opts `dotnet test` into the Microsoft.Testing.Platform runner, so the project is
passed with `--project` and tests are filtered with `--treenode-filter`:

```bash
# All tests, credentials from the shell
GARMIN_LOGIN=your_login GARMIN_PASSWORD=your_password ./test.sh

# All tests, credentials from user secrets
dotnet test --project Garmin.Connect.Tests/Garmin.Connect.Tests.csproj

# Single test class
dotnet test --project Garmin.Connect.Tests/Garmin.Connect.Tests.csproj \
  --treenode-filter "/*/*/OwnerTests/*"

# Single test method
dotnet test --project Garmin.Connect.Tests/Garmin.Connect.Tests.csproj \
  --treenode-filter "/*/*/OwnerTests/GetSocialProfile_NotNull"
```

## Thanks

- The first vision from [cyberjunky/python-garminconnect](https://github.com/cyberjunky/python-garminconnect)
- Icons made by [Freepik](https://www.freepik.com) from [www.flaticon.com](https://www.flaticon.com/)
- Converter JSON to C# [app.quicktype.io](https://app.quicktype.io/)
- and [Garmin](https://connect.garmin.com) for the best devices
