using Division_2_Item_Tracker.Models;

namespace Division_2_Item_Tracker.Tests;

public sealed class GearModUnitVocabularyTests
{
    [Fact]
    public void TryParse_WholePercent_ReturnsTheValue()
    {
        var parsed = GearModUnitVocabulary.TryParse("6", GearModUnit.Percent, out var value);

        Assert.True(parsed);
        Assert.Equal(6.0, value);
    }

    [Fact]
    public void TryParse_OneDecimalPercent_ReturnsTheValue()
    {
        var parsed = GearModUnitVocabulary.TryParse("5.7", GearModUnit.Percent, out var value);

        Assert.True(parsed);
        Assert.Equal(5.7, value);
    }

    [Fact]
    public void TryParse_ArmorPoints_ReturnsWholeArmor()
    {
        var parsed = GearModUnitVocabulary.TryParse("17452", GearModUnit.Armor, out var value);

        Assert.True(parsed);
        Assert.Equal(17452, value);
    }

    [Fact]
    public void TryParse_ArmorWithADecimal_RoundsToWholeArmor()
    {
        var parsed = GearModUnitVocabulary.TryParse("17452.4", GearModUnit.Armor, out var value);

        Assert.True(parsed);
        Assert.Equal(17452, value);
    }

    [Fact]
    public void TryParse_EmptyText_ReturnsFalse()
    {
        var parsed = GearModUnitVocabulary.TryParse(string.Empty, GearModUnit.Percent, out _);

        Assert.False(parsed);
    }

    [Fact]
    public void TryParse_UnreadableText_ReturnsFalse()
    {
        var parsed = GearModUnitVocabulary.TryParse("five point seven", GearModUnit.Percent, out _);

        Assert.False(parsed);
    }

    [Fact]
    public void Suffix_PercentAndArmor_ReturnTheUnitLabels()
    {
        Assert.Equal("%", GearModUnitVocabulary.Suffix(GearModUnit.Percent));
        Assert.Equal("armor", GearModUnitVocabulary.Suffix(GearModUnit.Armor));
    }
}
