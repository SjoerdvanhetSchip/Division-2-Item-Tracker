namespace Division_2_Item_Tracker.Models;

/// <summary>One brand or weapon variant key shared by items.</summary>
public sealed class ItemBrand
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Brand or variant spelling as shown on ProtoTrack.</summary>
    public required string Key { get; set; }
}
