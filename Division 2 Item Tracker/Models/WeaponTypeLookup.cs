namespace Division_2_Item_Tracker.Models;

/// <summary>A seeded weapon-type lookup row. <see cref="Key"/> is the <see cref="WeaponType"/> name.</summary>
public sealed class WeaponTypeLookup
{
    public Guid Id { get; set; }

    public required string Key { get; set; }

    public int SortOrder { get; set; }
}
