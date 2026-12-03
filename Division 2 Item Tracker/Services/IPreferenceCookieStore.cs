namespace Division_2_Item_Tracker.Services;

/// <summary>Reads and writes the per-browser preference cookies.</summary>
public interface IPreferenceCookieStore
{
    /// <summary>
    /// Returns the readable preference cookies on the current request. Empty once the interactive
    /// circuit has started, because the request is no longer available.
    /// </summary>
    IReadOnlyDictionary<string, string> ReadAll();

    /// <summary>Writes one preference cookie through the browser.</summary>
    Task WriteAsync(string name, string value, CancellationToken cancellationToken);
}
