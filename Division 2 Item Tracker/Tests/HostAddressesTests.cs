using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Tests;

public sealed class HostAddressesTests
{
    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("http://localhost:5034", false)]
    [InlineData("https://localhost:7047", true)]
    [InlineData("http://localhost:5034;https://localhost:7047", true)]
    public void UsesHttps_ConfiguredAddresses_ReportsWhetherAnyIsHttps(string? urls, bool expected)
    {
        Assert.Equal(expected, HostAddresses.UsesHttps(urls));
    }

    [Fact]
    public void Split_SemicolonSeparatedList_TrimsAndDropsBlanks()
    {
        IReadOnlyList<string> addresses = HostAddresses.Split(" http://localhost:5034 ; ;https://localhost:7047 ");

        Assert.Equal(["http://localhost:5034", "https://localhost:7047"], addresses);
    }

    [Fact]
    public void BrowserUrl_BothSchemes_PrefersHttp()
    {
        Uri? url = HostAddresses.BrowserUrl("https://localhost:7047;http://localhost:5034");

        Assert.Equal(new Uri("http://localhost:5034"), url);
    }

    [Fact]
    public void BrowserUrl_HttpsOnly_UsesIt()
    {
        Uri? url = HostAddresses.BrowserUrl("https://localhost:7047");

        Assert.Equal(new Uri("https://localhost:7047"), url);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not a url")]
    public void BrowserUrl_NoUsableAddress_ReturnsNull(string? urls)
    {
        Assert.Null(HostAddresses.BrowserUrl(urls));
    }
}
