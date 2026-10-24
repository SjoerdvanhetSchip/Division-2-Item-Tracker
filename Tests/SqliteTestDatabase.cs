using Division_2_Item_Tracker.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Division_2_Item_Tracker.Tests;

/// <summary>Hands out contexts over one open in-memory SQLite connection.</summary>
internal sealed class SqliteTestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;

    public SqliteTestDatabase()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ItemTrackerDbContext>()
            .UseSqlite(_connection)
            .Options;

        Factory = new TestDbContextFactory(options);

        using var db = Factory.CreateDbContext();
        db.Database.EnsureCreated();
    }

    public TestDbContextFactory Factory { get; }

    public void Dispose()
    {
        _connection.Dispose();
    }
}

internal sealed class TestDbContextFactory(DbContextOptions<ItemTrackerDbContext> options)
    : IDbContextFactory<ItemTrackerDbContext>
{
    public ItemTrackerDbContext CreateDbContext() => new(options);
}
