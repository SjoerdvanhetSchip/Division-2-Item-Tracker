namespace Division_2_Item_Tracker.Models;

/// <summary>Outcome of one catalog refresh.</summary>
public sealed record SyncResult(
    int Added,
    int Updated,
    int Deactivated,
    int ItemCount,
    DateTime CompletedUtc,
    int PendingRemovalCount = 0)
{
    public bool HasChanges => Added > 0 || Updated > 0 || Deactivated > 0 || PendingRemovalCount > 0;
}
