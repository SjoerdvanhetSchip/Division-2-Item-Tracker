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
        Assert.Contains("Context: Startup", text);
        Assert.Contains("System.InvalidOperationException: boom", text);
        Assert.Contains("---> System.IO.IOException: inner", text);
        Assert.Contains("CaptureThrown", text);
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

        CrashReport report = CrashReporter.Capture(new InvalidOperationException("boom"), "Startup", _root, Repository);
        _written.Add(report.FilePath!);

        Assert.Equal(_root, Path.GetDirectoryName(report.FilePath));
        Assert.Equal(report.Text, File.ReadAllText(report.FilePath!));
        Assert.StartsWith($"https://github.com/{Repository}/issues/new?", report.IssueUrl.AbsoluteUri);
    }

    [Fact]
    public void Capture_Twice_WritesTwoFiles()
    {
        Directory.CreateDirectory(_root);

        CrashReport first = CrashReporter.Capture(new InvalidOperationException("one"), "Startup", _root, Repository);
        CrashReport second = CrashReporter.Capture(new InvalidOperationException("two"), "Startup", _root, Repository);
        _written.Add(first.FilePath!);
        _written.Add(second.FilePath!);

        Assert.NotEqual(first.FilePath, second.FilePath);
    }

    [Fact]
    public void Capture_UnwritableFolder_FallsBackToTheTemporaryFolder()
    {
        Directory.CreateDirectory(_root);
        string blocker = Path.Combine(_root, "blocker");
        File.WriteAllText(blocker, "a file, not a folder");

        CrashReport report = CrashReporter.Capture(new InvalidOperationException("boom"), "Startup", blocker, Repository);
        _written.Add(report.FilePath!);

        Assert.Equal(
            Path.GetFullPath(Path.GetTempPath()).TrimEnd(Path.DirectorySeparatorChar),
            Path.GetDirectoryName(report.FilePath));
        Assert.True(File.Exists(report.FilePath));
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
