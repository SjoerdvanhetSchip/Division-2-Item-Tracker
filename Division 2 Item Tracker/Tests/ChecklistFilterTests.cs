using Division_2_Item_Tracker.Models;
using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Tests;

public sealed class ChecklistFilterTests
{
    [Fact]
    public void GetTypeOptions_NoCategory_ReturnsGearSlotsBeforeWeaponTypes()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest),
            BuildItem(2, ItemCategory.Gear, gearSlot: GearSlot.Mask),
            BuildItem(3, ItemCategory.Weapon, weaponType: WeaponType.AssaultRifle),
            BuildItem(4, ItemCategory.Weapon, weaponType: WeaponType.SubmachineGun)
        };

        IReadOnlyList<ItemTypeOption> options = ChecklistFilter.GetTypeOptions(items, category: null);

        Assert.Equal(["Mask", "Chest", "Assault Rifle", "SMG"], options.Select(option => option.Label));
    }

    [Fact]
    public void GetTypeOptions_Gear_ReturnsOnlyOccurringGearSlots()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest),
            BuildItem(2, ItemCategory.Gear, gearSlot: GearSlot.Mask),
            BuildItem(3, ItemCategory.Weapon, weaponType: WeaponType.AssaultRifle)
        };

        IReadOnlyList<ItemTypeOption> options = ChecklistFilter.GetTypeOptions(items, ItemCategory.Gear);

        Assert.Equal(["Mask", "Chest"], options.Select(option => option.Label));
    }

    [Fact]
    public void GetTypeOptions_Weapons_ReturnsOnlyOccurringWeaponTypes()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest),
            BuildItem(2, ItemCategory.Weapon, weaponType: WeaponType.AssaultRifle),
            BuildItem(3, ItemCategory.Weapon, weaponType: WeaponType.SubmachineGun)
        };

        IReadOnlyList<ItemTypeOption> options = ChecklistFilter.GetTypeOptions(items, ItemCategory.Weapon);

        Assert.Equal(["Assault Rifle", "SMG"], options.Select(option => option.Label));
    }

    [Fact]
    public void GetTypeOptions_AllWeaponTypes_ReturnsTheCanonicalSequence()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Weapon, weaponType: WeaponType.Pistol),
            BuildItem(2, ItemCategory.Weapon, weaponType: WeaponType.Rifle),
            BuildItem(3, ItemCategory.Weapon, weaponType: WeaponType.MarksmanRifle),
            BuildItem(4, ItemCategory.Weapon, weaponType: WeaponType.Shotgun),
            BuildItem(5, ItemCategory.Weapon, weaponType: WeaponType.SubmachineGun),
            BuildItem(6, ItemCategory.Weapon, weaponType: WeaponType.AssaultRifle),
            BuildItem(7, ItemCategory.Weapon, weaponType: WeaponType.LightMachineGun)
        };

        IReadOnlyList<ItemTypeOption> options = ChecklistFilter.GetTypeOptions(items, ItemCategory.Weapon);

        Assert.Equal(
            ["LMG", "Assault Rifle", "SMG", "Shotgun", "Marksman Rifle", "Rifle", "Pistol"],
            options.Select(option => option.Label));
    }

    [Fact]
    public void GetTypeOptions_Other_ReturnsNoOptions()
    {
        Item[] items = new[] { BuildItem(1, ItemCategory.Other, slot: "Crossbow") };

        IReadOnlyList<ItemTypeOption> options = ChecklistFilter.GetTypeOptions(items, ItemCategory.Other);

        Assert.Empty(options);
    }

    [Fact]
    public void GetTypeOptions_UnknownType_IsNotOffered()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest),
            BuildItem(2, ItemCategory.Gear, slot: "Crossbow")
        };

        IReadOnlyList<ItemTypeOption> options = ChecklistFilter.GetTypeOptions(items, ItemCategory.Gear);

        ItemTypeOption option = Assert.Single(options);
        Assert.Equal(GearSlot.Chest, option.GearSlot);
    }

    [Fact]
    public void NormalizeType_GearSlotAfterSwitchingToWeapons_IsCleared()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest),
            BuildItem(2, ItemCategory.Weapon, weaponType: WeaponType.Rifle)
        };
        ItemTypeOption chest = new ItemTypeOption(ItemCategory.Gear, "Chest", GearSlot.Chest, null);

        ItemTypeOption? normalized = ChecklistFilter.NormalizeType(chest, items, ItemCategory.Weapon);

        Assert.Null(normalized);
    }

    [Fact]
    public void NormalizeType_TypeStillOccursInCategory_IsKept()
    {
        Item[] items = new[] { BuildItem(1, ItemCategory.Weapon, weaponType: WeaponType.Rifle) };
        ItemTypeOption rifle = new ItemTypeOption(ItemCategory.Weapon, "Rifle", null, WeaponType.Rifle);

        ItemTypeOption? normalized = ChecklistFilter.NormalizeType(rifle, items, ItemCategory.Weapon);

        Assert.Equal(rifle, normalized);
    }

    [Fact]
    public void NormalizeType_OtherCategory_ClearsTheType()
    {
        Item[] items = new[] { BuildItem(1, ItemCategory.Other, slot: "Crossbow") };
        ItemTypeOption chest = new ItemTypeOption(ItemCategory.Gear, "Chest", GearSlot.Chest, null);

        ItemTypeOption? normalized = ChecklistFilter.NormalizeType(chest, items, ItemCategory.Other);

        Assert.Null(normalized);
    }

    [Fact]
    public void Apply_RarityCategoryAndType_ShowsOnlyItemsMatchingAll()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest, rarity: ItemRarity.Exotic, name: "Exotic chest"),
            BuildItem(2, ItemCategory.Gear, gearSlot: GearSlot.Chest, rarity: ItemRarity.Named, name: "Named chest"),
            BuildItem(3, ItemCategory.Gear, gearSlot: GearSlot.Mask, rarity: ItemRarity.Exotic, name: "Exotic mask"),
            BuildItem(4, ItemCategory.Weapon, weaponType: WeaponType.Rifle, rarity: ItemRarity.Exotic, name: "Exotic rifle")
        };
        ItemFilters filters = new ItemFilters(
            Rarity: ItemRarity.Exotic,
            Category: ItemCategory.Gear,
            Type: new ItemTypeOption(ItemCategory.Gear, "Chest", GearSlot.Chest, null));

        IReadOnlyList<Item> result = ChecklistFilter.Apply(items, filters);

        Assert.Equal(["Exotic chest"], result.Select(item => item.Name));
    }

    [Fact]
    public void Apply_Search_MatchesKnownAndUnknownSlotText()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest, slot: "Chest", name: "Known"),
            BuildItem(2, ItemCategory.Gear, slot: "Crossbow", name: "Unknown"),
            BuildItem(3, ItemCategory.Weapon, weaponType: WeaponType.Rifle, name: "Rifle")
        };

        IReadOnlyList<Item> known = ChecklistFilter.Apply(items, new ItemFilters(Search: "ches"));
        IReadOnlyList<Item> unknown = ChecklistFilter.Apply(items, new ItemFilters(Search: "cross"));

        Assert.Equal(["Known"], known.Select(item => item.Name));
        Assert.Equal(["Unknown"], unknown.Select(item => item.Name));
    }

    [Fact]
    public void Apply_Search_MatchesAcquisitionText()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, name: "Chest", acquisition: "Camp White Oak · Black Tusk boss"),
            BuildItem(2, ItemCategory.Weapon, name: "Rifle", acquisition: "Exotic Caches")
        };

        IReadOnlyList<Item> result = ChecklistFilter.Apply(items, new ItemFilters(Search: "White Oak"));

        Assert.Equal(["Chest"], result.Select(item => item.Name));
    }

    [Fact]
    public void Apply_Search_MatchesAcquisitionTextIgnoringCase()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, name: "Gloves", acquisition: "The Summit · Rogue agent"),
            BuildItem(2, ItemCategory.Gear, name: "Mask", acquisition: "Exotic Caches")
        };

        IReadOnlyList<Item> result = ChecklistFilter.Apply(items, new ItemFilters(Search: "the summit"));

        Assert.Equal(["Gloves"], result.Select(item => item.Name));
    }

    [Fact]
    public void Apply_HideCollectedAndType_ShowsOnlyUncollectedMatchingItems()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest, name: "Collected chest", collectedUtc: DateTime.UtcNow),
            BuildItem(2, ItemCategory.Gear, gearSlot: GearSlot.Chest, name: "Missing chest"),
            BuildItem(3, ItemCategory.Gear, gearSlot: GearSlot.Mask, name: "Missing mask")
        };
        ItemFilters filters = new ItemFilters(
            Category: ItemCategory.Gear,
            Type: new ItemTypeOption(ItemCategory.Gear, "Chest", GearSlot.Chest, null),
            HideCollected: true);

        IReadOnlyList<Item> result = ChecklistFilter.Apply(items, filters);

        Assert.Equal(["Missing chest"], result.Select(item => item.Name));
    }

    [Fact]
    public void IsSearchSpecific_ThreeCharacters_ReturnsFalse()
    {
        Assert.False(ChecklistFilter.IsSearchSpecific("  abc  "));
    }

    [Fact]
    public void IsSearchSpecific_FourCharactersAfterTrimming_ReturnsTrue()
    {
        Assert.True(ChecklistFilter.IsSearchSpecific("  abcd  "));
    }

    [Fact]
    public void ShouldRevealCollected_LongSearchHidingCollectedMatches_ReturnsTrue()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Weapon, weaponType: WeaponType.Rifle, name: "Eagle Bearer", collectedUtc: DateTime.UtcNow),
            BuildItem(2, ItemCategory.Weapon, weaponType: WeaponType.Rifle, name: "Dodge City")
        };

        bool result = ChecklistFilter.ShouldRevealCollected(
            items,
            new ItemFilters(HideCollected: true, Search: " eagle "));

        Assert.True(result);
    }

    [Fact]
    public void ShouldRevealCollected_ShortSearch_ReturnsFalse()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Weapon, weaponType: WeaponType.Rifle, name: "Eagle Bearer", collectedUtc: DateTime.UtcNow),
            BuildItem(2, ItemCategory.Weapon, weaponType: WeaponType.Rifle, name: "Dodge City")
        };

        bool result = ChecklistFilter.ShouldRevealCollected(
            items,
            new ItemFilters(HideCollected: true, Search: "eag"));

        Assert.False(result);
    }

    [Fact]
    public void ShouldRevealCollected_MatchesNothingEitherWay_ReturnsFalse()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Weapon, weaponType: WeaponType.Rifle, name: "Eagle Bearer", collectedUtc: DateTime.UtcNow)
        };

        bool result = ChecklistFilter.ShouldRevealCollected(
            items,
            new ItemFilters(HideCollected: true, Search: "zzzz"));

        Assert.False(result);
    }

    [Fact]
    public void ShouldRevealCollected_AnotherFilterExcludesTheMatches_ReturnsFalse()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest, name: "Eagle Chest", collectedUtc: DateTime.UtcNow)
        };

        bool result = ChecklistFilter.ShouldRevealCollected(
            items,
            new ItemFilters(
                Category: ItemCategory.Weapon,
                HideCollected: true,
                Search: "eagle"));

        Assert.False(result);
    }

    [Fact]
    public void ShouldRevealCollected_HideCollectedAlreadyOff_ReturnsFalse()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Weapon, weaponType: WeaponType.Rifle, name: "Eagle Bearer", collectedUtc: DateTime.UtcNow)
        };

        bool result = ChecklistFilter.ShouldRevealCollected(
            items,
            new ItemFilters(HideCollected: false, Search: "eagle"));

        Assert.False(result);
    }

    [Fact]
    public void Apply_SingleHiddenSource_HidesOnlyItemsAcquiredSolelyFromIt()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, name: "Exotic caches only", acquisition: "Exotic Caches"),
            BuildItem(2, ItemCategory.Gear, name: "Caches and raid", acquisition: "Exotic Caches · Raid"),
            BuildItem(3, ItemCategory.Gear, name: "Raid only", acquisition: "Raid")
        };

        IReadOnlyList<Item> result = ChecklistFilter.Apply(items, new ItemFilters(HiddenSources: ["exotic caches"]));

        Assert.Equal(["Caches and raid", "Raid only"], result.Select(item => item.Name));
    }

    [Fact]
    public void Apply_MultipleHiddenSources_HidesItemsWhoseEverySourceIsHidden()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, name: "Caches and raid", acquisition: "Exotic Caches · Raid"),
            BuildItem(2, ItemCategory.Gear, name: "Caches and summit", acquisition: "Exotic Caches · The Summit"),
            BuildItem(3, ItemCategory.Gear, name: "Summit only", acquisition: "The Summit")
        };
        string[] hiddenSources = ["Exotic Caches", "Raid"];

        IReadOnlyList<Item> result = ChecklistFilter.Apply(items, new ItemFilters(HiddenSources: hiddenSources));

        Assert.Equal(["Caches and summit", "Summit only"], result.Select(item => item.Name));
    }

    [Fact]
    public void Apply_EmptyAcquisition_KeepsTheItemEvenWhenSourcesAreHidden()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, name: "Custom item", acquisition: ""),
            BuildItem(2, ItemCategory.Gear, name: "Hidden source", acquisition: "Exotic Caches")
        };

        IReadOnlyList<Item> result = ChecklistFilter.Apply(
            items,
            new ItemFilters(HiddenSources: ["Exotic Caches"]));

        Item item = Assert.Single(result);
        Assert.Equal("Custom item", item.Name);
    }

    private static Item BuildItem(
        int id,
        ItemCategory category,
        GearSlot? gearSlot = null,
        WeaponType? weaponType = null,
        string slot = "",
        ItemRarity rarity = ItemRarity.Exotic,
        bool isActive = true,
        DateTime? collectedUtc = null,
        string name = "Item",
        string acquisition = "") =>
        TestItem.Create(
            sourceId: $"item-{id}",
            name: name,
            rarity: rarity,
            category: category,
            slot: slot,
            gearSlot: gearSlot,
            weaponType: weaponType,
            acquisition: acquisition,
            isActive: isActive,
            collectedUtc: collectedUtc);
}
