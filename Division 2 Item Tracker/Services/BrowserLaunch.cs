namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Decides whether the packaged application opens the browser itself. Development leaves that to
/// the launch profile, and a service or CI run has no interactive session.
/// </summary>
public static class BrowserLaunch
{
    public static Uri? Decide(string? urls, bool isDevelopment, bool enabled, bool interactive)
    {
        if (isDevelopment || !enabled || !interactive)
        {
            return null;
        }

        return HostAddresses.BrowserUrl(urls);
    }
}
