using System.Globalization;
using System.Resources;
using Division_2_Item_Tracker.Models;

namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Resolves display-only domain labels from resources. The vocabularies in <c>Models/</c> stay
/// invariant because parsing and storage depend on those spellings; this class only changes what
/// the user sees.
/// </summary>
public static class DisplayText
{
    // The assembly name contains spaces, but the embedded resource uses the root namespace with
    // underscores. SharedResource sits in that root namespace, so it names the resource correctly.
    // The RootNamespace assembly attribute keeps IStringLocalizer<T> on the same base name.
    private static readonly string ResourceBaseName = $"{typeof(SharedResource).Namespace}.Resources.Display";

    private static readonly ResourceManager Resources = new(
        ResourceBaseName,
        typeof(DisplayText).Assembly);

    /// <summary>Returns the display label for an item rarity.</summary>
    public static string Rarity(ItemRarity value) => Lookup($"Rarity_{value}", value.ToString());

    /// <summary>Returns the display label for an item category.</summary>
    public static string Category(ItemCategory value) =>
        Lookup($"Category_{value}", ItemCategoryVocabulary.Label(value));

    /// <summary>Returns the display label for a gear slot.</summary>
    public static string GearSlot(GearSlot value) =>
        Lookup($"GearSlot_{value}", GearSlotVocabulary.Label(value));

    /// <summary>Returns the display label for a weapon type.</summary>
    public static string WeaponType(WeaponType value) =>
        Lookup($"WeaponType_{value}", WeaponTypeVocabulary.Label(value));

    /// <summary>Returns the display label for a gear-mod group.</summary>
    public static string GearModGroup(GearModGroup value) =>
        Lookup($"GearModGroup_{value}", GearModGroupVocabulary.Label(value));

    /// <summary>Returns the display name for a gear-mod key, falling back to its stored name.</summary>
    public static string GearModName(string key, string fallback) => Lookup($"GearMod_{key}", fallback);

    /// <summary>Returns the display suffix for a gear-mod unit.</summary>
    public static string UnitSuffix(GearModUnit value) =>
        Lookup($"GearModUnit_{value}", GearModUnitVocabulary.Suffix(value));

    /// <summary>Returns a dashboard card label, falling back to the English key text.</summary>
    public static string Card(string key, string fallback) => Lookup($"Card_{key}", fallback);

    /// <summary>Returns a dashboard detail label, falling back to the English key text.</summary>
    public static string Detail(string key, string fallback) => Lookup($"Detail_{key}", fallback);

    /// <summary>Returns a localized item count, singular or plural.</summary>
    public static string ItemCount(int count)
    {
        string fallback = count == 1 ? "{0} item" : "{0} items";
        string format = Lookup(count == 1 ? "ItemCount_One" : "ItemCount_Other", fallback);
        return string.Format(CultureInfo.CurrentCulture, format, count);
    }

    /// <summary>Formats a timestamp with the active culture's short date and time pattern.</summary>
    public static string Timestamp(DateTime value) => value.ToString("g", CultureInfo.CurrentCulture);

    private static string Lookup(string key, string fallback) =>
        Resources.GetString(key, CultureInfo.CurrentUICulture) ?? fallback;
}
