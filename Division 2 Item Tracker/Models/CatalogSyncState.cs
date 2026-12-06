namespace Division_2_Item_Tracker.Models;

/// <summary>Bookkeeping for the catalog refresh, so the app knows whether the stored data is stale.</summary>
public sealed class CatalogSyncState
{
    /// <summary>The fixed id of the single sync-state row.</summary>
    public static readonly Guid SingletonId = new("00000004-0000-7000-8000-000000000001");

    public Guid Id { get; set; } = SingletonId;

    public DateTime? LastSuccessfulSyncUtc { get; set; }

    public DateTime? LastAttemptUtc { get; set; }

    /// <summary>Message of the most recent failed refresh; cleared by the next successful one.</summary>
    public string? LastError { get; set; }

    public int ItemCount { get; set; }
}
