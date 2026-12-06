using Microsoft.Data.Sqlite;

namespace Division_2_Item_Tracker.Data;

/// <summary>Where the SQLite database lives: its connection string, its file path, and whether the per-user default applies.</summary>
public sealed record DatabaseLocation(string ConnectionString, string DataSourcePath, bool UsesPerUserDefault)
{
    /// <summary>
    /// Creates the per-user data folder when it is missing, since SQLite creates a database file but
    /// never its folder. An explicitly configured location is left alone: the user chose that path.
    /// </summary>
    public void EnsureDirectoryExists()
    {
        if (!UsesPerUserDefault)
        {
            return;
        }

        string? directory = Path.GetDirectoryName(DataSourcePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }
}

/// <summary>
/// Resolves the database location. An explicit connection string wins, a relative data source is
/// anchored to the content root, and otherwise the database lives in the current user's local
/// application-data folder so a packaged app never writes beside its executable.
/// </summary>
public static class DatabaseLocator
{
    /// <summary>The folder created under the local application-data directory.</summary>
    public const string ApplicationFolderName = "Division2ItemTracker";

    /// <summary>The database file name used by the default location and legacy adoption.</summary>
    public const string DatabaseFileName = "itemtracker.db";

    /// <summary>
    /// Resolves the location from configuration. A blank connection string counts as absent, and a
    /// missing local application-data folder falls back to the content root so the app still starts.
    /// </summary>
    public static DatabaseLocation Resolve(
        string? configuredConnectionString,
        string contentRootPath,
        string? localApplicationDataPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentRootPath);

        if (!string.IsNullOrWhiteSpace(configuredConnectionString))
        {
            SqliteConnectionStringBuilder configured = new(configuredConnectionString);
            if (!Path.IsPathRooted(configured.DataSource) && configured.DataSource is not ("" or ":memory:"))
            {
                configured.DataSource = Path.Combine(contentRootPath, configured.DataSource);
            }

            return new DatabaseLocation(configured.ToString(), configured.DataSource, UsesPerUserDefault: false);
        }

        if (!string.IsNullOrWhiteSpace(localApplicationDataPath))
        {
            SqliteConnectionStringBuilder perUser = new()
            {
                DataSource = Path.Combine(localApplicationDataPath, ApplicationFolderName, DatabaseFileName)
            };
            return new DatabaseLocation(perUser.ToString(), perUser.DataSource, UsesPerUserDefault: true);
        }

        SqliteConnectionStringBuilder fallback = new()
        {
            DataSource = Path.Combine(contentRootPath, DatabaseFileName)
        };
        return new DatabaseLocation(fallback.ToString(), fallback.DataSource, UsesPerUserDefault: false);
    }
}
