using System.Text.RegularExpressions;
using Division_2_Item_Tracker.Models;

namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Derives the ProtoTrack source URL for a user-authored item from its rarity, category, and name,
/// matching the page and <c>#item=</c> slug shape the atlas parser produces.
/// </summary>
public static partial class ItemUrlBuilder
{
    /// <summary>Builds the ProtoTrack link for one item.</summary>
    public static string Build(ItemRarity rarity, ItemCategory category, string name)
    {
        string page = rarity == ItemRarity.Exotic
            ? "exotic-gear.php"
            : category == ItemCategory.Gear
                ? "named-gear.php"
                : "named-weapons.php";
        string slug = SlugRegex().Replace(name.Trim().ToLowerInvariant(), "-").Trim('-');
        return $"https://prototrack.gg/{page}#item={slug}";
    }

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex SlugRegex();
}
