using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Tests;

public sealed class ContentRootLocatorTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), $"itemtracker-content-{Guid.NewGuid():N}");

    public ContentRootLocatorTests()
    {
        Directory.CreateDirectory(Path.Combine(_root, "executable"));
        Directory.CreateDirectory(Path.Combine(_root, "working"));
    }

    [Fact]
    public void Resolve_AssetsBesideTheExecutable_UsesTheExecutableFolder()
    {
        Directory.CreateDirectory(Path.Combine(_root, "executable", "wwwroot"));

        string contentRoot = ContentRootLocator.Resolve(
            Path.Combine(_root, "executable"), Path.Combine(_root, "working"));

        Assert.Equal(Path.Combine(_root, "executable"), contentRoot);
    }

    [Fact]
    public void Resolve_NoAssetsBesideTheExecutable_KeepsTheWorkingDirectory()
    {
        string contentRoot = ContentRootLocator.Resolve(
            Path.Combine(_root, "executable"), Path.Combine(_root, "working"));

        Assert.Equal(Path.Combine(_root, "working"), contentRoot);
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }
}
