using Division_2_Item_Tracker.Models;
using Microsoft.Extensions.Options;

namespace Division_2_Item_Tracker.Services.ProtoTrack;

/// <summary>
/// Reads the configured ProtoTrack wiki pages and maps them to catalog entries. This is the only
/// place that knows the source's shape; swapping sources means replacing this class.
/// </summary>
public sealed class ProtoTrackCatalogSource(
    IHttpClientFactory httpClientFactory,
    IOptions<CatalogOptions> options,
    ILogger<ProtoTrackCatalogSource> logger)
{
    public const string HttpClientName = nameof(ProtoTrackCatalogSource);

    private static readonly string[] DefaultSources =
    [
        "exotic-gear.php",
        "named-weapons.php",
        "named-gear.php"
    ];

    public async Task<IReadOnlyList<CatalogEntry>> FetchAsync(CancellationToken cancellationToken)
    {
        var settings = options.Value;
        var sources = settings.Sources.Length > 0 ? settings.Sources : DefaultSources;

        var baseAddress = new Uri(settings.BaseAddress);
        var client = httpClientFactory.CreateClient(HttpClientName);
        var entries = new List<CatalogEntry>();

        foreach (var source in sources)
        {
            var pageUrl = new Uri(baseAddress, source);
            string html;
            try
            {
                html = await client.GetStringAsync(pageUrl, cancellationToken);
            }
            catch (HttpRequestException exception)
            {
                throw new HttpRequestException($"Could not read {pageUrl}: {exception.Message}", exception);
            }

            var pageEntries = ProtoTrackItemParser.Parse(html, pageUrl);
            if (pageEntries.Count == 0)
            {
                throw new InvalidDataException(
                    $"ProtoTrack returned no items for {pageUrl}. The page markup may have changed.");
            }

            logger.LogInformation("Read {ItemCount} items from {PageUrl}.", pageEntries.Count, pageUrl);
            entries.AddRange(pageEntries);
        }

        var duplicate = entries
            .GroupBy(entry => entry.SourceId, StringComparer.Ordinal)
            .FirstOrDefault(group => group.Count() > 1);
        if (duplicate is not null)
        {
            throw new InvalidDataException($"ProtoTrack returned the id '{duplicate.Key}' more than once.");
        }

        return entries;
    }
}
