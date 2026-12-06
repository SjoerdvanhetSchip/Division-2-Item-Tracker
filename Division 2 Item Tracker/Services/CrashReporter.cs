using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Turns an unhandled failure into a readable report, writes it beside the user's data (or in the
/// temporary folder when that fails), and builds a pre-filled GitHub issue link. It never sends
/// anything and holds no token.
/// </summary>
public static class CrashReporter
{
    /// <summary>Formats, writes, and links one failure. Writing never throws.</summary>
    public static CrashReport Capture(
        Exception exception, string context, string? dataDirectory, string repository)
    {
        ArgumentNullException.ThrowIfNull(exception);

        string text = Format(exception, context);
        string? path = Write(text, dataDirectory);
        Uri issueUrl = GitHubIssueLink.Build(
            repository,
            $"Crash ({context}): {exception.GetType().Name}",
            text,
            path is null ? null : $"Report file: {path}");

        return new CrashReport(text, path, issueUrl);
    }

    /// <summary>The report text: what was running, on what, and the full exception.</summary>
    public static string Format(Exception exception, string context)
    {
        ArgumentNullException.ThrowIfNull(exception);

        StringBuilder builder = new();
        builder.AppendLine("Division 2 Item Tracker crash report");
        builder.AppendLine($"Version: {ApplicationVersion.Display}");
        builder.AppendLine($"OS: {RuntimeInformation.OSDescription}");
        builder.AppendLine($"Time (UTC): {DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}");
        builder.AppendLine($"Context: {context}");
        builder.AppendLine();
        builder.AppendLine(exception.ToString());

        return builder.ToString();
    }

    private static string? Write(string text, string? dataDirectory)
    {
        foreach (string? directory in new[] { dataDirectory, Path.GetTempPath() })
        {
            if (string.IsNullOrEmpty(directory))
            {
                continue;
            }

            try
            {
                Directory.CreateDirectory(directory);
                string path = Path.Combine(
                    directory,
                    $"crash-{DateTime.UtcNow.ToString("yyyyMMddTHHmmssZ", CultureInfo.InvariantCulture)}-{Guid.NewGuid().ToString("N")[..8]}.log");
                File.WriteAllText(path, text);
                return path;
            }
            catch (Exception exception)
                when (exception is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException)
            {
                // Try the next location; reporting must never mask the original failure.
            }
        }

        return null;
    }
}
