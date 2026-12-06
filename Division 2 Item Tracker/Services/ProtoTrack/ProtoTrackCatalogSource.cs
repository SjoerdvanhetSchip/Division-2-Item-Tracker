using Division_2_Item_Tracker.Models;
using Microsoft.Extensions.Options;

namespace Division_2_Item_Tracker.Services.ProtoTrack;

/// <summary>
/// Reads the configured ProtoTrack wiki pages and maps their atlases to catalog entries. This is
/// the only place that knows the source's shape; swapping sources means replacing this class.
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
        CatalogOptions settings = options.Value;
        string[] sources = settings.Sources.Length > 0 ? settings.Sources : DefaultSources;

        Uri baseAddress = new Uri(settings.BaseAddress);
        HttpClient client = httpClientFactory.CreateClient(HttpClientName);
        List<CatalogEntry> entries = new List<CatalogEntry>();

        foreach (string source in sources)
        {
            Uri pageUrl = new Uri(baseAddress, source);
            string html = await ReadAsync(client, pageUrl, cancellationToken);

            AtlasReference atlas = AtlasLocator.Locate(html, pageUrl);
            string atlasJson = await ReadAsync(client, atlas.CatalogUrl, cancellationToken);

            IReadOnlyList<CatalogEntry> pageEntries = ProtoTrackItemParser.Parse(atlasJson, pageUrl, atlas.AtlasName);
            CatalogPageValidator.EnsureRecognizable(pageEntries, pageUrl);

            logger.LogInformation("Read {ItemCount} items from {PageUrl}.", pageEntries.Count, pageUrl);
            entries.AddRange(pageEntries);
        }

        IGrouping<string, CatalogEntry>? duplicate = entries
            .GroupBy(entry => entry.SourceId, StringComparer.Ordinal)
            .FirstOrDefault(group => group.Count() > 1);
        if (duplicate is not null)
        {
            throw new InvalidDataException($"ProtoTrack returned the id '{duplicate.Key}' more than once.");
        }

        return entries;
    }

    private static async Task<string> ReadAsync(
        HttpClient client,
        Uri url,
        CancellationToken cancellationToken)
    {
        try
        {
            return await client.GetStringAsync(url, cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            throw new HttpRequestException($"Could not read {url}: {exception.Message}", exception);
        }
    }
}
