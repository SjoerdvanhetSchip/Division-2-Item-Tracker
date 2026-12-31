using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Tests;

public sealed class HiddenAcquisitionSourcesTests
{
    [Fact]
    public void Parse_MissingValue_ReturnsEmpty()
    {
        Assert.Empty(HiddenAcquisitionSources.Parse(null));
    }

    [Fact]
    public void Parse_CommaSeparatedTitles_TrimsAndSorts()
    {
        IReadOnlyList<string> sources = HiddenAcquisitionSources.Parse(" Raid , Exotic Caches ,raid");

        Assert.Equal(["Exotic Caches", "Raid"], sources);
    }

    [Fact]
    public void Format_UnorderedTitles_WritesAStableValue()
    {
        string formatted = HiddenAcquisitionSources.Format(["Raid", "Exotic Caches"]);

        Assert.Equal("Exotic Caches,Raid", formatted);
    }

    [Fact]
    public void Parse_FormattedTitles_RoundTrips()
    {
        string[] original = ["Exotic Caches", "Raid · Dark", "Legacy"];

        Assert.Equal(original.OrderBy(s => s, StringComparer.OrdinalIgnoreCase),
            HiddenAcquisitionSources.Parse(HiddenAcquisitionSources.Format(original)));
    }
}
