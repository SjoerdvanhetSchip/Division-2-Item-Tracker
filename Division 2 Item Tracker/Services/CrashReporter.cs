using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Turns an unhandled failure into a readable report, writes it beside the user's data (or in the
/// temporary folder when that fails), and builds a pre-filled GitHub issue link. It never sends
/// anything, holds no token, and never throws while reporting.
/// </summary>
public static class CrashReporter
{
    /// <summary>Formats, writes, and links one failure. Reporting never throws.</summary>
    public static CrashReport Capture(
        Exception exception,
        string context,
        string? dataDirectory,
        string repository,
        TimeProvider? timeProvider = null,
        string? tempDirectory = null)
    {
        ArgumentNullException.ThrowIfNull(exception);

        TimeProvider clock = timeProvider ?? TimeProvider.System;
        string text = Format(exception, context, clock);
        string? path = null;

        try
        {
            path = Write(text, dataDirectory, clock, tempDirectory);
            Uri issueUrl = BuildIssueLink(exception, context, text, path, repository);

            return new CrashReport(text, path, issueUrl);
        }
        catch (Exception)
        {
            // Reporting must never mask the original failure or break the error page.
            Uri issueUrl = BuildIssueLink(
                exception, context, text, path, new UpdateOptions().Repository);

            return new CrashReport(text, path, issueUrl);
        }
    }

    /// <summary>The report text: what was running, on what, and the full exception.</summary>
    public static string Format(Exception exception, string context, TimeProvider? timeProvider = null)
    {
        ArgumentNullException.ThrowIfNull(exception);

        TimeProvider clock = timeProvider ?? TimeProvider.System;
        try
        {
            string utc = clock.GetUtcNow().UtcDateTime
                .ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

            StringBuilder builder = new();
            builder.AppendLine("Division 2 Item Tracker crash report");
            builder.AppendLine($"Version: {ApplicationVersion.Display}");
            builder.AppendLine($"OS: {RuntimeInformation.OSDescription}");
            builder.AppendLine($"Time (UTC): {utc}");
            builder.AppendLine($"Context: {context}");
            builder.AppendLine();
            try
            {
                builder.AppendLine(exception.ToString());
            }
            catch (Exception failure)
            {
                builder.AppendLine($"{exception.GetType().FullName}: {SafeMessage(exception)}");
                builder.AppendLine($"Could not format the stack trace: {failure.GetType().Name}: {SafeMessage(failure)}");
            }

            return builder.ToString();
        }
        catch (Exception failure)
        {
            // A broken clock or platform description must not lose the exception details.
            return "Division 2 Item Tracker crash report\n" +
                $"Context: {context}\n\n" +
                $"{exception.GetType().FullName}: {SafeMessage(exception)}\n" +
                $"Could not format the stack trace: {failure.GetType().Name}: {SafeMessage(failure)}\n";
        }
    }

    private static Uri BuildIssueLink(
        Exception exception, string context, string text, string? path, string repository)
    {
        try
        {
            foreach (string candidate in new[] { repository, new UpdateOptions().Repository })
            {
                if (string.IsNullOrWhiteSpace(candidate))
                {
                    continue;
                }

                try
                {
                    return GitHubIssueLink.Build(
                        candidate,
                        $"Crash ({context}): {exception.GetType().Name}",
                        text,
                        path is null ? null : $"Report file: {path}");
                }
                catch (Exception failure) when (failure is ArgumentException or UriFormatException)
                {
                    // Try the default repository; reporting must never mask the original failure.
                }
            }
        }
        catch (Exception)
        {
            // Even link building must not throw while reporting.
        }

        return new Uri("https://github.com/issues/new");
    }

    private static string SafeMessage(Exception exception)
    {
        try
        {
            return exception.Message;
        }
        catch (Exception)
        {
            return "(exception message unavailable)";
        }
    }

    private static string? Write(
        string text, string? dataDirectory, TimeProvider clock, string? tempDirectory)
    {
        try
        {
            string fallback = tempDirectory ?? Path.GetTempPath();
            foreach (string? directory in new[] { dataDirectory, fallback })
            {
                if (string.IsNullOrEmpty(directory))
                {
                    continue;
                }

                try
                {
                    Directory.CreateDirectory(directory);
                    string stamp = clock.GetUtcNow().UtcDateTime
                        .ToString("yyyyMMddTHHmmssZ", CultureInfo.InvariantCulture);
                    string path = Path.Combine(
                        directory,
                        $"crash-{stamp}-{Guid.NewGuid().ToString("N")[..8]}.log");
                    File.WriteAllText(path, text);
                    return path;
                }
                catch (Exception)
                {
                    // Try the next location; reporting must never mask the original failure.
                }
            }
        }
        catch (Exception)
        {
            // Even resolving the temporary folder must not throw while reporting.
        }

        return null;
    }
}
