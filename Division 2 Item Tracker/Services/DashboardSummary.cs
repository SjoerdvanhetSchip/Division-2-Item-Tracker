using Division_2_Item_Tracker.Models;

namespace Division_2_Item_Tracker.Services;

/// <summary>One slot or weapon type in a summary card's breakdown.</summary>
public sealed record SummaryType(string Label, int Collected, int Total, int Percentage);

/// <summary>The gear slots or the weapon types of a summary card, in canonical order.</summary>
public sealed record SummaryTypeGroup(string Label, IReadOnlyList<SummaryType> Types);

/// <summary>A home page summary card with its totals, detail label, and per-type breakdown.</summary>
public sealed record SummaryCard(
    string Label,
    int Collected,
    int Total,
    int Percentage,
    IReadOnlyList<SummaryTypeGroup> Groups,
    string DetailLabel = "collected");

/// <summary>
/// Builds the home page cards and their per-type breakdown, so the page only renders what this
/// class decides and the taxonomy order stays in one plain, testable place.
/// </summary>
public static class DashboardSummary
{
    /// <summary>
    /// Returns the cards in display order: Exotics, Named, Weapons, Gear, and Other when it has
    /// items.
    /// </summary>
    public static IReadOnlyList<SummaryCard> Build(IEnumerable<Item> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        var all = items.ToList();
        var exotics = all.Where(item => item.Rarity == ItemRarity.Exotic).ToList();
        var named = all.Where(item => item.Rarity == ItemRarity.Named).ToList();
        var weapons = all.Where(item => item.Category == ItemCategory.Weapon).ToList();
        var gear = all.Where(item => item.Category == ItemCategory.Gear).ToList();
        var others = all.Where(item => item.Category == ItemCategory.Other).ToList();

        var cards = new List<SummaryCard>
        {
            BuildCard(DisplayText.Card("Exotics", "Exotics"), exotics,
                BuildGroups(exotics, includeGear: true, includeWeapons: true)),
            BuildCard(DisplayText.Card("Named", "Named"), named,
                BuildGroups(named, includeGear: true, includeWeapons: true)),
            BuildCard(DisplayText.Card("Weapons", "Weapons"), weapons,
                BuildGroups(weapons, includeGear: false, includeWeapons: true)),
            BuildCard(DisplayText.Card("Gear", "Gear"), gear,
                BuildGroups(gear, includeGear: true, includeWeapons: false))
        };

        if (others.Count > 0)
        {
            cards.Add(BuildCard(DisplayText.Card("Other", "Other"), others, []));
        }

        return cards;
    }

    /// <summary>
    /// Returns the gear-mod card: the number of fully complete mods over the total and the average
    /// power of every mod, rounded once to a whole percent.
    /// </summary>
    public static SummaryCard BuildGearModCard(IEnumerable<GearModState> mods)
    {
        ArgumentNullException.ThrowIfNull(mods);

        var all = mods.ToList();
        var complete = all.Count(mod => mod.IsComplete);
        var percentage = all.Count == 0
            ? 0
            : (int)Math.Round(100 * all.Average(mod => mod.Completion));

        return new SummaryCard(
            DisplayText.Card("GearMods", "Gear mods"),
            complete,
            all.Count,
            percentage,
            [],
            DisplayText.Detail("AveragePower", "average power"));
    }

    private static SummaryCard BuildCard(
        string label,
        IReadOnlyList<Item> items,
        IReadOnlyList<SummaryTypeGroup> groups)
    {
        var collected = items.Count(item => item.CollectedUtc.HasValue);
        var percentage = items.Count == 0 ? 0 : (int)Math.Round(100.0 * collected / items.Count);
        return new SummaryCard(
            label, collected, items.Count, percentage, groups, DisplayText.Detail("Collected", "collected"));
    }

    private static IReadOnlyList<SummaryTypeGroup> BuildGroups(
        IReadOnlyList<Item> items,
        bool includeGear,
        bool includeWeapons)
    {
        var groups = new List<SummaryTypeGroup>();

        if (includeGear)
        {
            var gearTypes = BuildGearTypes(items);
            if (gearTypes.Count > 0)
            {
                groups.Add(new SummaryTypeGroup(
                    DisplayText.Category(ItemCategory.Gear),
                    gearTypes));
            }
        }

        if (includeWeapons)
        {
            var weaponTypes = BuildWeaponTypes(items);
            if (weaponTypes.Count > 0)
            {
                groups.Add(new SummaryTypeGroup(
                    DisplayText.Category(ItemCategory.Weapon),
                    weaponTypes));
            }
        }

        return groups;
    }

    private static IReadOnlyList<SummaryType> BuildGearTypes(IEnumerable<Item> items)
    {
        var bySlot = items
            .Where(item => item.Category == ItemCategory.Gear && item.GearSlot is not null)
            .GroupBy(item => item.GearSlot!.Value)
            .ToDictionary(group => group.Key, group => group.ToList());

        return GearSlotVocabulary.All
            .Where(entry => bySlot.ContainsKey(entry.Value))
            .Select(entry => BuildType(DisplayText.GearSlot(entry.Value), bySlot[entry.Value]))
            .ToList();
    }

    private static IReadOnlyList<SummaryType> BuildWeaponTypes(IEnumerable<Item> items)
    {
        var byType = items
            .Where(item => item.Category == ItemCategory.Weapon && item.WeaponType is not null)
            .GroupBy(item => item.WeaponType!.Value)
            .ToDictionary(group => group.Key, group => group.ToList());

        return WeaponTypeVocabulary.All
            .Where(entry => byType.ContainsKey(entry.Value))
            .Select(entry => BuildType(DisplayText.WeaponType(entry.Value), byType[entry.Value]))
            .ToList();
    }

    private static SummaryType BuildType(string label, IReadOnlyList<Item> items)
    {
        var collected = items.Count(item => item.CollectedUtc.HasValue);
        var percentage = (int)Math.Round(100.0 * collected / items.Count);
        return new SummaryType(label, collected, items.Count, percentage);
    }
}
