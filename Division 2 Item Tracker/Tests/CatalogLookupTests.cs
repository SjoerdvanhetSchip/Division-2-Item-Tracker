using Division_2_Item_Tracker.Models;

namespace Division_2_Item_Tracker.Tests;

public sealed class CatalogLookupTests
{
    [Fact]
    public void EveryRarityValue_HasALookupKey()
    {
        foreach (ItemRarity value in Enum.GetValues<ItemRarity>())
        {
            Assert.NotEqual(Guid.Empty, CatalogLookup.RarityId(value));
            Assert.Equal(value, CatalogLookup.ParseRarity(value.ToString()));
            Assert.Equal(value, CatalogLookup.ParseRarity(CatalogLookup.RarityId(value)));
        }
    }

    [Fact]
    public void EveryCategoryValue_HasALookupKey()
    {
        foreach (ItemCategory value in Enum.GetValues<ItemCategory>())
        {
            Assert.NotEqual(Guid.Empty, CatalogLookup.CategoryId(value));
            Assert.Equal(value, CatalogLookup.ParseCategory(value.ToString()));
            Assert.Equal(value, CatalogLookup.ParseCategory(CatalogLookup.CategoryId(value)));
        }
    }

    [Fact]
    public void EveryGearSlotValue_HasALookupKey()
    {
        foreach (GearSlot value in Enum.GetValues<GearSlot>())
        {
            Assert.NotEqual(Guid.Empty, CatalogLookup.GearSlotId(value));
            Assert.Equal(value, CatalogLookup.ParseGearSlot(value.ToString()));
            Assert.Equal(value, CatalogLookup.ParseGearSlot(CatalogLookup.GearSlotId(value)));
        }
    }

    [Fact]
    public void EveryWeaponTypeValue_HasALookupKey()
    {
        foreach (WeaponType value in Enum.GetValues<WeaponType>())
        {
            Assert.NotEqual(Guid.Empty, CatalogLookup.WeaponTypeId(value));
            Assert.Equal(value, CatalogLookup.ParseWeaponType(value.ToString()));
            Assert.Equal(value, CatalogLookup.ParseWeaponType(CatalogLookup.WeaponTypeId(value)));
        }
    }

    [Fact]
    public void LookupKeys_AreUniqueAndMatchTheEnumNames()
    {
        Assert.Equal(
            Enum.GetNames<ItemRarity>(),
            CatalogLookup.Rarities.Select(entry => entry.Key));
        Assert.Equal(
            Enum.GetNames<ItemCategory>(),
            CatalogLookup.Categories.Select(entry => entry.Key));
        Assert.Equal(
            Enum.GetNames<GearSlot>(),
            CatalogLookup.GearSlots.Select(entry => entry.Key));
        Assert.Equal(
            Enum.GetNames<WeaponType>(),
            CatalogLookup.WeaponTypes.Select(entry => entry.Key));
    }

    [Fact]
    public void LookupSortOrders_FollowTheVocabularyOrder()
    {
        Assert.Equal([0, 1], CatalogLookup.Rarities.Select(entry => entry.SortOrder));
        Assert.Equal([0, 1, 2], CatalogLookup.Categories.Select(entry => entry.SortOrder));
        Assert.Equal(
            GearSlotVocabulary.All.Select(entry => GearSlotVocabulary.Rank(entry.Value)),
            CatalogLookup.GearSlots.Select(entry => entry.SortOrder));
        Assert.Equal(
            WeaponTypeVocabulary.All.Select(entry => WeaponTypeVocabulary.Rank(entry.Value)),
            CatalogLookup.WeaponTypes.Select(entry => entry.SortOrder));
    }

    [Fact]
    public void LookupIds_AreUniqueAcrossEveryTable()
    {
        List<Guid> ids =
        [
            .. CatalogLookup.Rarities.Select(entry => entry.Id),
            .. CatalogLookup.Categories.Select(entry => entry.Id),
            .. CatalogLookup.GearSlots.Select(entry => entry.Id),
            .. CatalogLookup.WeaponTypes.Select(entry => entry.Id),
            CatalogSyncState.SingletonId
        ];

        Assert.Equal(ids.Count, ids.Distinct().Count());
    }

    [Fact]
    public void UnknownKey_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => CatalogLookup.ParseRarity("Mythic"));
    }
}
