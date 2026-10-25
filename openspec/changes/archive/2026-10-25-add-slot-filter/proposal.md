# Proposal

## Why

The checklist can filter by rarity and category, but not by the slot or type an item occupies. The
slot is only reachable by typing into the search box, so browsing "all chest pieces" or "all assault
rifles" means knowing the exact wording. A flat slot list also hides the real structure: Gear and
Weapons are the main slots, and Mask, Chest, Assault Rifle, and LMG sit underneath them.

## What Changes

- Split the taxonomy into two levels:
  - **Category** (main slot): Gear, Weapons, and **Other**.
  - **Slot/type** (sub-split): `GearSlot` (Mask, Backpack, Chest, Gloves, Holster, Kneepads) and
    `WeaponType` (Pistol, SMG, Assault Rifle, LMG, Rifle, Shotgun, Marksman Rifle).
- Add a **Slot/type** filter to `/items`, next to rarity and category. Its options follow the
  selected category, and a selection that no longer applies is cleared when the category changes.
- Keep the raw slot text on the item for display and search. Classify it into the matching
  `GearSlot` or `WeaponType`; a known category with an unrecognized type keeps the raw text and has
  no specific type.
- Classify an item whose Gear/Weapon category cannot be determined as **Other** instead of dropping
  it, while still failing a page that yields no recognized Gear/Weapon item.
- Show an **Other** summary on the home page only when at least one active item is in Other.
- **BREAKING (storage):** adopt EF Core migrations instead of `Database.EnsureCreated()`. Two
  nullable classification columns are added and backfilled from the stored category and slot text.
  An existing `itemtracker.db` is baselined, so collection timestamps survive the upgrade.

## Capabilities

### New Capabilities

- `persistence`: how the SQLite schema is created and upgraded — migrations, baselining a database
  created by `EnsureCreated`, and the one-time slot/type backfill.

### Modified Capabilities

- `checklist`: category gains Other, and a slot/type filter narrows by the selected category.
- `catalog-source`: category falls back to Other, the all-Other page guard, and slot/type
  classification within the category.
- `catalog-sync`: stores and compares the category, gear slot, weapon type, and raw slot text.
- `dashboard`: shows an Other summary when the category is not empty.

## Impact

- `Models/`: `ItemCategory` gains Other; new `GearSlot` and `WeaponType` enums with their
  vocabularies; `Item` and `CatalogEntry` gain nullable `GearSlot` and `WeaponType`; `Slot` stays the
  raw text.
- `Services/ProtoTrack/`: the parser classifies the type within the category, keeps unknown-category
  items as Other, and the source rejects a page with no recognized category.
- `Services/CatalogSyncService.cs`: writes and compares the two classifications.
- `Data/`: `ItemTrackerDbContext` maps the nullable columns and index; `Data/Migrations/` is added.
- `Program.cs`: `Database.MigrateAsync()` replaces `EnsureCreatedAsync()`, with a baseline step for
  databases created before migrations existed.
- `Pages/Items.razor`: category includes Other, plus the cascading slot/type select.
- `Pages/Home.razor`: the conditional Other summary.
- `Tests/`: vocabularies, parser classification (known, unknown, mismatched, Other), sync storage,
  the extracted filter rules, and the migration backfill.
- `doc.md`: resolves the schema-evolution open question and documents the two-level taxonomy;
  `AGENTS.md`, `README.md`, and `openspec/config.yaml` follow.
