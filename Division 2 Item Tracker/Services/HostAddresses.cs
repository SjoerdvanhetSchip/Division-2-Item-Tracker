namespace Division_2_Item_Tracker.Services;

/// <summary>Reads the configured listening addresses (the <c>Urls</c> setting).</summary>
public static class HostAddresses
{
    /// <summary>Splits a semicolon-separated address list, dropping blanks.</summary>
    public static IReadOnlyList<string> Split(string? urls) =>
        string.IsNullOrWhiteSpace(urls)
            ? []
            : urls.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    /// <summary>Whether any configured address uses HTTPS.</summary>
    public static bool UsesHttps(string? urls) =>
        Split(urls).Any(url => url.StartsWith("https://", StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// The address to open in a browser: the first HTTP address, or the first address when only
    /// HTTPS is configured. Null when no address can be read.
    /// </summary>
    public static Uri? BrowserUrl(string? urls)
    {
        IReadOnlyList<string> addresses = Split(urls);
        string? address = addresses.FirstOrDefault(url => url.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
                          ?? addresses.FirstOrDefault();

        return address is not null && Uri.TryCreate(address, UriKind.Absolute, out Uri? uri)
            ? uri
            : null;
    }
}
