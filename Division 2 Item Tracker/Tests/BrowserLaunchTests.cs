using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Tests;

public sealed class BrowserLaunchTests
{
    private const string Urls = "http://localhost:5034";

    [Fact]
    public void Decide_PackagedInteractiveRun_OpensTheLocalAddress()
    {
        Uri? url = BrowserLaunch.Decide(Urls, isDevelopment: false, enabled: true, interactive: true);

        Assert.Equal(new Uri("http://localhost:5034"), url);
    }

    [Fact]
    public void Decide_Development_DoesNotOpen()
    {
        Assert.Null(BrowserLaunch.Decide(Urls, isDevelopment: true, enabled: true, interactive: true));
    }

    [Fact]
    public void Decide_Disabled_DoesNotOpen()
    {
        Assert.Null(BrowserLaunch.Decide(Urls, isDevelopment: false, enabled: false, interactive: true));
    }

    [Fact]
    public void Decide_NoInteractiveSession_DoesNotOpen()
    {
        Assert.Null(BrowserLaunch.Decide(Urls, isDevelopment: false, enabled: true, interactive: false));
    }

    [Fact]
    public void Decide_NoConfiguredAddress_DoesNotOpen()
    {
        Assert.Null(BrowserLaunch.Decide(null, isDevelopment: false, enabled: true, interactive: true));
    }
}
