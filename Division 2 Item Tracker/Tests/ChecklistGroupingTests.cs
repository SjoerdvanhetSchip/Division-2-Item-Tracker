using Division_2_Item_Tracker.Models;
using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Tests;

public sealed class ChecklistGroupingTests
{
    [Fact]
    public void Group_GearItems_OrdersGroupsByCanonicalSlot()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Kneepads),
            BuildItem(2, ItemCategory.Gear, gearSlot: GearSlot.Mask),
            BuildItem(3, ItemCategory.Gear, gearSlot: GearSlot.Backpack)
        };

        IReadOnlyList<ChecklistGroup> groups = ChecklistGrouping.Group(items);

        Assert.Equal(
            ["Gear · Mask", "Gear · Backpack", "Gear · Kneepads"],
            groups.Select(group => group.Label));
    }

    [Fact]
    public void Group_WeaponItems_OrdersGroupsByCanonicalType()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Weapon, weaponType: WeaponType.Rifle),
            BuildItem(2, ItemCategory.Weapon, weaponType: WeaponType.LightMachineGun),
            BuildItem(3, ItemCategory.Weapon, weaponType: WeaponType.MarksmanRifle)
        };

        IReadOnlyList<ChecklistGroup> groups = ChecklistGrouping.Group(items);

        Assert.Equal(
            ["Weapons · LMG", "Weapons · Marksman Rifle", "Weapons · Rifle"],
            groups.Select(group => group.Label));
    }

    [Fact]
    public void Group_MixedCategories_KeepsGearThenWeaponsThenOther()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Other, slot: "Crossbow"),
            BuildItem(2, ItemCategory.Weapon, weaponType: WeaponType.Rifle),
            BuildItem(3, ItemCategory.Gear, gearSlot: GearSlot.Mask)
        };

        IReadOnlyList<ChecklistGroup> groups = ChecklistGrouping.Group(items);

        Assert.Equal(
            ["Gear · Mask", "Weapons · Rifle", "Other · Crossbow"],
            groups.Select(group => group.Label));
    }

    [Fact]
    public void Group_UnknownType_FollowsRecognizedTypesInCategory()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, slot: "Crossbow"),
            BuildItem(2, ItemCategory.Gear, gearSlot: GearSlot.Chest),
            BuildItem(3, ItemCategory.Gear, gearSlot: GearSlot.Mask)
        };

        IReadOnlyList<ChecklistGroup> groups = ChecklistGrouping.Group(items);

        Assert.Equal(
            ["Gear · Mask", "Gear · Chest", "Gear · Crossbow"],
            groups.Select(group => group.Label));
    }

    [Fact]
    public void Group_UnknownTypes_OrdersRawTextCaseInsensitively()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Other, slot: "zodiac"),
            BuildItem(2, ItemCategory.Other, slot: "Alpha")
        };

        IReadOnlyList<ChecklistGroup> groups = ChecklistGrouping.Group(items);

        Assert.Equal(
            ["Other · Alpha", "Other · zodiac"],
            groups.Select(group => group.Label));
    }

    [Fact]
    public void Group_EmptySlotText_IsLabelledOther()
    {
        Item[] items = new[] { BuildItem(1, ItemCategory.Other) };

        IReadOnlyList<ChecklistGroup> groups = ChecklistGrouping.Group(items);

        ChecklistGroup group = Assert.Single(groups);
        Assert.Equal("Other · Other", group.Label);
    }

    [Fact]
    public void Group_RecognizedItemsWithDifferentRawCasing_StayInOneGroup()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest, slot: "chest"),
            BuildItem(2, ItemCategory.Gear, gearSlot: GearSlot.Chest, slot: "Chest")
        };

        IReadOnlyList<ChecklistGroup> groups = ChecklistGrouping.Group(items);

        ChecklistGroup group = Assert.Single(groups);
        Assert.Equal("Gear · Chest", group.Label);
        Assert.Equal(2, group.Items.Count);
    }

    [Fact]
    public void Group_ItemsInAGroup_KeepTheirInputOrder()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Mask, name: "Beta"),
            BuildItem(2, ItemCategory.Gear, gearSlot: GearSlot.Mask, name: "Alpha")
        };

        IReadOnlyList<ChecklistGroup> groups = ChecklistGrouping.Group(items);

        ChecklistGroup group = Assert.Single(groups);
        Assert.Equal(["Beta", "Alpha"], group.Items.Select(item => item.Name));
    }

    private static Item BuildItem(
        int id,
        ItemCategory category,
        GearSlot? gearSlot = null,
        WeaponType? weaponType = null,
        string slot = "",
        string name = "Item") => new()
    {
        Id = id,
        SourceId = $"item-{id}",
        Name = name,
        Rarity = ItemRarity.Exotic,
        Category = category,
        Slot = slot,
        GearSlot = gearSlot,
        WeaponType = weaponType,
        IsActive = true,
        FirstSeenUtc = DateTime.UtcNow,
        LastSyncedUtc = DateTime.UtcNow
    };
}
