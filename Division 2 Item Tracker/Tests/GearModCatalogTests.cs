using Division_2_Item_Tracker.Models;

namespace Division_2_Item_Tracker.Tests;

public sealed class GearModCatalogTests
{
    [Fact]
    public void All_ContainsSeventeenDefinitions()
    {
        Assert.Equal(17, GearModCatalog.All.Count);
    }

    [Fact]
    public void All_ContainsEveryGroup()
    {
        Assert.Equal(3, GearModCatalog.All.Count(mod => mod.Group == GearModGroup.Offensive));
        Assert.Equal(11, GearModCatalog.All.Count(mod => mod.Group == GearModGroup.Defensive));
        Assert.Equal(3, GearModCatalog.All.Count(mod => mod.Group == GearModGroup.Utility));
    }

    [Fact]
    public void All_KeysAreUnique()
    {
        List<string> keys = GearModCatalog.All.Select(mod => mod.Key).ToList();

        Assert.Equal(keys.Count, keys.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void All_MinimumIsBelowMaximum()
    {
        Assert.All(GearModCatalog.All, mod => Assert.True(mod.Minimum < mod.Maximum, mod.Key));
    }

    [Fact]
    public void All_BoundsAreOnTheUnitStep()
    {
        Assert.All(GearModCatalog.All, mod =>
        {
            Assert.Equal(mod.Minimum, GearModUnitVocabulary.Round(mod.Minimum, mod.Unit));
            Assert.Equal(mod.Maximum, GearModUnitVocabulary.Round(mod.Maximum, mod.Unit));
        });
    }

    [Fact]
    public void All_IsOrderedByGroup()
    {
        List<int> ranks = GearModCatalog.All
            .Select(mod => GearModGroupVocabulary.Rank(mod.Group))
            .ToList();

        Assert.Equal(ranks.Order(), ranks);
    }

    [Fact]
    public void Find_ArmorOnKill_ReturnsTheArmorRange()
    {
        GearModDefinition? mod = GearModCatalog.Find("armor-on-kill");

        Assert.NotNull(mod);
        Assert.Equal(GearModUnit.Armor, mod.Unit);
        Assert.Equal(1500, mod.Minimum);
        Assert.Equal(19000, mod.Maximum);
    }

    [Fact]
    public void Find_UnknownKey_ReturnsNull()
    {
        Assert.Null(GearModCatalog.Find("retired-mod"));
    }
}
