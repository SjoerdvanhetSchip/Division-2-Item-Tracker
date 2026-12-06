using Division_2_Item_Tracker.Models;
using Division_2_Item_Tracker.Services.ProtoTrack;

namespace Division_2_Item_Tracker.Tests;

public sealed class CatalogPageValidatorTests
{
    private static readonly Uri PageUrl = new("https://prototrack.gg/exotic-gear.php");

    [Fact]
    public void EnsureRecognizable_EmptyPage_ThrowsWithThePageUrl()
    {
        InvalidDataException exception = Assert.Throws<InvalidDataException>(
            () => CatalogPageValidator.EnsureRecognizable([], PageUrl));

        Assert.Contains(PageUrl.ToString(), exception.Message);
    }

    [Fact]
    public void EnsureRecognizable_OnlyOtherEntries_ThrowsWithThePageUrl()
    {
        CatalogEntry[] entries = new[] { BuildEntry("mystery-a", ItemCategory.Other), BuildEntry("mystery-b", ItemCategory.Other) };

        InvalidDataException exception = Assert.Throws<InvalidDataException>(
            () => CatalogPageValidator.EnsureRecognizable(entries, PageUrl));

        Assert.Contains(PageUrl.ToString(), exception.Message);
    }

    [Fact]
    public void EnsureRecognizable_MixedCategories_DoesNotThrow()
    {
        CatalogEntry[] entries = new[] { BuildEntry("mystery-a", ItemCategory.Other), BuildEntry("named-gear-b", ItemCategory.Gear) };

        CatalogPageValidator.EnsureRecognizable(entries, PageUrl);
    }

    private static CatalogEntry BuildEntry(string sourceId, ItemCategory category) => new(
        SourceId: sourceId,
        Name: sourceId,
        Rarity: ItemRarity.Exotic,
        Category: category,
        Slot: "Mask",
        GearSlot: category == ItemCategory.Gear ? GearSlot.Mask : null,
        WeaponType: null,
        BrandOrVariant: string.Empty,
        TalentName: string.Empty,
        TalentDescription: string.Empty,
        Attributes: string.Empty,
        Acquisition: string.Empty,
        SourceUrl: $"https://prototrack.gg/exotic-gear.php?item={sourceId}");
}
