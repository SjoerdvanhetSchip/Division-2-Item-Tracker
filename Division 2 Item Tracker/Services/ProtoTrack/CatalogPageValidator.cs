using Division_2_Item_Tracker.Models;

namespace Division_2_Item_Tracker.Services.ProtoTrack;

/// <summary>
/// Rejects a page that yielded no recognizable catalog. Keeping unknown-category items as Other
/// must not let a category-detection regression fill the Other bucket silently.
/// </summary>
public static class CatalogPageValidator
{
    /// <summary>
    /// Throws when the page produced no entries, or only entries whose category is Other.
    /// </summary>
    /// <param name="entries">Entries parsed from one source page.</param>
    /// <param name="pageUrl">Page the entries came from; included in the error.</param>
    public static void EnsureRecognizable(IReadOnlyCollection<CatalogEntry> entries, Uri pageUrl)
    {
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(pageUrl);

        if (entries.Count == 0)
        {
            throw new InvalidDataException(
                $"ProtoTrack returned no items for {pageUrl}. The page markup may have changed.");
        }

        if (entries.All(entry => entry.Category == ItemCategory.Other))
        {
            throw new InvalidDataException(
                $"ProtoTrack returned no recognizable gear or weapon items for {pageUrl}. " +
                "The page markup may have changed.");
        }
    }
}
