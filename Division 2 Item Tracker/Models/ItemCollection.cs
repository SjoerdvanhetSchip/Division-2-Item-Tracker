namespace Division_2_Item_Tracker.Models;

/// <summary>
/// The user's collection state for one item. A row exists only while the item is collected, keyed by
/// the item's GUID, so an uncollected item has no row.
/// </summary>
public sealed class ItemCollection
{
    public Guid ItemId { get; set; }

    public DateTime CollectedUtc { get; set; }
}
