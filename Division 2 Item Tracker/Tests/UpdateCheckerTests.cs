using System.Net;
using System.Text;
using Division_2_Item_Tracker.Models;
using Division_2_Item_Tracker.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Division_2_Item_Tracker.Tests;

public sealed class UpdateCheckerTests
{
    [Fact]
    public async Task GetStatusAsync_NewerRelease_ReportsItWithTheReleaseUrl()
    {
        string tag = $"v{ApplicationVersion.Current.Major + 1}.0.0";
        (UpdateChecker checker, _) = Create(Release(tag, "https://github.com/example/releases/1"));

        UpdateStatus status = await checker.GetStatusAsync(CancellationToken.None);

        Assert.Equal(UpdateState.Available, status.State);
        Assert.Equal(new Version(tag[1..]), status.LatestVersion);
        Assert.Equal("https://github.com/example/releases/1", status.ReleaseUrl);
    }

    [Fact]
    public async Task GetStatusAsync_SameVersion_IsUpToDate()
    {
        (UpdateChecker checker, _) = Create(Release($"v{ApplicationVersion.Display}"));

        UpdateStatus status = await checker.GetStatusAsync(CancellationToken.None);

        Assert.Equal(UpdateState.UpToDate, status.State);
    }

    [Fact]
    public async Task GetStatusAsync_OlderRelease_IsUpToDate()
    {
        (UpdateChecker checker, _) = Create(Release("v0.0.1"));

        UpdateStatus status = await checker.GetStatusAsync(CancellationToken.None);

        Assert.Equal(UpdateState.UpToDate, status.State);
    }

    [Fact]
    public async Task GetStatusAsync_UnreadableTag_IsUnknown()
    {
        (UpdateChecker checker, _) = Create(Release("nightly"));

        UpdateStatus status = await checker.GetStatusAsync(CancellationToken.None);

        Assert.Equal(UpdateState.Unknown, status.State);
    }

    [Fact]
    public async Task GetStatusAsync_NoRelease_IsUnknown()
    {
        (UpdateChecker checker, _) = Create(new HttpResponseMessage(HttpStatusCode.NotFound));

        UpdateStatus status = await checker.GetStatusAsync(CancellationToken.None);

        Assert.Equal(UpdateState.Unknown, status.State);
    }

    [Fact]
    public async Task GetStatusAsync_MalformedJson_IsUnknown()
    {
        (UpdateChecker checker, _) = Create(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{ not json", Encoding.UTF8, "application/json")
        });

        UpdateStatus status = await checker.GetStatusAsync(CancellationToken.None);

        Assert.Equal(UpdateState.Unknown, status.State);
    }

    [Fact]
    public async Task GetStatusAsync_NetworkFailure_IsUnknown()
    {
        StubHandler handler = new(() => throw new HttpRequestException("offline"));
        UpdateChecker checker = CreateChecker(handler);

        UpdateStatus status = await checker.GetStatusAsync(CancellationToken.None);

        Assert.Equal(UpdateState.Unknown, status.State);
    }

    [Fact]
    public async Task GetStatusAsync_Disabled_MakesNoRequest()
    {
        StubHandler handler = new(() => Release($"v{ApplicationVersion.Current.Major + 1}.0.0"));
        UpdateChecker checker = CreateChecker(handler, enabled: false);

        UpdateStatus status = await checker.GetStatusAsync(CancellationToken.None);

        Assert.Equal(UpdateState.Unknown, status.State);
        Assert.Equal(0, handler.Requests.Count);
    }

    [Fact]
    public async Task GetStatusAsync_RepeatedReads_MakeOneRequest()
    {
        StubHandler handler = new(() => Release($"v{ApplicationVersion.Current.Major + 1}.0.0"));
        UpdateChecker checker = CreateChecker(handler);

        await checker.GetStatusAsync(CancellationToken.None);
        await checker.GetStatusAsync(CancellationToken.None);
        await checker.GetStatusAsync(CancellationToken.None);

        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task GetStatusAsync_Request_CarriesTheRepositoryAndUserAgent()
    {
        StubHandler handler = new(() => Release("v1.0.0"));
        UpdateChecker checker = CreateChecker(handler);

        await checker.GetStatusAsync(CancellationToken.None);

        HttpRequestMessage request = Assert.Single(handler.Requests);
        Assert.Equal("https://api.github.com/repos/SjoerdvanhetSchip/Division-2-Item-Tracker/releases/latest", request.RequestUri?.AbsoluteUri);
        Assert.Contains("Division2ItemTracker", request.Headers.UserAgent.ToString());
    }

    [Theory]
    [InlineData("v1.2.3", "1.2.3")]
    [InlineData("1.2.3", "1.2.3")]
    [InlineData("V2.0.0", "2.0.0")]
    [InlineData(" v1.2 ", "1.2.0")]
    [InlineData("nightly", null)]
    [InlineData("v1.2.3-beta", null)]
    [InlineData("", null)]
    [InlineData(null, null)]
    public void ParseTag_TagText_ReturnsTheNormalizedVersionOrNull(string? tag, string? expected)
    {
        Version? version = UpdateChecker.ParseTag(tag);

        Assert.Equal(expected is null ? null : new Version(expected), version);
    }

    private static (UpdateChecker Checker, StubHandler Handler) Create(HttpResponseMessage response)
    {
        StubHandler handler = new(() => response);
        return (CreateChecker(handler), handler);
    }

    private static UpdateChecker CreateChecker(StubHandler handler, bool enabled = true)
    {
        HttpClient client = new(handler) { BaseAddress = new Uri("https://api.github.com/") };
        return new UpdateChecker(
            new StubFactory(client),
            Options.Create(new UpdateOptions { Enabled = enabled }),
            NullLogger<UpdateChecker>.Instance);
    }

    private static HttpResponseMessage Release(string tag, string? htmlUrl = null) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent(
                $$"""{"tag_name":"{{tag}}","html_url":"{{htmlUrl ?? $"https://github.com/example/releases/{tag}"}}"}""",
                Encoding.UTF8,
                "application/json")
        };

    private sealed class StubFactory(HttpClient client) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => client;
    }

    private sealed class StubHandler(Func<HttpResponseMessage> respond) : HttpMessageHandler
    {
        public List<HttpRequestMessage> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(request);
            return Task.FromResult(respond());
        }
    }
}
