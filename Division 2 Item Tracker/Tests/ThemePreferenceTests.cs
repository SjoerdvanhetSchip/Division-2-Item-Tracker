using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Tests;

public sealed class ThemePreferenceTests
{
    [Theory]
    [InlineData("light", "light")]
    [InlineData("dark", "dark")]
    [InlineData("system", "system")]
    [InlineData("blue", "system")]
    [InlineData("", "system")]
    [InlineData(null, "system")]
    public void Parse_StoredValue_ReturnsKnownChoiceOrSystem(string? stored, string expected)
    {
        string parsed = ThemePreference.Parse(stored);

        Assert.Equal(expected, parsed);
    }

    [Theory]
    [InlineData(true, "dark")]
    [InlineData(false, "light")]
    public void Resolve_SystemPreference_FollowsTheOperatingSystem(bool systemPrefersDark, string expected)
    {
        string theme = ThemePreference.Resolve(ThemePreference.System, systemPrefersDark);

        Assert.Equal(expected, theme);
    }

    [Theory]
    [InlineData("dark", false, "dark")]
    [InlineData("light", true, "light")]
    public void Resolve_StoredChoice_OverridesTheSystemPreference(
        string stored, bool systemPrefersDark, string expected)
    {
        string theme = ThemePreference.Resolve(stored, systemPrefersDark);

        Assert.Equal(expected, theme);
    }
}
