using Division_2_Item_Tracker.Models;
using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Tests;

public sealed class ChecklistFilterTests
{
    [Fact]
    public void GetTypeOptions_NoCategory_ReturnsGearSlotsBeforeWeaponTypes()
    {
        var items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest),
            BuildItem(2, ItemCategory.Gear, gearSlot: GearSlot.Mask),
            BuildItem(3, ItemCategory.Weapon, weaponType: WeaponType.AssaultRifle),
            BuildItem(4, ItemCategory.Weapon, weaponType: WeaponType.SubmachineGun)
        };

        var options = ChecklistFilter.GetTypeOptions(items, category: null);

        Assert.Equal(["Mask", "Chest", "Assault Rifle", "SMG"], options.Select(option => option.Label));
    }

    [Fact]
    public void GetTypeOptions_Gear_ReturnsOnlyOccurringGearSlots()
    {
        var items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest),
            BuildItem(2, ItemCategory.Gear, gearSlot: GearSlot.Mask),
            BuildItem(3, ItemCategory.Weapon, weaponType: WeaponType.AssaultRifle)
        };

        var options = ChecklistFilter.GetTypeOptions(items, ItemCategory.Gear);

        Assert.Equal(["Mask", "Chest"], options.Select(option => option.Label));
    }

    [Fact]
    public void GetTypeOptions_Weapons_ReturnsOnlyOccurringWeaponTypes()
    {
        var items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest),
            BuildItem(2, ItemCategory.Weapon, weaponType: WeaponType.AssaultRifle),
            BuildItem(3, ItemCategory.Weapon, weaponType: WeaponType.SubmachineGun)
        };

        var options = ChecklistFilter.GetTypeOptions(items, ItemCategory.Weapon);

        Assert.Equal(["Assault Rifle", "SMG"], options.Select(option => option.Label));
    }

    [Fact]
    public void GetTypeOptions_AllWeaponTypes_ReturnsTheCanonicalSequence()
    {
        var items = new[]
        {
            BuildItem(1, ItemCategory.Weapon, weaponType: WeaponType.Pistol),
            BuildItem(2, ItemCategory.Weapon, weaponType: WeaponType.Rifle),
            BuildItem(3, ItemCategory.Weapon, weaponType: WeaponType.MarksmanRifle),
            BuildItem(4, ItemCategory.Weapon, weaponType: WeaponType.Shotgun),
            BuildItem(5, ItemCategory.Weapon, weaponType: WeaponType.SubmachineGun),
            BuildItem(6, ItemCategory.Weapon, weaponType: WeaponType.AssaultRifle),
            BuildItem(7, ItemCategory.Weapon, weaponType: WeaponType.LightMachineGun)
        };

        var options = ChecklistFilter.GetTypeOptions(items, ItemCategory.Weapon);

        Assert.Equal(
            ["LMG", "Assault Rifle", "SMG", "Shotgun", "Marksman Rifle", "Rifle", "Pistol"],
            options.Select(option => option.Label));
    }

    [Fact]
    public void GetTypeOptions_Other_ReturnsNoOptions()
    {
        var items = new[] { BuildItem(1, ItemCategory.Other, slot: "Crossbow") };

        var options = ChecklistFilter.GetTypeOptions(items, ItemCategory.Other);

        Assert.Empty(options);
    }

    [Fact]
    public void GetTypeOptions_UnknownType_IsNotOffered()
    {
        var items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest),
            BuildItem(2, ItemCategory.Gear, slot: "Crossbow")
        };

        var options = ChecklistFilter.GetTypeOptions(items, ItemCategory.Gear);

        var option = Assert.Single(options);
        Assert.Equal(GearSlot.Chest, option.GearSlot);
    }

    [Fact]
    public void NormalizeType_GearSlotAfterSwitchingToWeapons_IsCleared()
    {
        var items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest),
            BuildItem(2, ItemCategory.Weapon, weaponType: WeaponType.Rifle)
        };
        var chest = new ItemTypeOption(ItemCategory.Gear, "Chest", GearSlot.Chest, null);

        var normalized = ChecklistFilter.NormalizeType(chest, items, ItemCategory.Weapon);

        Assert.Null(normalized);
    }

    [Fact]
    public void NormalizeType_TypeStillOccursInCategory_IsKept()
    {
        var items = new[] { BuildItem(1, ItemCategory.Weapon, weaponType: WeaponType.Rifle) };
        var rifle = new ItemTypeOption(ItemCategory.Weapon, "Rifle", null, WeaponType.Rifle);

        var normalized = ChecklistFilter.NormalizeType(rifle, items, ItemCategory.Weapon);

        Assert.Equal(rifle, normalized);
    }

    [Fact]
    public void NormalizeType_OtherCategory_ClearsTheType()
    {
        var items = new[] { BuildItem(1, ItemCategory.Other, slot: "Crossbow") };
        var chest = new ItemTypeOption(ItemCategory.Gear, "Chest", GearSlot.Chest, null);

        var normalized = ChecklistFilter.NormalizeType(chest, items, ItemCategory.Other);

        Assert.Null(normalized);
    }

    [Fact]
    public void Apply_RarityCategoryAndType_ShowsOnlyItemsMatchingAll()
    {
        var items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest, rarity: ItemRarity.Exotic, name: "Exotic chest"),
            BuildItem(2, ItemCategory.Gear, gearSlot: GearSlot.Chest, rarity: ItemRarity.Named, name: "Named chest"),
            BuildItem(3, ItemCategory.Gear, gearSlot: GearSlot.Mask, rarity: ItemRarity.Exotic, name: "Exotic mask"),
            BuildItem(4, ItemCategory.Weapon, weaponType: WeaponType.Rifle, rarity: ItemRarity.Exotic, name: "Exotic rifle")
        };
        var filters = new ItemFilters(
            Rarity: ItemRarity.Exotic,
            Category: ItemCategory.Gear,
            Type: new ItemTypeOption(ItemCategory.Gear, "Chest", GearSlot.Chest, null));

        var result = ChecklistFilter.Apply(items, filters);

        Assert.Equal(["Exotic chest"], result.Select(item => item.Name));
    }

    [Fact]
    public void Apply_Search_MatchesKnownAndUnknownSlotText()
    {
        var items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest, slot: "Chest", name: "Known"),
            BuildItem(2, ItemCategory.Gear, slot: "Crossbow", name: "Unknown"),
            BuildItem(3, ItemCategory.Weapon, weaponType: WeaponType.Rifle, name: "Rifle")
        };

        var known = ChecklistFilter.Apply(items, new ItemFilters(Search: "ches"));
        var unknown = ChecklistFilter.Apply(items, new ItemFilters(Search: "cross"));

        Assert.Equal(["Known"], known.Select(item => item.Name));
        Assert.Equal(["Unknown"], unknown.Select(item => item.Name));
    }

    [Fact]
    public void Apply_Search_MatchesAcquisitionText()
    {
        var items = new[]
        {
            BuildItem(1, ItemCategory.Gear, name: "Chest", acquisition: "Camp White Oak · Black Tusk boss"),
            BuildItem(2, ItemCategory.Weapon, name: "Rifle", acquisition: "Exotic Caches")
        };

        var result = ChecklistFilter.Apply(items, new ItemFilters(Search: "White Oak"));

        Assert.Equal(["Chest"], result.Select(item => item.Name));
    }

    [Fact]
    public void Apply_Search_MatchesAcquisitionTextIgnoringCase()
    {
        var items = new[]
        {
            BuildItem(1, ItemCategory.Gear, name: "Gloves", acquisition: "The Summit · Rogue agent"),
            BuildItem(2, ItemCategory.Gear, name: "Mask", acquisition: "Exotic Caches")
        };

        var result = ChecklistFilter.Apply(items, new ItemFilters(Search: "the summit"));

        Assert.Equal(["Gloves"], result.Select(item => item.Name));
    }

    [Fact]
    public void Apply_HideCollectedAndType_ShowsOnlyUncollectedMatchingItems()
    {
        var items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest, name: "Collected chest", collectedUtc: DateTime.UtcNow),
            BuildItem(2, ItemCategory.Gear, gearSlot: GearSlot.Chest, name: "Missing chest"),
            BuildItem(3, ItemCategory.Gear, gearSlot: GearSlot.Mask, name: "Missing mask")
        };
        var filters = new ItemFilters(
            Category: ItemCategory.Gear,
            Type: new ItemTypeOption(ItemCategory.Gear, "Chest", GearSlot.Chest, null),
            HideCollected: true);

        var result = ChecklistFilter.Apply(items, filters);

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
        var items = new[]
        {
            BuildItem(1, ItemCategory.Weapon, weaponType: WeaponType.Rifle, name: "Eagle Bearer", collectedUtc: DateTime.UtcNow),
            BuildItem(2, ItemCategory.Weapon, weaponType: WeaponType.Rifle, name: "Dodge City")
        };

        var result = ChecklistFilter.ShouldRevealCollected(
            items,
            new ItemFilters(HideCollected: true, Search: " eagle "));

        Assert.True(result);
    }

    [Fact]
    public void ShouldRevealCollected_ShortSearch_ReturnsFalse()
    {
        var items = new[]
        {
            BuildItem(1, ItemCategory.Weapon, weaponType: WeaponType.Rifle, name: "Eagle Bearer", collectedUtc: DateTime.UtcNow),
            BuildItem(2, ItemCategory.Weapon, weaponType: WeaponType.Rifle, name: "Dodge City")
        };

        var result = ChecklistFilter.ShouldRevealCollected(
            items,
            new ItemFilters(HideCollected: true, Search: "eag"));

        Assert.False(result);
    }

    [Fact]
    public void ShouldRevealCollected_MatchesNothingEitherWay_ReturnsFalse()
    {
        var items = new[]
        {
            BuildItem(1, ItemCategory.Weapon, weaponType: WeaponType.Rifle, name: "Eagle Bearer", collectedUtc: DateTime.UtcNow)
        };

        var result = ChecklistFilter.ShouldRevealCollected(
            items,
            new ItemFilters(HideCollected: true, Search: "zzzz"));

        Assert.False(result);
    }

    [Fact]
    public void ShouldRevealCollected_AnotherFilterExcludesTheMatches_ReturnsFalse()
    {
        var items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest, name: "Eagle Chest", collectedUtc: DateTime.UtcNow)
        };

        var result = ChecklistFilter.ShouldRevealCollected(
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
        var items = new[]
        {
            BuildItem(1, ItemCategory.Weapon, weaponType: WeaponType.Rifle, name: "Eagle Bearer", collectedUtc: DateTime.UtcNow)
        };

        var result = ChecklistFilter.ShouldRevealCollected(
            items,
            new ItemFilters(HideCollected: false, Search: "eagle"));

        Assert.False(result);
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
        string acquisition = "") => new()
    {
        Id = id,
        SourceId = $"item-{id}",
        Name = name,
        Rarity = rarity,
        Category = category,
        Slot = slot,
        GearSlot = gearSlot,
        WeaponType = weaponType,
        Acquisition = acquisition,
        IsActive = isActive,
        CollectedUtc = collectedUtc,
        FirstSeenUtc = DateTime.UtcNow,
        LastSyncedUtc = DateTime.UtcNow
    };
}
