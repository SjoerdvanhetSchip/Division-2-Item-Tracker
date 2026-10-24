namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Kicks off the staleness check when the application starts, without delaying the first request.
/// Failures are logged; the Items page surfaces the stored error and offers a manual retry.
/// </summary>
public sealed class CatalogStartupSync(CatalogSyncRunner runner, ILogger<CatalogStartupSync> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await runner.EnsureFreshAsync(stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // The application is shutting down.
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Catalog refresh at startup failed.");
        }
    }
}
