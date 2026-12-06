namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Chooses the content root. A published app has its static assets beside the executable, so it uses
/// that folder; a development build keeps the default working directory, where the project's
/// <c>wwwroot</c> lives.
/// </summary>
public static class ContentRootLocator
{
    public static string Resolve(string executableDirectory, string workingDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(executableDirectory);
        ArgumentException.ThrowIfNullOrWhiteSpace(workingDirectory);

        return Directory.Exists(Path.Combine(executableDirectory, "wwwroot"))
            ? executableDirectory
            : workingDirectory;
    }
}
