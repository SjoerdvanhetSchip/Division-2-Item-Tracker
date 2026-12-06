namespace Division_2_Item_Tracker.Models;

/// <summary>The display text of one item, kept apart from its identity, classification, and state.</summary>
public sealed class ItemDetail
{
    public Guid ItemId { get; set; }

    /// <summary>Brand for named gear, base weapon variant for weapons.</summary>
    public string BrandOrVariant { get; set; } = string.Empty;

    public string TalentName { get; set; } = string.Empty;

    public string TalentDescription { get; set; } = string.Empty;

    /// <summary>Attribute summary as shown on the wiki, joined with <c> · </c>.</summary>
    public string Attributes { get; set; } = string.Empty;

    public string Acquisition { get; set; } = string.Empty;

    public string SourceUrl { get; set; } = string.Empty;
}
