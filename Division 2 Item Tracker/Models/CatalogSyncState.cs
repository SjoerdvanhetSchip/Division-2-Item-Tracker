namespace Division_2_Item_Tracker.Models;

/// <summary>Bookkeeping for the catalog refresh, so the app knows whether the stored data is stale.</summary>
public sealed class CatalogSyncState
{
    public const int SingletonId = 1;

    public int Id { get; set; } = SingletonId;

    public DateTime? LastSuccessfulSyncUtc { get; set; }

    public DateTime? LastAttemptUtc { get; set; }

    /// <summary>Message of the most recent failed refresh; cleared by the next successful one.</summary>
    public string? LastError { get; set; }

    public int ItemCount { get; set; }
}
