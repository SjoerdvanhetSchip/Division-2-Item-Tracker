using Microsoft.Data.Sqlite;

namespace Division_2_Item_Tracker.Data;

/// <summary>
/// Moves an existing database from the application folder into the per-user location the first
/// time the per-user database is missing. The copy uses SQLite's backup API so a database in WAL mode
/// is captured consistently, and the legacy file is left in place as a backup.
/// </summary>
public static class LegacyDatabaseAdoption
{
    /// <summary>
    /// Copies the content-root database to the per-user location when the per-user default applies
    /// and the target does not exist. Returns whether a copy was made; an explicit location is never
    /// touched, and an existing target is never overwritten.
    /// </summary>
    public static async Task<bool> AdoptAsync(
        DatabaseLocation location,
        string contentRootPath,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(location);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentRootPath);

        if (!location.UsesPerUserDefault || File.Exists(location.DataSourcePath))
        {
            return false;
        }

        string legacyPath = Path.Combine(contentRootPath, DatabaseLocator.DatabaseFileName);
        if (!File.Exists(legacyPath))
        {
            return false;
        }

        string? directory = Path.GetDirectoryName(location.DataSourcePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Copy into a temporary file first, so a failed copy never leaves a partial database that
        // would block the next attempt.
        string temporaryPath = location.DataSourcePath + ".adopting";
        try
        {
            await using (SqliteConnection source = new($"Data Source={legacyPath};Mode=ReadOnly;Pooling=False"))
            await using (SqliteConnection destination = new($"Data Source={temporaryPath};Pooling=False"))
            {
                await source.OpenAsync(cancellationToken);
                await destination.OpenAsync(cancellationToken);
                source.BackupDatabase(destination);
            }

            File.Move(temporaryPath, location.DataSourcePath, overwrite: false);
            return true;
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }
}
