namespace Division_2_Item_Tracker.Models;

/// <summary>One seeded lookup row: a fixed id, the enum name as its stable key, and its display order.</summary>
public sealed record CatalogLookupEntry<T>(Guid Id, string Key, int SortOrder, T Value) where T : struct, Enum;

/// <summary>
/// The fixed identity of every catalog lookup. Keys are the enum names, so the stored vocabulary is
/// invariant, and the sort order repeats the vocabulary rank. Each table has its own id segment and
/// every id sorts before a version 7 id.
/// </summary>
public static class CatalogLookup
{
    public static IReadOnlyList<CatalogLookupEntry<ItemRarity>> Rarities { get; } =
    [
        new(new Guid("01000001-0000-7000-8000-000000000000"), nameof(ItemRarity.Exotic), 0, ItemRarity.Exotic),
        new(new Guid("01000001-0000-7000-8000-000000000001"), nameof(ItemRarity.Named), 1, ItemRarity.Named)
    ];

    public static IReadOnlyList<CatalogLookupEntry<ItemCategory>> Categories { get; } =
    [
        new(new Guid("01000002-0000-7000-8000-000000000000"), nameof(ItemCategory.Gear), 0, ItemCategory.Gear),
        new(new Guid("01000002-0000-7000-8000-000000000001"), nameof(ItemCategory.Weapon), 1, ItemCategory.Weapon),
        new(new Guid("01000002-0000-7000-8000-000000000002"), nameof(ItemCategory.Other), 2, ItemCategory.Other)
    ];

    public static IReadOnlyList<CatalogLookupEntry<GearSlot>> GearSlots { get; } =
    [
        new(new Guid("01000003-0000-7000-8000-000000000000"), nameof(GearSlot.Mask), 0, GearSlot.Mask),
        new(new Guid("01000003-0000-7000-8000-000000000001"), nameof(GearSlot.Backpack), 1, GearSlot.Backpack),
        new(new Guid("01000003-0000-7000-8000-000000000002"), nameof(GearSlot.Chest), 2, GearSlot.Chest),
        new(new Guid("01000003-0000-7000-8000-000000000003"), nameof(GearSlot.Gloves), 3, GearSlot.Gloves),
        new(new Guid("01000003-0000-7000-8000-000000000004"), nameof(GearSlot.Holster), 4, GearSlot.Holster),
        new(new Guid("01000003-0000-7000-8000-000000000005"), nameof(GearSlot.Kneepads), 5, GearSlot.Kneepads)
    ];

    public static IReadOnlyList<CatalogLookupEntry<WeaponType>> WeaponTypes { get; } =
    [
        new(new Guid("01000004-0000-7000-8000-000000000000"), nameof(WeaponType.LightMachineGun), 0, WeaponType.LightMachineGun),
        new(new Guid("01000004-0000-7000-8000-000000000001"), nameof(WeaponType.AssaultRifle), 1, WeaponType.AssaultRifle),
        new(new Guid("01000004-0000-7000-8000-000000000002"), nameof(WeaponType.SubmachineGun), 2, WeaponType.SubmachineGun),
        new(new Guid("01000004-0000-7000-8000-000000000003"), nameof(WeaponType.Shotgun), 3, WeaponType.Shotgun),
        new(new Guid("01000004-0000-7000-8000-000000000004"), nameof(WeaponType.MarksmanRifle), 4, WeaponType.MarksmanRifle),
        new(new Guid("01000004-0000-7000-8000-000000000005"), nameof(WeaponType.Rifle), 5, WeaponType.Rifle),
        new(new Guid("01000004-0000-7000-8000-000000000006"), nameof(WeaponType.Pistol), 6, WeaponType.Pistol)
    ];

    public static Guid RarityId(ItemRarity value) => Find(Rarities, value).Id;

    public static Guid CategoryId(ItemCategory value) => Find(Categories, value).Id;

    public static Guid GearSlotId(GearSlot value) => Find(GearSlots, value).Id;

    public static Guid WeaponTypeId(WeaponType value) => Find(WeaponTypes, value).Id;

    public static ItemRarity ParseRarity(string key) => Find(Rarities, key).Value;

    public static ItemCategory ParseCategory(string key) => Find(Categories, key).Value;

    public static GearSlot ParseGearSlot(string key) => Find(GearSlots, key).Value;

    public static WeaponType ParseWeaponType(string key) => Find(WeaponTypes, key).Value;

    public static ItemRarity ParseRarity(Guid id) => Find(Rarities, id).Value;

    public static ItemCategory ParseCategory(Guid id) => Find(Categories, id).Value;

    public static GearSlot ParseGearSlot(Guid id) => Find(GearSlots, id).Value;

    public static WeaponType ParseWeaponType(Guid id) => Find(WeaponTypes, id).Value;

    private static CatalogLookupEntry<T> Find<T>(IReadOnlyList<CatalogLookupEntry<T>> entries, T value)
        where T : struct, Enum =>
        entries.FirstOrDefault(entry => EqualityComparer<T>.Default.Equals(entry.Value, value))
        ?? throw new InvalidOperationException($"No lookup exists for {typeof(T).Name}.{value}.");

    private static CatalogLookupEntry<T> Find<T>(IReadOnlyList<CatalogLookupEntry<T>> entries, string key)
        where T : struct, Enum =>
        entries.FirstOrDefault(entry => string.Equals(entry.Key, key, StringComparison.Ordinal))
        ?? throw new InvalidOperationException($"No lookup exists for {typeof(T).Name} key '{key}'.");

    private static CatalogLookupEntry<T> Find<T>(IReadOnlyList<CatalogLookupEntry<T>> entries, Guid id)
        where T : struct, Enum =>
        entries.FirstOrDefault(entry => entry.Id == id)
        ?? throw new InvalidOperationException($"No lookup exists for {typeof(T).Name} id '{id}'.");
}
