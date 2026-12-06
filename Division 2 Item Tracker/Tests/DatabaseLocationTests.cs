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
}
