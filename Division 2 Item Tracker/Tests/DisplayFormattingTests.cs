using System.Globalization;
using Division_2_Item_Tracker.Models;
using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Tests;

public sealed class DisplayFormattingTests
{
    [Fact]
    public void Timestamp_UsesTheActiveCulture()
    {
        DateTime timestamp = new DateTime(2026, 12, 5, 14, 30, 0);

        using (new CultureScope("en-US"))
        {
            Assert.Equal("12/5/2026 2:30 PM", DisplayText.Timestamp(timestamp));
        }

        using (new CultureScope("de-DE"))
        {
            Assert.Equal("05.12.2026 14:30", DisplayText.Timestamp(timestamp));
        }
    }

    [Theory]
    [InlineData("en-US", "1,000 items")]
    [InlineData("de-DE", "1.000 items")]
    public void ItemCount_FormatsTheNumberWithTheActiveCulture(string cultureName, string expected)
    {
        using CultureScope scope = new CultureScope(cultureName);

        Assert.Equal(expected, DisplayText.ItemCount(1000));
    }

    [Fact]
    public void ItemCount_OneItem_UsesTheSingularResource()
    {
        Assert.Equal("1 item", DisplayText.ItemCount(1));
    }

    [Fact]
    public void Format_CommaDecimalCulture_UsesTheCultureSeparator()
    {
        using CultureScope scope = new CultureScope("nl-NL");

        Assert.Equal("5,7%", GearModUnitVocabulary.Format(5.7, GearModUnit.Percent));
    }

    [Fact]
    public void Format_Armor_UsesTheCultureGroupSeparator()
    {
        using CultureScope scope = new CultureScope("nl-NL");

        Assert.Equal("17.452 armor", GearModUnitVocabulary.Format(17452, GearModUnit.Armor));
    }

    [Fact]
    public void TryParse_CommaDecimalCulture_KeepsTheInvariantDecimalSeparator()
    {
        using CultureScope scope = new CultureScope("nl-NL");

        bool parsed = GearModUnitVocabulary.TryParse("5.7", GearModUnit.Percent, out double value);

        Assert.True(parsed);
        Assert.Equal(5.7, value);
    }

    private sealed class CultureScope : IDisposable
    {
        private readonly CultureInfo _previousCulture;
        private readonly CultureInfo _previousUiCulture;

        public CultureScope(string name)
        {
            CultureInfo culture = CultureInfo.GetCultureInfo(name);
            _previousCulture = CultureInfo.CurrentCulture;
            _previousUiCulture = CultureInfo.CurrentUICulture;
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
        }

        public void Dispose()
        {
            CultureInfo.CurrentCulture = _previousCulture;
            CultureInfo.CurrentUICulture = _previousUiCulture;
        }
    }
}
