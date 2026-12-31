using System.ComponentModel.DataAnnotations.Schema;

namespace Division_2_Item_Tracker.Models;

/// <summary>
/// A Division 2 item the user can collect, mirrored from the ProtoTrack wiki. Identity and active
/// state stay on the core row; details, classification, sync timestamps, and collection state live
/// in their own rows. The convenience members read through those rows for the services and pages.
/// </summary>
public sealed class Item
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Stable ProtoTrack reference id, for example <c>exotic-weapon-a30862a6566aafdb</c>.</summary>
    public required string SourceId { get; set; }

    public required string Name { get; set; }

    /// <summary>
    /// False when the item disappeared from the source. The row is kept so collection history
    /// survives a temporary removal.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// True when the item was added or edited in the app, or kept by the user. A refresh never
    /// overwrites, adopts, or proposes removing a user-owned item.
    /// </summary>
    public bool IsUserOwned { get; set; }

    public ItemDetail Details { get; set; } = new();

    public ItemClassification Classification { get; set; } = new();

    public ItemSyncState SyncState { get; set; } = new();

    public ItemCollection? Collection { get; set; }

    [NotMapped]
    public ItemRarity Rarity => CatalogLookup.ParseRarity(Classification.RarityId);

    [NotMapped]
    public ItemCategory Category => CatalogLookup.ParseCategory(Classification.CategoryId);

    [NotMapped]
    public string Slot => Classification.Slot;

    [NotMapped]
    public GearSlot? GearSlot => Classification.GearSlotId is { } gearSlotId
        ? CatalogLookup.ParseGearSlot(gearSlotId)
        : null;

    [NotMapped]
    public WeaponType? WeaponType => Classification.WeaponTypeId is { } weaponTypeId
        ? CatalogLookup.ParseWeaponType(weaponTypeId)
        : null;

    [NotMapped]
    public string BrandOrVariant => Details.Brand?.Key ?? string.Empty;

    [NotMapped]
    public string TalentName => Details.TalentName;

    [NotMapped]
    public string TalentDescription => Details.TalentDescription;

    [NotMapped]
    public string Attributes => Details.Attributes;

    [NotMapped]
    public string Acquisition => string.Join(
        " · ",
        Details.AcquisitionLinks
            .Select(link => link.Source?.Key)
            .Where(key => key is not null)
            .OrderBy(key => key, StringComparer.OrdinalIgnoreCase));

    [NotMapped]
    public string SourceUrl => Details.SourceUrl;

    [NotMapped]
    public DateTime FirstSeenUtc => SyncState.FirstSeenUtc;

    [NotMapped]
    public DateTime LastSyncedUtc => SyncState.LastSyncedUtc;

    /// <summary>When the user checked the item, or <c>null</c> when it is still missing.</summary>
    [NotMapped]
    public DateTime? CollectedUtc => Collection?.CollectedUtc;
}
