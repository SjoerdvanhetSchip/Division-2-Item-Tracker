namespace Division_2_Item_Tracker.Models;

/// <summary>The per-item catalog timestamps. A refresh updates this row, never the collection row.</summary>
public sealed class ItemSyncState
{
    public Guid ItemId { get; set; }

    public DateTime FirstSeenUtc { get; set; }

    public DateTime LastSyncedUtc { get; set; }
}
