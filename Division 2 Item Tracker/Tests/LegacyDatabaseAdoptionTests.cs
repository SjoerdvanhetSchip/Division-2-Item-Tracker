using Division_2_Item_Tracker.Data;
using Microsoft.Data.Sqlite;

namespace Division_2_Item_Tracker.Tests;

public sealed class LegacyDatabaseAdoptionTests : IDisposable
{
    private readonly string _root = Path.Combine(
        Path.GetTempPath(),
        $"itemtracker-adoption-{Guid.NewGuid():N}");

    public LegacyDatabaseAdoptionTests()
    {
        Directory.CreateDirectory(Path.Combine(_root, "content"));
        Directory.CreateDirectory(Path.Combine(_root, "local"));
    }

    [Fact]
    public async Task AdoptAsync_LegacyDatabaseWithNoTarget_CopiesEveryValue()
    {
        string legacyPath = Path.Combine(_root, "content", DatabaseLocator.DatabaseFileName);
        await CreateLegacyDatabaseAsync(legacyPath, ("exotic-weapon-a", "2026-10-01 08:30:00"));
        DatabaseLocation location = PerUserLocation();

        bool adopted = await LegacyDatabaseAdoption.AdoptAsync(location, Path.Combine(_root, "content"));

        Assert.True(adopted);
        Assert.True(File.Exists(location.DataSourcePath));
        Assert.Equal([("exotic-weapon-a", "2026-10-01 08:30:00")], await ReadRowsAsync(location.DataSourcePath));
        Assert.True(File.Exists(legacyPath));
    }

    [Fact]
    public async Task AdoptAsync_ExistingTarget_LeavesItUntouched()
    {
        await CreateLegacyDatabaseAsync(
            Path.Combine(_root, "content", DatabaseLocator.DatabaseFileName), ("legacy-item", "2026-10-01 08:30:00"));
        DatabaseLocation location = PerUserLocation();
        Directory.CreateDirectory(Path.GetDirectoryName(location.DataSourcePath)!);
        await CreateLegacyDatabaseAsync(location.DataSourcePath, ("stored-item", "2026-11-01 09:00:00"));

        bool adopted = await LegacyDatabaseAdoption.AdoptAsync(location, Path.Combine(_root, "content"));

        Assert.False(adopted);
        Assert.Equal([("stored-item", "2026-11-01 09:00:00")], await ReadRowsAsync(location.DataSourcePath));
    }

    [Fact]
    public async Task AdoptAsync_ExplicitLocation_NeverCopies()
    {
        await CreateLegacyDatabaseAsync(
            Path.Combine(_root, "content", DatabaseLocator.DatabaseFileName), ("legacy-item", "2026-10-01 08:30:00"));
        string explicitPath = Path.Combine(_root, "explicit", "other.db");
        DatabaseLocation location = DatabaseLocator.Resolve(
            $"Data Source={explicitPath}", Path.Combine(_root, "content"), Path.Combine(_root, "local"));

        bool adopted = await LegacyDatabaseAdoption.AdoptAsync(location, Path.Combine(_root, "content"));

        Assert.False(adopted);
        Assert.False(File.Exists(explicitPath));
    }

    [Fact]
    public async Task AdoptAsync_NoLegacyDatabase_DoesNothing()
    {
        DatabaseLocation location = PerUserLocation();

        bool adopted = await LegacyDatabaseAdoption.AdoptAsync(location, Path.Combine(_root, "content"));

        Assert.False(adopted);
        Assert.False(File.Exists(location.DataSourcePath));
    }

    private DatabaseLocation PerUserLocation() => DatabaseLocator.Resolve(
        null, Path.Combine(_root, "content"), Path.Combine(_root, "local"));

    private static async Task CreateLegacyDatabaseAsync(string path, params (string SourceId, string CollectedUtc)[] rows)
    {
        await using SqliteConnection connection = new($"Data Source={path};Pooling=False");
        await connection.OpenAsync();
        await using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            CREATE TABLE "Items" (
                "SourceId" TEXT NOT NULL,
                "CollectedUtc" TEXT NULL
            );
            """;
        await command.ExecuteNonQueryAsync();
        foreach ((string sourceId, string collectedUtc) in rows)
        {
            command.CommandText = "INSERT INTO \"Items\" (\"SourceId\", \"CollectedUtc\") VALUES ($id, $collected);";
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$id", sourceId);
            command.Parameters.AddWithValue("$collected", collectedUtc);
            await command.ExecuteNonQueryAsync();
        }

        SqliteConnection.ClearAllPools();
    }

    private static async Task<List<(string SourceId, string CollectedUtc)>> ReadRowsAsync(string path)
    {
        await using SqliteConnection connection = new($"Data Source={path};Mode=ReadOnly;Pooling=False");
        await connection.OpenAsync();
        await using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT \"SourceId\", \"CollectedUtc\" FROM \"Items\" ORDER BY \"SourceId\";";
        List<(string, string)> rows = [];
        await using SqliteDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            rows.Add((reader.GetString(0), reader.GetString(1)));
        }

        return rows;
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }
}
