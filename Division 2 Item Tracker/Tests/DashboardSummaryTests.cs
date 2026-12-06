using Division_2_Item_Tracker.Models;
using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Tests;

public sealed class DashboardSummaryTests
{
    [Fact]
    public void Build_WholeCatalog_ReturnsCardsInDisplayOrder()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Other, rarity: ItemRarity.Exotic, slot: "Crossbow"),
            BuildItem(2, ItemCategory.Gear, rarity: ItemRarity.Named, gearSlot: GearSlot.Mask),
            BuildItem(3, ItemCategory.Weapon, rarity: ItemRarity.Named, weaponType: WeaponType.Rifle),
            BuildItem(4, ItemCategory.Gear, rarity: ItemRarity.Exotic, gearSlot: GearSlot.Chest)
        };

        IReadOnlyList<SummaryCard> cards = DashboardSummary.Build(items);

        Assert.Equal(["Exotics", "Named", "Weapons", "Gear", "Other"], cards.Select(card => card.Label));
    }

    [Fact]
    public void Build_NoOtherItems_OmitsTheOtherCard()
    {
        Item[] items = new[] { BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Mask) };

        IReadOnlyList<SummaryCard> cards = DashboardSummary.Build(items);

        Assert.DoesNotContain(cards, card => card.Label == "Other");
    }

    [Fact]
    public void Build_CardCounts_AddCollectedAndTotalPerBanner()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, rarity: ItemRarity.Exotic, gearSlot: GearSlot.Mask, collected: true),
            BuildItem(2, ItemCategory.Weapon, rarity: ItemRarity.Exotic, weaponType: WeaponType.Rifle),
            BuildItem(3, ItemCategory.Gear, rarity: ItemRarity.Named, gearSlot: GearSlot.Chest, collected: true)
        };

        IReadOnlyList<SummaryCard> cards = DashboardSummary.Build(items);

        SummaryCard exotics = cards.Single(card => card.Label == "Exotics");
        Assert.Equal(1, exotics.Collected);
        Assert.Equal(2, exotics.Total);
        Assert.Equal(50, exotics.Percentage);

        SummaryCard named = cards.Single(card => card.Label == "Named");
        Assert.Equal(1, named.Collected);
        Assert.Equal(1, named.Total);
        Assert.Equal(100, named.Percentage);
    }

    [Fact]
    public void Build_CardPercentage_RoundsToTheNearestWholePercent()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, rarity: ItemRarity.Named, gearSlot: GearSlot.Mask, collected: true),
            BuildItem(2, ItemCategory.Gear, rarity: ItemRarity.Named, gearSlot: GearSlot.Chest, collected: true),
            BuildItem(3, ItemCategory.Gear, rarity: ItemRarity.Named, gearSlot: GearSlot.Gloves)
        };

        SummaryCard named = DashboardSummary.Build(items).Single(card => card.Label == "Named");

        Assert.Equal(67, named.Percentage);
    }

    [Fact]
    public void Build_Exotics_ReturnsGearGroupThenWeaponsGroupInCanonicalOrder()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Weapon, rarity: ItemRarity.Exotic, weaponType: WeaponType.Rifle),
            BuildItem(2, ItemCategory.Gear, rarity: ItemRarity.Exotic, gearSlot: GearSlot.Kneepads),
            BuildItem(3, ItemCategory.Gear, rarity: ItemRarity.Exotic, gearSlot: GearSlot.Mask),
            BuildItem(4, ItemCategory.Weapon, rarity: ItemRarity.Exotic, weaponType: WeaponType.LightMachineGun)
        };

        SummaryCard exotics = DashboardSummary.Build(items).Single(card => card.Label == "Exotics");

        Assert.Equal(["Gear", "Weapons"], exotics.Groups.Select(group => group.Label));
        Assert.Equal(["Mask", "Kneepads"], exotics.Groups[0].Types.Select(type => type.Label));
        Assert.Equal(["LMG", "Rifle"], exotics.Groups[1].Types.Select(type => type.Label));
    }

    [Fact]
    public void Build_Named_ReturnsGearGroupThenWeaponsGroupInCanonicalOrder()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Weapon, rarity: ItemRarity.Named, weaponType: WeaponType.Pistol),
            BuildItem(2, ItemCategory.Gear, rarity: ItemRarity.Named, gearSlot: GearSlot.Backpack),
            BuildItem(3, ItemCategory.Weapon, rarity: ItemRarity.Named, weaponType: WeaponType.AssaultRifle),
            BuildItem(4, ItemCategory.Gear, rarity: ItemRarity.Named, gearSlot: GearSlot.Holster)
        };

        SummaryCard named = DashboardSummary.Build(items).Single(card => card.Label == "Named");

        Assert.Equal(["Gear", "Weapons"], named.Groups.Select(group => group.Label));
        Assert.Equal(["Backpack", "Holster"], named.Groups[0].Types.Select(type => type.Label));
        Assert.Equal(["Assault Rifle", "Pistol"], named.Groups[1].Types.Select(type => type.Label));
    }

    [Fact]
    public void Build_ExoticsWithoutWeapons_ReturnsOnlyTheGearGroup()
    {
        Item[] items = new[] { BuildItem(1, ItemCategory.Gear, rarity: ItemRarity.Exotic, gearSlot: GearSlot.Mask) };

        SummaryCard exotics = DashboardSummary.Build(items).Single(card => card.Label == "Exotics");

        SummaryTypeGroup group = Assert.Single(exotics.Groups);
        Assert.Equal("Gear", group.Label);
    }

    [Fact]
    public void Build_Weapons_ReturnsOnlyOccurringWeaponTypes()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Mask),
            BuildItem(2, ItemCategory.Weapon, weaponType: WeaponType.SubmachineGun),
            BuildItem(3, ItemCategory.Weapon, weaponType: WeaponType.LightMachineGun)
        };

        SummaryCard weapons = DashboardSummary.Build(items).Single(card => card.Label == "Weapons");

        SummaryTypeGroup group = Assert.Single(weapons.Groups);
        Assert.Equal("Weapons", group.Label);
        Assert.Equal(["LMG", "SMG"], group.Types.Select(type => type.Label));
    }

    [Fact]
    public void Build_Gear_ReturnsOnlyOccurringGearSlots()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Weapon, weaponType: WeaponType.Rifle),
            BuildItem(2, ItemCategory.Gear, gearSlot: GearSlot.Gloves),
            BuildItem(3, ItemCategory.Gear, gearSlot: GearSlot.Mask)
        };

        SummaryCard gear = DashboardSummary.Build(items).Single(card => card.Label == "Gear");

        SummaryTypeGroup group = Assert.Single(gear.Groups);
        Assert.Equal("Gear", group.Label);
        Assert.Equal(["Mask", "Gloves"], group.Types.Select(type => type.Label));
    }

    [Fact]
    public void Build_TypePercentage_IsCollectedOverTheTypeTotal()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Mask, collected: true),
            BuildItem(2, ItemCategory.Gear, gearSlot: GearSlot.Mask, collected: true),
            BuildItem(3, ItemCategory.Gear, gearSlot: GearSlot.Mask),
            BuildItem(4, ItemCategory.Gear, gearSlot: GearSlot.Mask)
        };

        SummaryCard gear = DashboardSummary.Build(items).Single(card => card.Label == "Gear");

        SummaryType type = Assert.Single(gear.Groups.Single().Types);
        Assert.Equal(2, type.Collected);
        Assert.Equal(4, type.Total);
        Assert.Equal(50, type.Percentage);
    }

    [Fact]
    public void Build_TypeWithoutItems_IsOmittedFromTheBreakdown()
    {
        Item[] items = new[] { BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest) };

        SummaryCard gear = DashboardSummary.Build(items).Single(card => card.Label == "Gear");

        Assert.Equal(["Chest"], gear.Groups.Single().Types.Select(type => type.Label));
    }

    [Fact]
    public void Build_UnrecognizedType_CountsTowardTheCardWithoutAnEntry()
    {
        Item[] items = new[]
        {
            BuildItem(1, ItemCategory.Gear, gearSlot: GearSlot.Chest, collected: true),
            BuildItem(2, ItemCategory.Gear, slot: "Crossbow")
        };

        SummaryCard gear = DashboardSummary.Build(items).Single(card => card.Label == "Gear");

        Assert.Equal(2, gear.Total);
        Assert.Equal(1, gear.Collected);
        Assert.Equal(50, gear.Percentage);
        SummaryType type = Assert.Single(gear.Groups.Single().Types);
        Assert.Equal("Chest", type.Label);
        Assert.Equal(1, type.Total);
    }

    [Fact]
    public void Build_OtherCard_HasNoTypeBreakdown()
    {
        Item[] items = new[] { BuildItem(1, ItemCategory.Other, rarity: ItemRarity.Exotic, slot: "Crossbow") };

        SummaryCard other = DashboardSummary.Build(items).Single(card => card.Label == "Other");

        Assert.Empty(other.Groups);
    }

    [Fact]
    public void BuildGearModCard_MixedCompletion_ShowsCompleteCountAndAveragePower()
    {
        GearModState[] mods = new[]
        {
            BuildMod("bleed-resistance", 10.0),
            BuildMod("burn-resistance", 5.0)
        };

        SummaryCard card = DashboardSummary.BuildGearModCard(mods);

        Assert.Equal("Gear mods", card.Label);
        Assert.Equal(1, card.Collected);
        Assert.Equal(2, card.Total);
        Assert.Equal(75, card.Percentage);
        Assert.Equal("average power", card.DetailLabel);
        Assert.Empty(card.Groups);
    }

    [Fact]
    public void BuildGearModCard_PartlyPowered_ShowsNoCompleteMods()
    {
        GearModState[] mods = new[]
        {
            BuildMod("bleed-resistance", 2.5),
            BuildMod("burn-resistance", 5.0)
        };

        SummaryCard card = DashboardSummary.BuildGearModCard(mods);

        Assert.Equal(0, card.Collected);
        Assert.Equal(2, card.Total);
        Assert.Equal(38, card.Percentage);
    }

    [Fact]
    public void BuildGearModCard_EveryModComplete_Shows100()
    {
        GearModState[] mods = new[]
        {
            BuildMod("bleed-resistance", 10.0),
            BuildMod("burn-resistance", 10.0)
        };

        SummaryCard card = DashboardSummary.BuildGearModCard(mods);

        Assert.Equal(2, card.Collected);
        Assert.Equal(2, card.Total);
        Assert.Equal(100, card.Percentage);
    }

    [Fact]
    public void BuildGearModCard_NoMods_ShowsZeroOfZero()
    {
        SummaryCard card = DashboardSummary.BuildGearModCard([]);

        Assert.Equal(0, card.Collected);
        Assert.Equal(0, card.Total);
        Assert.Equal(0, card.Percentage);
        Assert.Equal("average power", card.DetailLabel);
    }

    private static GearModState BuildMod(string key, double value)
    {
        GearModDefinition definition = GearModCatalog.Find(key)
                         ?? throw new InvalidOperationException($"Unknown mod '{key}'.");
        return new GearModState(
            definition,
            1,
            [new GearModCopy { ModKey = key, Value = value }]);
    }

    private static Item BuildItem(
        int id,
        ItemCategory category,
        GearSlot? gearSlot = null,
        WeaponType? weaponType = null,
        string slot = "",
        ItemRarity rarity = ItemRarity.Exotic,
        bool collected = false,
        string name = "Item") => new()
    {
        Id = id,
        SourceId = $"item-{id}",
        Name = name,
        Rarity = rarity,
        Category = category,
        Slot = slot,
        GearSlot = gearSlot,
        WeaponType = weaponType,
        IsActive = true,
        CollectedUtc = collected ? DateTime.UtcNow : null,
        FirstSeenUtc = DateTime.UtcNow,
        LastSyncedUtc = DateTime.UtcNow
    };
}
