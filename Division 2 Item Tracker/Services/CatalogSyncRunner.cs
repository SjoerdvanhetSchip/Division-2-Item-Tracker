using Division_2_Item_Tracker.Data;
using Division_2_Item_Tracker.Models;
using Division_2_Item_Tracker.Services.ProtoTrack;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Decides whether the stored catalog is stale and runs at most one refresh at a time. Startup and
/// the Items page both call <see cref="EnsureFreshAsync"/>, so a page request that arrives while
/// the startup refresh is running waits for that refresh instead of starting a second one.
/// </summary>
public sealed class CatalogSyncRunner(
    IDbContextFactory<ItemTrackerDbContext> dbFactory,
    ProtoTrackCatalogSource source,
    CatalogSyncService syncService,
    IOptions<CatalogOptions> options,
    TimeProvider timeProvider,
    ILogger<CatalogSyncRunner> logger)
{
    private readonly SemaphoreSlim _gate = new(1, 1);

    /// <summary>Wait before an automatic retry, so a failing source is not hit on every page load.</summary>
    private static readonly TimeSpan RetryDelay = TimeSpan.FromMinutes(5);

    /// <summary>
    /// Refreshes the catalog when the last successful sync is older than the configured interval.
    /// Returns <c>null</c> when the stored catalog is still fresh, or when the previous attempt
    /// failed recently; the manual refresh button bypasses both checks.
    /// </summary>
    public async Task<SyncResult?> EnsureFreshAsync(CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            CatalogSyncState? state = await ReadStateAsync(cancellationToken);
            DateTimeOffset now = timeProvider.GetUtcNow();
            TimeSpan interval = TimeSpan.FromHours(Math.Max(0, options.Value.RefreshIntervalHours));
            if (state?.LastSuccessfulSyncUtc is { } lastSuccess && now - lastSuccess < interval)
            {
                return null;
            }

            if (state?.LastError is not null
                && state.LastAttemptUtc is { } lastAttempt
                && now - lastAttempt < RetryDelay)
            {
                return null;
            }

            return await SyncCoreAsync(cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>Refreshes regardless of staleness; used by the manual refresh button.</summary>
    public async Task<SyncResult> RefreshAsync(CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            return await SyncCoreAsync(cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<SyncResult> SyncCoreAsync(CancellationToken cancellationToken)
    {
        try
        {
            IReadOnlyList<CatalogEntry> entries = await source.FetchAsync(cancellationToken);
            return await syncService.SyncAsync(entries, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "Catalog refresh failed.");
            await syncService.RecordFailureAsync(exception.Message, cancellationToken);
            throw;
        }
    }

    private async Task<CatalogSyncState?> ReadStateAsync(CancellationToken cancellationToken)
    {
        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        return await db.SyncStates
            .AsNoTracking()
            .FirstOrDefaultAsync(state => state.Id == CatalogSyncState.SingletonId, cancellationToken);
    }
}
