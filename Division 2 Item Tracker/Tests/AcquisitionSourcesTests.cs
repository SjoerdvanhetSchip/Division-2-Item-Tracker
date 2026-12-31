using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Tests;

public sealed class AcquisitionSourcesTests
{
    [Fact]
    public void Split_JoinedTitles_ReturnsDistinctTrimmedSources()
    {
        IReadOnlyList<string> sources = AcquisitionSources.Split(" Exotic Caches · Raid · exotic caches ");

        Assert.Equal(["Exotic Caches", "Raid"], sources);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Split_EmptyText_ReturnsNothing(string? acquisition)
    {
        Assert.Empty(AcquisitionSources.Split(acquisition));
    }

    [Fact]
    public void IsHidden_OnlyHiddenSources_HidesTheItem()
    {
        Assert.True(AcquisitionSources.IsHidden("Exotic Caches", ["exotic caches"]));
        Assert.True(AcquisitionSources.IsHidden("Exotic Caches · Raid", ["Exotic Caches", "Raid"]));
    }

    [Fact]
    public void IsHidden_MixedSources_KeepsTheItem()
    {
        Assert.False(AcquisitionSources.IsHidden("Exotic Caches · Raid", ["Exotic Caches"]));
    }

    [Fact]
    public void IsHidden_NoAcquisitionOrNoHiddenSources_KeepsTheItem()
    {
        Assert.False(AcquisitionSources.IsHidden("", ["Exotic Caches"]));
        Assert.False(AcquisitionSources.IsHidden("Exotic Caches", []));
    }
}
