using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Division_2_Item_Tracker.Models;
using Microsoft.Extensions.Options;

namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Checks the configured GitHub repository's latest release and compares it with the running
/// version. The result is cached for the process, and every failure becomes an unknown status, so
/// the check can never break a page.
/// </summary>
public sealed class UpdateChecker(
    IHttpClientFactory httpClientFactory,
    IOptions<UpdateOptions> options,
    ILogger<UpdateChecker> logger)
{
    public const string HttpClientName = nameof(UpdateChecker);

    private readonly object _gate = new();
    private Task<UpdateStatus>? _cached;

    /// <summary>Returns the cached status, starting the single check on first use.</summary>
    public Task<UpdateStatus> GetStatusAsync(CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            _cached ??= CheckQuietlyAsync();
        }

        // Waiting can be cancelled by the caller without cancelling the shared check.
        return _cached.WaitAsync(cancellationToken);
    }

    /// <summary>Parses a release tag such as <c>v1.2.3</c>, or returns null when it is not a version.</summary>
    public static Version? ParseTag(string? tag)
    {
        if (string.IsNullOrWhiteSpace(tag))
        {
            return null;
        }

        string text = tag.Trim();
        if (text.StartsWith('v') || text.StartsWith('V'))
        {
            text = text[1..];
        }

        return Version.TryParse(text, out Version? version)
            ? Normalize(version)
            : null;
    }

    private static Version Normalize(Version version) =>
        new(version.Major, version.Minor, Math.Max(version.Build, 0));

    private async Task<UpdateStatus> CheckQuietlyAsync()
    {
        UpdateOptions settings = options.Value;
        if (!settings.Enabled)
        {
            return UpdateStatus.Unknown;
        }

        try
        {
            HttpClient client = httpClientFactory.CreateClient(HttpClientName);
            using HttpRequestMessage request = new(
                HttpMethod.Get, $"repos/{settings.Repository}/releases/latest");
            request.Headers.UserAgent.ParseAdd($"Division2ItemTracker/{ApplicationVersion.Display}");
            using HttpResponseMessage response = await client.SendAsync(request, CancellationToken.None);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogInformation(
                    "No GitHub release could be read for {Repository}: {StatusCode}.",
                    settings.Repository, response.StatusCode);
                return UpdateStatus.Unknown;
            }

            ReleasePayload? release = await response.Content.ReadFromJsonAsync<ReleasePayload>();
            Version? latest = ParseTag(release?.TagName);
            if (latest is null)
            {
                logger.LogInformation("The latest GitHub release tag could not be read as a version.");
                return UpdateStatus.Unknown;
            }

            return latest > Normalize(ApplicationVersion.Current)
                ? UpdateStatus.Available(latest, release?.HtmlUrl)
                : UpdateStatus.UpToDate;
        }
        catch (Exception exception)
            when (exception is HttpRequestException or TaskCanceledException or JsonException or NotSupportedException)
        {
            logger.LogInformation(exception, "Could not check GitHub for updates.");
            return UpdateStatus.Unknown;
        }
    }

    private sealed record ReleasePayload(
        [property: JsonPropertyName("tag_name")] string? TagName,
        [property: JsonPropertyName("html_url")] string? HtmlUrl);
}
