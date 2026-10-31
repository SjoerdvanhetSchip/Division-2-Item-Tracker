namespace Division_2_Item_Tracker.Models;

/// <summary>One collected copy of a gear mod and the roll it has.</summary>
public sealed class GearModCopy
{
    public int Id { get; set; }

    /// <summary>Stable key of the definition in <see cref="GearModCatalog"/>.</summary>
    public required string ModKey { get; set; }

    /// <summary>The stored roll, on the definition's unit and precision.</summary>
    public double Value { get; set; }

    public DateTime CollectedUtc { get; set; }
}
