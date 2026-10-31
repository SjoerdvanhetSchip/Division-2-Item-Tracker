namespace Division_2_Item_Tracker.Models;

/// <summary>
/// One fixed gear-mod definition: its stable key, its display data, and the range a copy rolls
/// between.
/// </summary>
public sealed record GearModDefinition(
    string Key,
    string Name,
    GearModGroup Group,
    GearModUnit Unit,
    double Minimum,
    double Maximum);
