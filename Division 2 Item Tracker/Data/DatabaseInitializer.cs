using System.Data;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Division_2_Item_Tracker.Data;

/// <summary>
/// Creates or upgrades the SQLite schema with EF Core migrations. A database created by the
/// pre-migration version has the application tables but no migration history, so its initial
/// schema is recorded before the pending migrations are applied.
/// </summary>
public static class DatabaseInitializer
{
    /// <summary>Migration id of the schema that databases created with <c>EnsureCreated</c> already have.</summary>
    public const string InitialMigrationId = "20261025090000_InitialCreate";

    private static readonly string[] InitialItemColumns =
    [
        "Id",
        "SourceId",
        "Name",
        "Rarity",
        "Category",
        "Slot",
        "BrandOrVariant",
        "TalentName",
        "TalentDescription",
        "Attributes",
        "Acquisition",
        "SourceUrl",
        "IsActive",
        "FirstSeenUtc",
        "LastSyncedUtc",
        "CollectedUtc"
    ];

    private static readonly string[] InitialSyncStateColumns =
    [
        "Id",
        "LastSuccessfulSyncUtc",
        "LastAttemptUtc",
        "LastError",
        "ItemCount"
    ];

    private static readonly string[] InitialItemIndexes =
    [
        "IX_Items_SourceId",
        "IX_Items_IsActive_Category_Slot"
    ];

    /// <summary>
    /// Baselines a pre-migration database when needed, then applies every pending migration.
    /// Throws when a baseline is needed but the stored schema does not match the initial schema.
    /// </summary>
    public static async Task InitializeAsync(ItemTrackerDbContext db, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(db);

        DbConnection connection = db.Database.GetDbConnection();
        bool openedHere = connection.State != ConnectionState.Open;
        if (openedHere)
        {
            await connection.OpenAsync(cancellationToken);
        }

        try
        {
            HashSet<string> tables = await ReadTableNamesAsync(connection, cancellationToken);
            if (tables.Contains("Items") && !tables.Contains("__EFMigrationsHistory"))
            {
                await BaselineLegacyDatabaseAsync(connection, cancellationToken);
            }
        }
        finally
        {
            if (openedHere)
            {
                await connection.CloseAsync();
            }
        }

        await db.Database.MigrateAsync(cancellationToken);
    }

    private static async Task BaselineLegacyDatabaseAsync(
        DbConnection connection,
        CancellationToken cancellationToken)
    {
        HashSet<string> itemColumns = await ReadColumnsAsync(connection, "Items", cancellationToken);
        HashSet<string> syncStateColumns = await ReadColumnsAsync(connection, "SyncStates", cancellationToken);
        HashSet<string> itemIndexes = await ReadIndexNamesAsync(connection, "Items", cancellationToken);

        if (!itemColumns.SetEquals(InitialItemColumns)
            || !syncStateColumns.SetEquals(InitialSyncStateColumns)
            || InitialItemIndexes.Any(index => !itemIndexes.Contains(index)))
        {
            throw new InvalidOperationException(
                "The existing itemtracker.db does not match the schema this version can upgrade. " +
                "Back it up and start from a new database, or upgrade it with the previous version first.");
        }

        await ExecuteAsync(
            connection,
            """
            CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
                "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
                "ProductVersion" TEXT NOT NULL
            );
            """,
            cancellationToken);

        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            """
            INSERT OR IGNORE INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
            VALUES ($migrationId, $productVersion);
            """;

        AddParameter(command, "$migrationId", InitialMigrationId);
        AddParameter(command, "$productVersion", ProductInfo.GetVersion());
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task<HashSet<string>> ReadTableNamesAsync(
        DbConnection connection,
        CancellationToken cancellationToken)
    {
        HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using DbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT name FROM sqlite_master WHERE type = 'table';";
        await using DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            names.Add(reader.GetString(0));
        }

        return names;
    }

    private static async Task<HashSet<string>> ReadColumnsAsync(
        DbConnection connection,
        string table,
        CancellationToken cancellationToken)
    {
        HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using DbCommand command = connection.CreateCommand();
        command.CommandText = $"PRAGMA table_info(\"{table}\");";
        await using DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            names.Add(reader.GetString(1));
        }

        return names;
    }

    private static async Task<HashSet<string>> ReadIndexNamesAsync(
        DbConnection connection,
        string table,
        CancellationToken cancellationToken)
    {
        HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using DbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT name FROM sqlite_master WHERE type = 'index' AND tbl_name = $table;";
        AddParameter(command, "$table", table);
        await using DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            names.Add(reader.GetString(0));
        }

        return names;
    }

    private static async Task ExecuteAsync(
        DbConnection connection,
        string sql,
        CancellationToken cancellationToken)
    {
        await using DbCommand command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static void AddParameter(DbCommand command, string name, string value)
    {
        DbParameter parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
}
