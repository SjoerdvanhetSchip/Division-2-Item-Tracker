namespace Division_2_Item_Tracker.Models;

/// <summary>One acquisition source title shared by items.</summary>
public sealed class AcquisitionSource
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Source title as shown on ProtoTrack or entered by the user.</summary>
    public required string Key { get; set; }
}
