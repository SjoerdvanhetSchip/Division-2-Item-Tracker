using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Tests;

public sealed class GitHubIssueLinkTests
{
    private const string Repository = "SjoerdvanhetSchip/Division-2-Item-Tracker";

    [Fact]
    public void Build_Report_EncodesTheTitleAndBody()
    {
        Uri url = GitHubIssueLink.Build(
            Repository, "Crash (Startup): InvalidOperationException", "line 1\nline 2 & #3");

        Assert.StartsWith($"https://github.com/{Repository}/issues/new?", url.AbsoluteUri);
        (string title, string body) = ReadParameters(url);
        Assert.Equal("Crash (Startup): InvalidOperationException", title);
        Assert.Equal("line 1\nline 2 & #3", body);
    }

    [Fact]
    public void Build_ShortBody_KeepsItUnchanged()
    {
        Uri url = GitHubIssueLink.Build(Repository, "Crash", "short body");

        (_, string body) = ReadParameters(url);
        Assert.Equal("short body", body);
    }

    [Fact]
    public void Build_LongBody_TruncatesButKeepsTheFooterAndAUsableUrl()
    {
        string body = new('a', GitHubIssueLink.MaximumBodyLength * 3);

        Uri url = GitHubIssueLink.Build(Repository, "Crash", body, @"Report file: C:\data\crash.log");

        (_, string parsed) = ReadParameters(url);
        Assert.StartsWith(new string('a', GitHubIssueLink.MaximumBodyLength), parsed);
        Assert.Contains("(truncated)", parsed);
        Assert.EndsWith(@"Report file: C:\data\crash.log", parsed);
        Assert.True(url.AbsoluteUri.Length < 8000, $"URL is {url.AbsoluteUri.Length} characters.");
    }

    [Fact]
    public void Build_BlankRepository_Throws()
    {
        Assert.Throws<ArgumentException>(() => GitHubIssueLink.Build(" ", "Crash", "body"));
    }

    [Fact]
    public void Build_MalformedRepository_Throws()
    {
        Assert.Throws<ArgumentException>(() => GitHubIssueLink.Build("owner/name\ninjected", "Crash", "body"));
    }

    private static (string Title, string Body) ReadParameters(Uri url)
    {
        Dictionary<string, string> values = url.Query
            .TrimStart('?')
            .Split('&')
            .Select(part => part.Split('=', 2))
            .ToDictionary(pair => pair[0], pair => Uri.UnescapeDataString(pair[1]));

        return (values["title"], values["body"]);
    }
}
