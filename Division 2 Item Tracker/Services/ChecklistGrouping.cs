using Division_2_Item_Tracker.Models;

namespace Division_2_Item_Tracker.Services;

/// <summary>One checklist section with its heading and the items it contains.</summary>
public sealed record ChecklistGroup(string Label, IReadOnlyList<Item> Items);

/// <summary>
/// Groups the checklist rows by category and slot/type and orders the groups by the canonical
/// taxonomy, so the page does not have to know the ordering rules.
/// </summary>
public static class ChecklistGrouping
{
    /// <summary>Groups and orders items by category, canonical slot/type, and raw text.</summary>
    public static IReadOnlyList<ChecklistGroup> Group(IEnumerable<Item> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        return items
            .GroupBy(KeyFor)
            .Select(group => new
            {
                Key = group.Key,
                Items = (IReadOnlyList<Item>)group.ToList()
            })
            .OrderBy(group => group.Key.CategoryRank)
            .ThenBy(group => group.Key.TypeRank)
            .ThenBy(group => group.Key.SlotText, StringComparer.OrdinalIgnoreCase)
            .ThenBy(group => group.Key.SlotText, StringComparer.Ordinal)
            .Select(group => new ChecklistGroup(
                $"{DisplayText.Category(group.Key.Category)} · {group.Key.TypeLabel}",
                group.Items))
            .ToList();
    }

    private static GroupKey KeyFor(Item item)
    {
        string slotText = item.Slot?.Trim() ?? string.Empty;
        return item.Category switch
        {
            ItemCategory.Gear when item.GearSlot is { } gearSlot =>
                new GroupKey(item.Category, gearSlot, null, string.Empty),
            ItemCategory.Weapon when item.WeaponType is { } weaponType =>
                new GroupKey(item.Category, null, weaponType, string.Empty),
            _ => new GroupKey(item.Category, null, null, slotText)
        };
    }

    private readonly record struct GroupKey(
        ItemCategory Category,
        GearSlot? GearSlot,
        WeaponType? WeaponType,
        string SlotText)
    {
        public int CategoryRank => ItemCategoryVocabulary.Rank(Category);

        public int TypeRank => Category switch
        {
            ItemCategory.Gear when GearSlot is { } gearSlot => GearSlotVocabulary.Rank(gearSlot),
            ItemCategory.Weapon when WeaponType is { } weaponType => WeaponTypeVocabulary.Rank(weaponType),
            _ => int.MaxValue
        };

        public string TypeLabel => Category switch
        {
            ItemCategory.Gear when GearSlot is { } gearSlot => DisplayText.GearSlot(gearSlot),
            ItemCategory.Weapon when WeaponType is { } weaponType => DisplayText.WeaponType(weaponType),
            _ => SlotText.Length == 0 ? DisplayText.Category(ItemCategory.Other) : SlotText
        };
    }
}
