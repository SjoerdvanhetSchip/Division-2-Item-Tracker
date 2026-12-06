using System.Net;
using System.Text.RegularExpressions;

namespace Division_2_Item_Tracker.Services.ProtoTrack;

/// <summary>
/// Locates the JSON atlas a ProtoTrack page renders from. The page carries the catalog URL and the
/// atlas name on its <c>#wa-app</c> element, so the source never has to hardcode an asset path.
/// </summary>
public static partial class AtlasLocator
{
    /// <summary>
    /// Reads the <c>#wa-app</c> element and resolves its <c>data-catalog</c> value against the page.
    /// </summary>
    /// <param name="html">Full HTML of the page.</param>
    /// <param name="pageUrl">Address the page was read from; used to resolve a relative catalog URL.</param>
    /// <exception cref="InvalidDataException">The page has no <c>#wa-app</c> catalog link.</exception>
    public static AtlasReference Locate(string html, Uri pageUrl)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(html);
        ArgumentNullException.ThrowIfNull(pageUrl);

        Match app = AppElementRegex().Match(html);
        Match catalog = app.Success ? CatalogAttributeRegex().Match(app.Value) : Match.Empty;

        if (!catalog.Success)
        {
            throw new InvalidDataException(
                $"ProtoTrack page {pageUrl} has no catalog link. The page markup may have changed.");
        }

        Match atlas = AtlasAttributeRegex().Match(app.Value);
        Uri catalogUrl = new Uri(pageUrl, WebUtility.HtmlDecode(catalog.Groups["url"].Value));
        string atlasName = atlas.Success ? WebUtility.HtmlDecode(atlas.Groups["name"].Value).Trim() : string.Empty;

        return new AtlasReference(catalogUrl, atlasName);
    }

    [GeneratedRegex("<[^>]*\\bid\\s*=\\s*[\"']wa-app[\"'][^>]*>")]
    private static partial Regex AppElementRegex();

    [GeneratedRegex("data-catalog\\s*=\\s*[\"'](?<url>[^\"']+)[\"']")]
    private static partial Regex CatalogAttributeRegex();

    [GeneratedRegex("data-atlas\\s*=\\s*[\"'](?<name>[^\"']+)[\"']")]
    private static partial Regex AtlasAttributeRegex();
}

/// <summary>The atlas a page renders from: where its items live and which page family it is.</summary>
/// <param name="CatalogUrl">Absolute URL of the JSON atlas.</param>
/// <param name="AtlasName">The page's <c>data-atlas</c> value, or an empty string when it is absent.</param>
public sealed record AtlasReference(Uri CatalogUrl, string AtlasName);
