# How authentication works

The client logs in the way the Garmin Connect mobile app does. It sends your email and
password to Garmin's mobile login, exchanges the login ticket for a DI OAuth2 token pair, and
from then on renews that pair with its refresh token. A new login, and with it an MFA code, is
only needed when the refresh token stops working.

The older OAuth1 login is kept as a fallback, for when Garmin blocks the mobile login.

## Which token a request uses

Every API request asks the context for an access token. The context goes down this list and
stops at the first step that gives one:

```mermaid
flowchart TD
    A[API request] --> B{DI token valid?}
    B -- yes --> Z[Call the API]
    B -- expired --> C[Refresh with the refresh token]
    C -- ok --> Z
    C -- rejected --> F
    B -- none saved --> D{OAuth1 tokens saved<br/>by an older version?}
    D -- yes --> E[Use them, or exchange<br/>OAuth1 for a new OAuth2]
    E --> Z
    D -- no --> F[Mobile login]
    F -- ok --> Z
    F -- blocked or rate limited --> G[OAuth1 login fallback]
    F -- wrong password or MFA code --> X[GarminConnectAuthenticationException]
    G -- ok --> Z
    G -- fails --> X
```

- A DI token counts as valid until 15 minutes before its access token expires, so a
  request never goes out with a token about to die.
- If the API answers 401 or 403, the context treats that access token as rejected and goes
  down the list again: a DI token is refreshed, and only a rejected refresh leads to a new login.
- Only one request at a time can refresh or log in. The others wait and then use the new token.

## The mobile login

```mermaid
sequenceDiagram
    participant C as Client
    participant S as sso.garmin.com
    participant D as diauth.garmin.com
    participant A as connect.garmin.com

    C->>S: GET /mobile/sso/en_US/sign-in
    S-->>C: sign-in page and session cookies
    Note over C: waits 2 to 5 seconds
    C->>S: POST /mobile/api/login (email, password, cookies)
    alt MFA required
        S-->>C: MFA_REQUIRED
        Note over C: asks IMfaCodeProvider for the code
        C->>S: POST /mobile/api/mfa/verifyCode
    end
    S-->>C: SUCCESSFUL and a service ticket
    C->>D: POST /oauth/token (service ticket)
    D-->>C: access token and refresh token
    C->>A: API request with Bearer access token
```

- The sign-in page has to be loaded first. Without its cookies and Referer, Garmin answers the
  credentials with 429.
- The pause before posting the credentials is there because Cloudflare treats an immediate
  page load then post as a bot. It makes a full login take about 5 seconds.
- The ticket is exchanged with the newest DI client id Garmin still accepts. The client id the
  token was issued to is read from the token and used for later refreshes.

## Token lifetimes

| Token | Lasts | Renewed by |
|---|---|---|
| DI access token | about 1 day | the DI refresh token |
| DI refresh token | about 30 days | every refresh issues a new one |
| OAuth2 token from the OAuth1 login | about 1 day | exchanging the OAuth1 token |
| OAuth1 token | about 1 year | a new login |

Garmin issues a new refresh token on every refresh, and the old one stops working. A token
cache has to save the new token each time, or the next refresh after a restart fails and the
client logs in again.

## Caching tokens

`ITokenCache` stores the tokens between runs. `FileTokenCache` writes them to one JSON file, and
`InMemoryTokenCache`, the default, keeps them only for the life of the process.

For a custom cache, implement `GetDiToken` and `SetDiToken`. Return the saved DI token even
when its access token has expired, because its refresh token renews it. A cache without these
two methods still works, but the client logs in again after every restart.

The token file gives access to the Garmin account, so keep it as private as a password.

## Upgrading from the OAuth1 login

Tokens saved by earlier versions keep being used, so upgrading forces no new login. When they
stop working, the next login is a mobile login and the client moves to DI tokens from there.
This matters most for accounts with MFA that run unattended, where an unexpected login would
wait for a code.

## When the login fails

Failures throw `GarminConnectAuthenticationException`. Its `Code` says why:

| Code | Meaning | What happens |
|---|---|---|
| `InvalidCredentials` | Garmin rejected the email or password | fails right away |
| `MfaInvalidCode` | the MFA code was empty or wrong | fails right away |
| `LoginRateLimited` | Garmin answered 429 or 427 | tries the OAuth1 login |
| `LoginBlocked` | Cloudflare, a captcha, or no answer | tries the OAuth1 login |
| `DiTokenNotFound` | login worked but no DI token was issued | tries the OAuth1 login |
| `DiRefreshTokenRejected` | the saved refresh token is dead | logs in again |

When the OAuth1 fallback also fails, the exception carries the mobile login's code, and both
reasons are in its message. The OAuth1 error is its inner exception.
