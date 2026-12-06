using Division_2_Item_Tracker.Data;

namespace Division_2_Item_Tracker.Tests;

public sealed class DatabaseLocationTests
{
    private const string ContentRoot = @"C:\app";
    private const string LocalAppData = @"C:\Users\test\AppData\Local";

    [Fact]
    public void Resolve_AbsoluteConnectionString_UsesItAsIs()
    {
        DatabaseLocation location = DatabaseLocator.Resolve(
            @"Data Source=D:\data\tracker.db", ContentRoot, LocalAppData);

        Assert.Equal(@"D:\data\tracker.db", location.DataSourcePath);
        Assert.False(location.UsesPerUserDefault);
    }

    [Fact]
    public void Resolve_RelativeConnectionString_AnchorsItToTheContentRoot()
    {
        DatabaseLocation location = DatabaseLocator.Resolve(
            "Data Source=itemtracker.db", ContentRoot, LocalAppData);

        Assert.Equal(Path.Combine(ContentRoot, "itemtracker.db"), location.DataSourcePath);
        Assert.False(location.UsesPerUserDefault);
    }

    [Fact]
    public void Resolve_RelativeConnectionString_KeepsTheOtherSettings()
    {
        DatabaseLocation location = DatabaseLocator.Resolve(
            "Data Source=dev.db;Cache=Shared", ContentRoot, LocalAppData);

        Microsoft.Data.Sqlite.SqliteConnectionStringBuilder parsed = new(location.ConnectionString);
        Assert.Equal(Path.Combine(ContentRoot, "dev.db"), parsed.DataSource);
        Assert.Equal(Microsoft.Data.Sqlite.SqliteCacheMode.Shared, parsed.Cache);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Resolve_NoConfiguredValue_UsesThePerUserDefault(string? configured)
    {
        DatabaseLocation location = DatabaseLocator.Resolve(configured, ContentRoot, LocalAppData);

        Assert.Equal(
            Path.Combine(LocalAppData, DatabaseLocator.ApplicationFolderName, DatabaseLocator.DatabaseFileName),
            location.DataSourcePath);
        Assert.True(location.UsesPerUserDefault);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Resolve_UnavailableLocalApplicationData_FallsBackToTheContentRoot(string? localAppData)
    {
        DatabaseLocation location = DatabaseLocator.Resolve(null, ContentRoot, localAppData);

        Assert.Equal(Path.Combine(ContentRoot, DatabaseLocator.DatabaseFileName), location.DataSourcePath);
        Assert.False(location.UsesPerUserDefault);
    }

    [Theory]
    [InlineData("Data Source=:memory:")]
    [InlineData("Data Source=")]
    public void Resolve_SourcelessConnectionString_IsNotTurnedIntoAPath(string configured)
    {
        DatabaseLocation location = DatabaseLocator.Resolve(configured, ContentRoot, LocalAppData);

        Assert.DoesNotContain(ContentRoot, location.DataSourcePath);
        Assert.False(location.UsesPerUserDefault);
    }

    [Fact]
    public void EnsureDirectoryExists_PerUserDefault_CreatesTheMissingFolder()
    {
        string root = NewTempRoot();
        try
        {
            DatabaseLocation location = DatabaseLocator.Resolve(
                null, Path.Combine(root, "content"), Path.Combine(root, "local"));
            string directory = Path.GetDirectoryName(location.DataSourcePath)!;
            Assert.False(Directory.Exists(directory));

            location.EnsureDirectoryExists();

            Assert.True(Directory.Exists(directory));
            using Microsoft.Data.Sqlite.SqliteConnection connection = new(location.ConnectionString);
            connection.Open();
        }
        finally
        {
            DeleteTempRoot(root);
        }
    }

    [Fact]
    public void EnsureDirectoryExists_ExistingFolder_KeepsItsFiles()
    {
        string root = NewTempRoot();
        try
        {
            DatabaseLocation location = DatabaseLocator.Resolve(
                null, Path.Combine(root, "content"), Path.Combine(root, "local"));
            string directory = Path.GetDirectoryName(location.DataSourcePath)!;
            Directory.CreateDirectory(directory);
            string marker = Path.Combine(directory, "keep-me.txt");
            File.WriteAllText(marker, "existing");

            location.EnsureDirectoryExists();

            Assert.True(File.Exists(marker));
        }
        finally
        {
            DeleteTempRoot(root);
        }
    }

    [Fact]
    public void EnsureDirectoryExists_ExplicitLocation_DoesNotCreateAnything()
    {
        string root = NewTempRoot();
        try
        {
            string target = Path.Combine(root, "chosen", "other.db");
            DatabaseLocation location = DatabaseLocator.Resolve($"Data Source={target}", root, null);

            location.EnsureDirectoryExists();

            Assert.False(Directory.Exists(Path.Combine(root, "chosen")));
        }
        finally
        {
            DeleteTempRoot(root);
        }
    }

    private static string NewTempRoot() =>
        Path.Combine(Path.GetTempPath(), $"itemtracker-location-{Guid.NewGuid():N}");

    private static void DeleteTempRoot(string root)
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        if (Directory.Exists(root))
        {
            Directory.Delete(root, recursive: true);
        }
    }
}
