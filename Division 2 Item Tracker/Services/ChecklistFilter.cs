using Division_2_Item_Tracker.Models;

namespace Division_2_Item_Tracker.Services;

/// <summary>
/// The checklist's filtering rules, kept out of the component so the category cascade, the
/// slot/type options, and the combined filters are testable without rendering Blazor.
/// </summary>
public static class ChecklistFilter
{
    /// <summary>
    /// The number of trimmed search characters from which a search counts as a deliberate lookup.
    /// </summary>
    public const int MinimumRevealSearchLength = 4;

    /// <summary>
    /// Whether the trimmed search term is long enough to reveal collected matches.
    /// </summary>
    public static bool IsSearchSpecific(string search)
    {
        ArgumentNullException.ThrowIfNull(search);

        return search.Trim().Length >= MinimumRevealSearchLength;
    }

    /// <summary>
    /// Whether turning hide-collected off would reveal items the current filters otherwise hide.
    /// </summary>
    public static bool ShouldRevealCollected(IEnumerable<Item> items, ItemFilters filters)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(filters);

        if (!filters.HideCollected || !IsSearchSpecific(filters.Search))
        {
            return false;
        }

        if (Apply(items, filters).Count > 0)
        {
            return false;
        }

        return Apply(items, filters with { HideCollected = false }).Count > 0;
    }

    /// <summary>
    /// The specific types that occur among the active items in scope. Gear slots come first, then
    /// weapon types, each in vocabulary order. Other and an empty catalog offer no options.
    /// </summary>
    public static IReadOnlyList<ItemTypeOption> GetTypeOptions(IEnumerable<Item> items, ItemCategory? category)
    {
        ArgumentNullException.ThrowIfNull(items);

        List<Item> active = items.Where(item => item.IsActive).ToList();
        List<ItemTypeOption> options = new List<ItemTypeOption>();

        if (category is null or ItemCategory.Gear)
        {
            HashSet<GearSlot> occurring = active
                .Where(item => item.Category == ItemCategory.Gear)
                .Select(item => item.GearSlot)
                .OfType<GearSlot>()
                .ToHashSet();

            foreach ((GearSlot value, string _) in GearSlotVocabulary.All)
            {
                if (occurring.Contains(value))
                {
                    options.Add(new ItemTypeOption(ItemCategory.Gear, DisplayText.GearSlot(value), value, null));
                }
            }
        }

        if (category is null or ItemCategory.Weapon)
        {
            HashSet<WeaponType> occurring = active
                .Where(item => item.Category == ItemCategory.Weapon)
                .Select(item => item.WeaponType)
                .OfType<WeaponType>()
                .ToHashSet();

            foreach ((WeaponType value, string _) in WeaponTypeVocabulary.All)
            {
                if (occurring.Contains(value))
                {
                    options.Add(new ItemTypeOption(ItemCategory.Weapon, DisplayText.WeaponType(value), null, value));
                }
            }
        }

        return options;
    }

    /// <summary>Clears a selected type that no longer occurs in the selected category.</summary>
    public static ItemTypeOption? NormalizeType(
        ItemTypeOption? type,
        IEnumerable<Item> items,
        ItemCategory? category)
    {
        if (type is null)
        {
            return null;
        }

        return GetTypeOptions(items, category)
            .FirstOrDefault(option => option.Key == type.Key);
    }

    /// <summary>Applies every filter with AND and shows only active items.</summary>
    public static IReadOnlyList<Item> Apply(IEnumerable<Item> items, ItemFilters filters)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(filters);

        IEnumerable<Item> result = items.Where(item => item.IsActive);
        IReadOnlyCollection<string> hiddenSources = filters.HiddenSources ?? [];

        if (hiddenSources.Count > 0)
        {
            result = result.Where(item => !AcquisitionSources.IsHidden(item.Acquisition, hiddenSources));
        }

        if (filters.Rarity is { } rarity)
        {
            result = result.Where(item => item.Rarity == rarity);
        }

        if (filters.Category is { } category)
        {
            result = result.Where(item => item.Category == category);
        }

        if (filters.Type is { } type)
        {
            result = type.GearSlot is { } gearSlot
                ? result.Where(item => item.GearSlot == gearSlot)
                : result.Where(item => item.WeaponType == type.WeaponType);
        }

        if (filters.HideCollected)
        {
            result = result.Where(item => item.CollectedUtc is null);
        }

        string search = filters.Search.Trim();
        if (search.Length > 0)
        {
            result = result.Where(item => Matches(item, search));
        }

        return result.ToList();
    }

    private static bool Matches(Item item, string search) =>
        item.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
        || item.TalentName.Contains(search, StringComparison.OrdinalIgnoreCase)
        || item.BrandOrVariant.Contains(search, StringComparison.OrdinalIgnoreCase)
        || item.Slot.Contains(search, StringComparison.OrdinalIgnoreCase)
        || item.Acquisition.Contains(search, StringComparison.OrdinalIgnoreCase);
}
