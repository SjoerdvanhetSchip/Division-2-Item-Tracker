using Division_2_Item_Tracker.Models;
using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Tests;

public sealed class ItemUrlBuilderTests
{
    [Theory]
    [InlineData(ItemCategory.Gear, "exotic-gear.php")]
    [InlineData(ItemCategory.Weapon, "exotic-gear.php")]
    [InlineData(ItemCategory.Other, "exotic-gear.php")]
    public void Build_Exotic_AlwaysUsesTheExoticGearPage(ItemCategory category, string expectedPage)
    {
        string url = ItemUrlBuilder.Build(ItemRarity.Exotic, category, "St. Elmo's Engine");

        Assert.Equal($"https://prototrack.gg/{expectedPage}#item=st-elmo-s-engine", url);
    }

    [Theory]
    [InlineData(ItemCategory.Gear, "named-gear.php")]
    [InlineData(ItemCategory.Weapon, "named-weapons.php")]
    [InlineData(ItemCategory.Other, "named-weapons.php")]
    public void Build_Named_SelectsThePageForTheCategory(ItemCategory category, string expectedPage)
    {
        string url = ItemUrlBuilder.Build(ItemRarity.Named, category, "Named Item");

        Assert.Equal($"https://prototrack.gg/{expectedPage}#item=named-item", url);
    }

    [Theory]
    [InlineData("St. Elmo's Engine", "st-elmo-s-engine")]
    [InlineData("  --The   'Nemesis'!!  ", "the-nemesis")]
    [InlineData("AC-12 AUG", "ac-12-aug")]
    [InlineData("Café Éclair", "caf-clair")]
    [InlineData("B ig", "b-ig")]
    public void Build_NameWithSeparators_GroupsAlphanumericsIntoAHyphenatedSlug(string name, string expectedSlug)
    {
        string url = ItemUrlBuilder.Build(ItemRarity.Exotic, ItemCategory.Weapon, name);

        Assert.Equal($"https://prototrack.gg/exotic-gear.php#item={expectedSlug}", url);
    }
}
