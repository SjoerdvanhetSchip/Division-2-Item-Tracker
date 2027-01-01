using Division_2_Item_Tracker.Models;

namespace Division_2_Item_Tracker.Services;

/// <summary>The checklist's current filter state. A <c>null</c> value means "all".</summary>
public sealed record ItemFilters(
    ItemRarity? Rarity = null,
    ItemCategory? Category = null,
    ItemTypeOption? Type = null,
    bool HideCollected = false,
    string Search = "",
    IReadOnlyCollection<string>? HiddenSources = null);
