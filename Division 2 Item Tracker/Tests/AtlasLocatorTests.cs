using Division_2_Item_Tracker.Services.ProtoTrack;

namespace Division_2_Item_Tracker.Tests;

public sealed class AtlasLocatorTests
{
    private static readonly Uri PageUrl = new("https://prototrack.gg/exotic-gear.php");

    [Fact]
    public void Locate_RelativeVersionedCatalogUrl_ResolvesAgainstThePage()
    {
        const string html = """
                            <div id="wa-app" data-atlas="exotics" data-catalog="/assets/division2/division2-exotic-atlas.json?v=1795090716"></div>
                            """;

        AtlasReference reference = AtlasLocator.Locate(html, PageUrl);

        Assert.Equal(
            new Uri("https://prototrack.gg/assets/division2/division2-exotic-atlas.json?v=1795090716"),
            reference.CatalogUrl);
        Assert.Equal("exotics", reference.AtlasName);
    }

    [Fact]
    public void Locate_CatalogAttributeBeforeId_StillFindsTheAppElement()
    {
        const string html = """
                            <div data-catalog="/assets/division2/division2-named-gear-atlas.json?v=1" id="wa-app" data-atlas="named-gear"></div>
                            """;

        AtlasReference reference = AtlasLocator.Locate(html, new Uri("https://prototrack.gg/named-gear.php"));

        Assert.Equal(
            new Uri("https://prototrack.gg/assets/division2/division2-named-gear-atlas.json?v=1"),
            reference.CatalogUrl);
        Assert.Equal("named-gear", reference.AtlasName);
    }

    [Fact]
    public void Locate_AbsoluteCatalogUrl_IsKept()
    {
        const string html = """
                            <div id="wa-app" data-atlas="named-weapons" data-catalog="https://cdn.example.test/catalog.json"></div>
                            """;

        AtlasReference reference = AtlasLocator.Locate(html, PageUrl);

        Assert.Equal(new Uri("https://cdn.example.test/catalog.json"), reference.CatalogUrl);
    }

    [Fact]
    public void Locate_PageWithoutCatalogLink_ThrowsWithThePageUrl()
    {
        const string html = """<div id="wa-app" data-atlas="exotics"></div>""";

        InvalidDataException exception = Assert.Throws<InvalidDataException>(() => AtlasLocator.Locate(html, PageUrl));

        Assert.Contains(PageUrl.ToString(), exception.Message);
    }

    [Fact]
    public void Locate_PageWithoutAppElement_ThrowsWithThePageUrl()
    {
        const string html = """<html><body>Nothing here</body></html>""";

        InvalidDataException exception = Assert.Throws<InvalidDataException>(() => AtlasLocator.Locate(html, PageUrl));

        Assert.Contains(PageUrl.ToString(), exception.Message);
    }
}
