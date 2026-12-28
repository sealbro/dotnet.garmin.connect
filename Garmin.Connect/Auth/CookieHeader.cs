using System;
using System.Collections.Generic;
using System.Net.Http;

namespace Garmin.Connect.Auth;

/// <summary>
/// Carries SSO cookies by hand: the injected <see cref="HttpClient"/> may not keep a cookie container.
/// </summary>
internal sealed class CookieHeader
{
    private readonly Dictionary<string, string> _pairs = new(StringComparer.Ordinal);

    public bool IsEmpty => _pairs.Count == 0;

    public static string Build(IEnumerable<string> setCookieValues)
    {
        var header = new CookieHeader();
        header.Add(setCookieValues);
        return header.ToString();
    }

    public void AddFrom(HttpResponseMessage response)
    {
        // TryGetValues is case-insensitive: HTTP/2 lower-cases header names.
        if (response.Headers.TryGetValues("Set-Cookie", out var values))
            Add(values);
    }

    /// <summary>
    /// Only the leading name=value pair of each Set-Cookie belongs in a Cookie header, not its
    /// attributes (Path, Expires, HttpOnly, ...). A later value for the same name wins.
    /// </summary>
    public void Add(IEnumerable<string> setCookieValues)
    {
        foreach (var setCookie in setCookieValues)
        {
            if (string.IsNullOrWhiteSpace(setCookie))
                continue;

            var separatorIndex = setCookie.IndexOf(';');
            var pair = (separatorIndex < 0 ? setCookie : setCookie.Substring(0, separatorIndex)).Trim();

            var equalsIndex = pair.IndexOf('=');
            if (equalsIndex <= 0)
                continue;

            _pairs[pair.Substring(0, equalsIndex)] = pair;
        }
    }

    public override string ToString() => string.Join("; ", _pairs.Values);
}