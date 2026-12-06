using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Tests;

public sealed class ViewPreferencesTests
{
    [Theory]
    [InlineData("true", true)]
    [InlineData("True", true)]
    [InlineData("false", false)]
    [InlineData("1", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void ParseFlag_StoredValue_ReturnsTrueOnlyForTrue(string? stored, bool expected)
    {
        bool parsed = ViewPreferences.ParseFlag(stored);

        Assert.Equal(expected, parsed);
    }

    [Theory]
    [InlineData(true, "true")]
    [InlineData(false, "false")]
    public void FormatFlag_Value_WritesTheBooleanName(bool value, string expected)
    {
        string formatted = ViewPreferences.FormatFlag(value);

        Assert.Equal(expected, formatted);
    }

    [Fact]
    public void ParseKeys_MissingValue_ReturnsAnEmptySet()
    {
        HashSet<string> keys = ViewPreferences.ParseKeys(null);

        Assert.Empty(keys);
    }

    [Fact]
    public void ParseKeys_EmptyValue_ReturnsAnEmptySet()
    {
        HashSet<string> keys = ViewPreferences.ParseKeys(string.Empty);

        Assert.Empty(keys);
    }

    [Fact]
    public void ParseKeys_OneKey_ReturnsIt()
    {
        HashSet<string> keys = ViewPreferences.ParseKeys("skill-haste");

        Assert.Equal(["skill-haste"], keys);
    }

    [Fact]
    public void ParseKeys_SeveralKeys_ReturnsAllOfThem()
    {
        HashSet<string> keys = ViewPreferences.ParseKeys("skill-haste,armor-on-kill");

        Assert.Equal(["armor-on-kill", "skill-haste"], keys.Order());
    }

    [Fact]
    public void ParseKeys_DuplicateKeys_KeepsOne()
    {
        HashSet<string> keys = ViewPreferences.ParseKeys("skill-haste,skill-haste");

        Assert.Single(keys);
    }

    [Fact]
    public void ParseKeys_WhitespaceAroundKeys_TrimsThem()
    {
        HashSet<string> keys = ViewPreferences.ParseKeys(" skill-haste , armor-on-kill ");

        Assert.Equal(["armor-on-kill", "skill-haste"], keys.Order());
    }

    [Fact]
    public void ParseKeys_UnknownKey_KeepsItForAReturningCatalogEntry()
    {
        HashSet<string> keys = ViewPreferences.ParseKeys("retired-mod");

        Assert.Contains("retired-mod", keys);
    }

    [Fact]
    public void FormatKeys_UnorderedKeys_WritesAStableOrder()
    {
        string formatted = ViewPreferences.FormatKeys(["c", "a", "b"]);

        Assert.Equal("a,b,c", formatted);
    }

    [Fact]
    public void FormatKeys_EmptySet_ReturnsAnEmptyValue()
    {
        string formatted = ViewPreferences.FormatKeys([]);

        Assert.Equal(string.Empty, formatted);
    }

    [Fact]
    public void ParseKeys_FormattedKeys_RoundTrips()
    {
        HashSet<string> original = ["skill-haste", "armor-on-kill", "retired-mod"];

        HashSet<string> parsed = ViewPreferences.ParseKeys(ViewPreferences.FormatKeys(original));

        Assert.Equal(original.Order(), parsed.Order());
    }
}
