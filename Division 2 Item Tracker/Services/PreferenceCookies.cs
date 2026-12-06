using Microsoft.AspNetCore.Http;

namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Reads and builds the small per-browser preference cookies. Every preference cookie shares
/// <see cref="Prefix"/>, so unrelated cookies never enter the preference store.
/// </summary>
public static class PreferenceCookies
{
    /// <summary>The name prefix that marks a cookie as an application preference.</summary>
    public const string Prefix = "d2it.";

    private const int MaxAgeSeconds = 60 * 60 * 24 * 365;

    /// <summary>Returns the decoded preference value, or <see langword="null"/> when it is absent or unreadable.</summary>
    public static string? Read(IRequestCookieCollection cookies, string name) =>
        cookies.TryGetValue(name, out string? raw) ? Decode(raw) : null;

    /// <summary>Returns every readable preference cookie on the request, keyed by cookie name.</summary>
    public static IReadOnlyDictionary<string, string> ReadAll(IRequestCookieCollection cookies)
    {
        Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (string name in cookies.Keys)
        {
            if (!name.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (Read(cookies, name) is { } value)
            {
                values[name] = value;
            }
        }

        return values;
    }

    /// <summary>Builds the cookie text for a preference, with the value URL-encoded.</summary>
    public static string BuildCookie(string name, string value)
    {
        if (!name.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"Preference cookie names must start with '{Prefix}'.", nameof(name));
        }

        return $"{name}={Uri.EscapeDataString(value)}; path=/; max-age={MaxAgeSeconds}; samesite=lax";
    }

    // A malformed escape is not a preference the app can use, so it counts as absent rather than
    // being passed on to a parser.
    private static string? Decode(string? raw)
    {
        if (string.IsNullOrEmpty(raw))
        {
            return null;
        }

        for (int index = 0; index < raw.Length; index++)
        {
            if (raw[index] != '%')
            {
                continue;
            }

            if (index + 2 >= raw.Length || !Uri.IsHexDigit(raw[index + 1]) || !Uri.IsHexDigit(raw[index + 2]))
            {
                return null;
            }
        }

        return Uri.UnescapeDataString(raw);
    }
}
