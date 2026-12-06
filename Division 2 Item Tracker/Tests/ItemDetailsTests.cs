using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Tests;

public sealed class ItemDetailsTests
{
    [Fact]
    public void SplitAttributes_MultiAttributeSummary_ReturnsEachTrimmedEntry()
    {
        IReadOnlyList<string> attributes = ItemDetails.SplitAttributes(
            "Weapon Damage +15% · Critical Hit Chance +10% · Headshot Damage +20%");

        Assert.Equal(
            ["Weapon Damage +15%", "Critical Hit Chance +10%", "Headshot Damage +20%"],
            attributes);
        Assert.True(ItemDetails.HasAttributes(
            "Weapon Damage +15% · Critical Hit Chance +10% · Headshot Damage +20%"));
    }

    [Fact]
    public void SplitAttributes_EmptySummary_ReturnsNoEntries()
    {
        Assert.Empty(ItemDetails.SplitAttributes(string.Empty));
        Assert.Empty(ItemDetails.SplitAttributes("   "));
        Assert.Empty(ItemDetails.SplitAttributes(null));
        Assert.False(ItemDetails.HasAttributes(string.Empty));
    }

    [Fact]
    public void BuildWikiSearchUrl_NameWithSpacesAndApostrophe_EncodesTheQuery()
    {
        string url = ItemDetails.BuildWikiSearchUrl("Coyote's Mask");

        Assert.Equal(
            "https://thedivision.fandom.com/wiki/Special:Search?query=Coyote%27s%20Mask",
            url);
    }
}
