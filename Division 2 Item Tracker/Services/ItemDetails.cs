namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Turns the stored attribute summary and talent text into what the checklist hover panels show.
/// The separator and the wiki URL stay here so the page only renders the result and the tests get a
/// plain target.
/// </summary>
public static class ItemDetails
{
    private const string AttributeSeparator = " · ";
    private const string WikiSearchBaseUrl = "https://thedivision.fandom.com/wiki/Special:Search?query=";

    /// <summary>Splits the stored summary into its trimmed, non-empty attribute entries.</summary>
    public static IReadOnlyList<string> SplitAttributes(string? attributes)
    {
        if (string.IsNullOrWhiteSpace(attributes))
        {
            return [];
        }

        return attributes.Split(
            AttributeSeparator,
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    /// <summary>Returns whether the summary has at least one attribute entry.</summary>
    public static bool HasAttributes(string? attributes) => SplitAttributes(attributes).Count > 0;

    /// <summary>Returns the Fandom wiki search URL for an item name.</summary>
    public static string BuildWikiSearchUrl(string itemName) =>
        WikiSearchBaseUrl + Uri.EscapeDataString(itemName);
}
