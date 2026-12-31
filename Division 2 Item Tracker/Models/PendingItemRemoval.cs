namespace Division_2_Item_Tracker.Models;

/// <summary>
/// An active item that disappeared from the source and awaits the user's decision to deactivate or
/// keep it. The row is cleared when the item returns to the source or the user decides.
/// </summary>
public sealed class PendingItemRemoval
{
    public Guid ItemId { get; set; }

    public DateTime DetectedUtc { get; set; }
}
