# Proposal

## Why

The `Items` table has grown into a wide row that mixes item identity, display details, slot
classification, sync bookkeeping, and the user's collection state. That makes every catalog refresh
write across concerns it should not own, duplicates rarity and category labels as strings, and ties
identity to SQLite's integer autoincrement: an id that can differ after a copy, merge, or restore.
The database should give every persisted entity a stable GUID identity and keep one table per
concern before more features build on it.

## What Changes

- **BREAKING**: replace every integer and natural primary key with a GUID primary key: items,
  collection records, rarity/category/gear-slot/weapon-type lookups, the catalog sync singleton,
  gear-mod targets, and gear-mod copies. New ids are version 7 GUIDs; seeded and migrated ids are
  deterministic so existing references and copy order survive.
- **BREAKING**: normalize the item catalog into focused tables: item identity, 1:1 details, 1:1
  classification, 1:1 sync timestamps, and collection state. `Items` keeps only identity, name, and
  active state.
- Store collection as `ItemCollections`, keyed by the item's GUID id and carrying a required
  collection timestamp. Checking creates or updates the row; unchecking deletes it; an uncollected
  item has no row.
- Add lookup tables for rarity, category, gear slot, and weapon type. Each lookup has a fixed GUID, a
  unique stable key matching the existing C# vocabulary (`Exotic`, `Gear`, `LightMachineGun`, and so
  on), and a sort order. The C# enums remain the in-app vocabulary.
- Give gear-mod targets a GUID primary key while keeping `ModKey` unique, and switch gear-mod copies
  to a GUID primary key. A migrated copy id stays in collected order, so the copy editor order does
  not change.
- Add one data-preserving EF Core migration that maps the current schema into the normalized schema
  without losing item data, collection timestamps, first-seen timestamps, deactivated items,
  gear-mod targets, copies, rolls, or copy order. Rolling back is not data-safe and SHALL fail
  loudly rather than reassign identities.
- Update the services, checklist, tests, and documentation to the new model, and record the GUID
  identity and narrow-table conventions in `styleguide.md` and `AGENTS.md`.

Out of scope: new user-facing item or mod features, changes to the ProtoTrack source boundary,
authentication or multi-user state, the portable-publish work, and a browser-storage rewrite.

## Capabilities

### New Capabilities

None. The normalized schema and GUID identity strengthen existing persistence, collection, and
catalog-sync behavior rather than adding a new capability.

### Modified Capabilities

- `persistence`: entity identity becomes GUID everywhere, the item schema becomes normalized, the
  migration must preserve all stored state, and rollback fails loudly.
- `collection`: collection state moves to its own row keyed by the item id; checking inserts or
  updates it, unchecking deletes it, and uncollected items have no row.
- `catalog-sync`: refreshes write the normalized catalog tables while preserving the collection
  record and first-seen timestamp, including when a source rename adopts an existing item.

## Impact

- `Division 2 Item Tracker/Models/`: `Item` splits into core, detail, classification, sync-state, and
  collection types; new lookup types; GUID ids on `CatalogSyncState`, `GearModTarget`, and
  `GearModCopy`; new id and lookup helpers.
- `Division 2 Item Tracker/Data/ItemTrackerDbContext.cs`, the model snapshot, and a new
  data-preserving migration under `Data/Migrations/`. `DatabaseInitializer` keeps baselining
  pre-migration databases; tests cover the normalized chain.
- `Division 2 Item Tracker/Services/`: `ItemCatalogService`, `CatalogSyncService`, and
  `GearModService` map GUID ids, collection records, and lookup references; filtering, grouping,
  dashboard summaries, and gear-mod states keep their current behavior.
- `Division 2 Item Tracker/Pages/Items.razor` uses GUID keys and DOM ids and the normalized
  collection access; other pages keep their behavior.
- `Division 2 Item Tracker/Tests/`: item builders, collection and sync tests, gear-mod id tests, and
  schema/migration/baseline tests move to GUIDs and the normalized tables.
- `styleguide.md`, `AGENTS.md`, `doc.md`, and `README.md` describe the identity convention, the
  normalized tables, and the migration's preservation and rollback behavior.
