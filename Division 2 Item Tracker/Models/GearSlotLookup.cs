namespace Division_2_Item_Tracker.Models;

/// <summary>A seeded gear-slot lookup row. <see cref="Key"/> is the <see cref="GearSlot"/> name.</summary>
public sealed class GearSlotLookup
{
    public Guid Id { get; set; }

    public required string Key { get; set; }

    public int SortOrder { get; set; }
}
