namespace Division_2_Item_Tracker.Models;

/// <summary>How many copies of a gear mod the user wants.</summary>
public sealed class GearModTarget
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Stable key of the definition in <see cref="GearModCatalog"/>.</summary>
    public required string ModKey { get; set; }

    /// <summary>Wanted copy count, always 1-3 for a stored row.</summary>
    public int WantedCount { get; set; } = 1;
}
