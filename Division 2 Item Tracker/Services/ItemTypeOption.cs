using Division_2_Item_Tracker.Models;

namespace Division_2_Item_Tracker.Services;

/// <summary>One specific slot or weapon type in the checklist's slot/type filter.</summary>
public sealed record ItemTypeOption(
    ItemCategory Category,
    string Label,
    GearSlot? GearSlot,
    WeaponType? WeaponType)
{
    /// <summary>Stable value used by the select element, because Blazor binds primitives.</summary>
    public string Key => GearSlot is { } gearSlot
        ? $"gear:{gearSlot}"
        : $"weapon:{WeaponType}";
}
