namespace Division_2_Item_Tracker.Services.ProtoTrack;

/// <summary>Where the catalog comes from and how often it is refreshed.</summary>
public sealed class CatalogOptions
{
    public const string SectionName = "Catalog";

    public string BaseAddress { get; set; } = "https://prototrack.gg/";

    /// <summary>Age after which the stored catalog is refreshed on startup.</summary>
    public double RefreshIntervalHours { get; set; } = 24;

    /// <summary>
    /// Wiki pages that together hold every exotic and named item. Defaults live in
    /// <see cref="ProtoTrackCatalogSource"/>; a populated default here would be appended to by
    /// configuration binding.
    /// </summary>
    public string[] Sources { get; set; } = [];
}
