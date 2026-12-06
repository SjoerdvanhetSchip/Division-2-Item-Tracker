using Division_2_Item_Tracker.Models;

namespace Division_2_Item_Tracker.Tests;

public sealed class GearModStateTests
{
    [Fact]
    public void Completion_CopyAtMaximum_Shows100AndIsComplete()
    {
        GearModState state = BuildState("critical-hit-chance", wantedCount: 1, 6.0);

        Assert.Equal(100, state.Percentage);
        Assert.True(state.IsComplete);
    }

    [Fact]
    public void Completion_CopyAtHalfMaximum_Shows50AndIsNotComplete()
    {
        GearModState state = BuildState("critical-hit-chance", wantedCount: 1, 3.0);

        Assert.Equal(50, state.Percentage);
        Assert.False(state.IsComplete);
    }

    [Fact]
    public void Completion_MinimumRoll_EarnsPartialCredit()
    {
        GearModState state = BuildState("bleed-resistance", wantedCount: 1, 1.0);

        Assert.Equal(10, state.Percentage);
        Assert.False(state.IsComplete);
    }

    [Fact]
    public void Completion_ArmorRoll_UsesTheArmorMaximum()
    {
        GearModState state = BuildState("armor-on-kill", wantedCount: 1, 9500);

        Assert.Equal(50, state.Percentage);
        Assert.False(state.IsComplete);
    }

    [Fact]
    public void Completion_PartialCount_Shows33AndIsNotComplete()
    {
        GearModState state = BuildState("critical-hit-chance", wantedCount: 3, 6.0);

        Assert.Equal(33, state.Percentage);
        Assert.False(state.IsComplete);
    }

    [Fact]
    public void Completion_BestCopies_IgnoreTheExtraLowRoll()
    {
        GearModState state = BuildState("critical-hit-chance", wantedCount: 2, 6.0, 3.0, 1.5);

        Assert.Equal(75, state.Percentage);
        Assert.Equal([6.0, 3.0], state.SelectedCopies.Select(copy => copy.Value));
    }

    [Fact]
    public void Completion_CountAlone_IsNotComplete()
    {
        GearModState state = BuildState("critical-hit-chance", wantedCount: 2, 3.0, 3.0);

        Assert.Equal(50, state.Percentage);
        Assert.False(state.IsComplete);
    }

    [Fact]
    public void Completion_ExtraCopies_DoNotExceed100()
    {
        GearModState state = BuildState("critical-hit-chance", wantedCount: 1, 6.0, 6.0, 6.0);

        Assert.Equal(100, state.Percentage);
        Assert.True(state.IsComplete);
    }

    [Fact]
    public void Completion_LoweredWantedCount_UsesTheBestCopy()
    {
        GearModState state = BuildState("critical-hit-chance", wantedCount: 1, 6.0, 3.0, 1.5);

        Assert.Equal(3, state.Copies.Count);
        Assert.Equal(100, state.Percentage);
        Assert.True(state.IsComplete);
    }

    [Fact]
    public void CopiesHighestFirst_OrdersTheRollsFromHighToLow()
    {
        GearModState state = BuildState("critical-hit-chance", wantedCount: 3, 1.5, 6.0, 3.0);

        Assert.Equal([6.0, 3.0, 1.5], state.CopiesHighestFirst.Select(copy => copy.Value));
        Assert.Equal([1.5, 6.0, 3.0], state.Copies.Select(copy => copy.Value));
    }

    [Fact]
    public void CopiesHighestFirst_EqualRolls_KeepTheStoredOrder()
    {
        GearModState state = BuildState("critical-hit-chance", wantedCount: 2, 3.0, 3.0);

        Assert.Equal([CopyId(1), CopyId(2)], state.CopiesHighestFirst.Select(copy => copy.Id));
    }

    [Fact]
    public void State_WantedCountOutsideRange_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => BuildState("critical-hit-chance", wantedCount: 0, 6.0));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => BuildState("critical-hit-chance", wantedCount: 4, 6.0));
    }

    private static GearModState BuildState(string key, int wantedCount, params double[] values)
    {
        GearModDefinition definition = GearModCatalog.Find(key)
                         ?? throw new InvalidOperationException($"Unknown mod '{key}'.");
        List<GearModCopy> copies = values
            .Select((value, index) => new GearModCopy
            {
                Id = CopyId(index + 1),
                ModKey = key,
                Value = value
            })
            .ToList();

        return new GearModState(definition, wantedCount, copies);
    }

    private static Guid CopyId(int index) => new($"00000000-0000-7000-8000-{index:D12}");
}
