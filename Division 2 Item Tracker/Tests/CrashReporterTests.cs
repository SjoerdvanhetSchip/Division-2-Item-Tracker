using System.Runtime.InteropServices;
using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Tests;

public sealed class CrashReporterTests : IDisposable
{
    private const string Repository = "SjoerdvanhetSchip/Division-2-Item-Tracker";

    private readonly string _root = Path.Combine(Path.GetTempPath(), $"itemtracker-crash-{Guid.NewGuid():N}");
    private readonly List<string> _written = [];

    [Fact]
    public void Format_Exception_ContainsTheHeaderAndTheFullException()
    {
        InvalidOperationException exception = CaptureThrown();

        string text = CrashReporter.Format(exception, "Startup");

        Assert.Contains("Division 2 Item Tracker crash report", text);
        Assert.Contains($"Version: {ApplicationVersion.Display}", text);
        Assert.Contains($"OS: {RuntimeInformation.OSDescription}", text);
        Assert.Matches(@"Time \(UTC\): \d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}", text);
        Assert.Contains("Context: Startup", text);
        Assert.Contains("System.InvalidOperationException: boom", text);
        Assert.Contains("---> System.IO.IOException: inner", text);
        Assert.Contains("CaptureThrown", text);
    }

    [Fact]
    public void Format_WithTimeProvider_UsesItsUtcTime()
    {
        TestTimeProvider clock = new(new DateTimeOffset(2026, 12, 31, 10, 20, 30, TimeSpan.FromHours(2)));

        string text = CrashReporter.Format(new InvalidOperationException("boom"), "Unhandled", clock);

        Assert.Contains("Time (UTC): 2026-12-31 08:20:30", text);
    }

    private static InvalidOperationException CaptureThrown()
    {
        try
        {
            throw new InvalidOperationException("boom", new IOException("inner"));
        }
        catch (InvalidOperationException caught)
        {
            return caught;
        }
    }

    [Fact]
    public void Capture_WritableFolder_WritesTheReportThereAndLinksTheIssue()
    {
        Directory.CreateDirectory(_root);

        CrashReport report = CrashReporter.Capture(
            new InvalidOperationException("boom"), "Startup", _root, Repository);
        Assert.NotNull(report.FilePath);
        string path = report.FilePath;
        _written.Add(path);

        Assert.Equal(_root, Path.GetDirectoryName(path));
        Assert.Equal(report.Text, File.ReadAllText(path));
        Assert.StartsWith($"https://github.com/{Repository}/issues/new?", report.IssueUrl.AbsoluteUri);
    }

    [Fact]
    public void Capture_Twice_WritesTwoFiles()
    {
        Directory.CreateDirectory(_root);

        CrashReport first = CrashReporter.Capture(new InvalidOperationException("one"), "Startup", _root, Repository);
        CrashReport second = CrashReporter.Capture(new InvalidOperationException("two"), "Startup", _root, Repository);
        Assert.NotNull(first.FilePath);
        Assert.NotNull(second.FilePath);
        string firstPath = first.FilePath;
        string secondPath = second.FilePath;
        _written.Add(firstPath);
        _written.Add(secondPath);

        Assert.NotEqual(firstPath, secondPath);
    }

    [Fact]
    public void Capture_UnwritableFolder_FallsBackToTheTemporaryFolder()
    {
        string blocker = CreateBlocker();

        CrashReport report = CrashReporter.Capture(
            new InvalidOperationException("boom"), "Startup", blocker, Repository);
        Assert.NotNull(report.FilePath);
        string path = report.FilePath;
        _written.Add(path);

        Assert.Equal(
            Path.GetFullPath(Path.GetTempPath()).TrimEnd(Path.DirectorySeparatorChar),
            Path.GetDirectoryName(path));
        Assert.True(File.Exists(path));
    }

    [Fact]
    public void Capture_UnwritableFolder_UsesTheInjectedTemporaryDirectory()
    {
        string blocker = CreateBlocker();
        string injected = Path.Combine(_root, "temp");

        CrashReport report = CrashReporter.Capture(
            new InvalidOperationException("boom"), "Unhandled", blocker, Repository,
            tempDirectory: injected);
        Assert.NotNull(report.FilePath);
        string path = report.FilePath;
        _written.Add(path);

        Assert.Equal(Path.GetFullPath(injected), Path.GetDirectoryName(path));
        Assert.Equal(report.Text, File.ReadAllText(path));
    }

    [Theory]
    [InlineData(" ")]
    [InlineData("owner/name\ninjected")]
    public void Capture_InvalidRepository_FallsBackToTheDefaultRepository(string repository)
    {
        Directory.CreateDirectory(_root);

        CrashReport report = CrashReporter.Capture(
            new InvalidOperationException("boom"), "Unhandled", _root, repository);
        Assert.NotNull(report.FilePath);
        string path = report.FilePath;
        _written.Add(path);

        Assert.StartsWith(
            $"https://github.com/{new UpdateOptions().Repository}/issues/new?",
            report.IssueUrl.AbsoluteUri);
        Assert.Equal(report.Text, File.ReadAllText(path));
    }

    [Fact]
    public void Capture_BothWriteLocationsFail_ReturnsNoFileAndStillLinksTheIssue()
    {
        string blocker = CreateBlocker();

        CrashReport report = CrashReporter.Capture(
            new InvalidOperationException("boom"), "Unhandled", blocker, " ",
            tempDirectory: blocker);

        Assert.Null(report.FilePath);
        Assert.Contains($"Version: {ApplicationVersion.Display}", report.Text);
        Assert.Contains($"OS: {RuntimeInformation.OSDescription}", report.Text);
        Assert.Contains("System.InvalidOperationException: boom", report.Text);
        Assert.StartsWith(
            $"https://github.com/{new UpdateOptions().Repository}/issues/new?",
            report.IssueUrl.AbsoluteUri);
    }

    private string CreateBlocker()
    {
        Directory.CreateDirectory(_root);
        string blocker = Path.Combine(_root, "blocker");
        File.WriteAllText(blocker, "a file, not a folder");
        return blocker;
    }

    public void Dispose()
    {
        foreach (string path in _written)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }
}
