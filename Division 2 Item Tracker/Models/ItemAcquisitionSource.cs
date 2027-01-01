namespace Division_2_Item_Tracker.Models;

/// <summary>Links one item to one acquisition source.</summary>
public sealed class ItemAcquisitionSource
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public Guid ItemId { get; set; }

    public Guid AcquisitionSourceId { get; set; }

    public AcquisitionSource? Source { get; set; }
}
