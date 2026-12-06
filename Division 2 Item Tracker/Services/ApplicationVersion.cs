namespace Division_2_Item_Tracker.Services;

/// <summary>
/// The one running application version. The csproj declares it, the settings page shows it, and a
/// GitHub release tag is <c>v</c> plus this value.
/// </summary>
public static class ApplicationVersion
{
    /// <summary>The running version, from the web assembly.</summary>
    public static Version Current { get; } = typeof(ApplicationVersion).Assembly.GetName().Version ?? new Version(1, 0, 0);

    /// <summary>The version as major.minor.patch, the form shown to the user and used in release tags.</summary>
    public static string Display => Current.ToString(3);
}
