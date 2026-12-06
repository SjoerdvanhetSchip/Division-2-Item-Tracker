# Design

## Context

See `proposal.md` for the motivation. The current schema has four tables:

- `Items` is a wide row: `Id` (integer autoincrement), `SourceId`, `Name`, `Rarity`, `Category`,
  `Slot`, `GearSlot`, `WeaponType`, `BrandOrVariant`, `TalentName`, `TalentDescription`,
  `Attributes`, `Acquisition`, `SourceUrl`, `IsActive`, `FirstSeenUtc`, `LastSyncedUtc`, and
  `CollectedUtc`.
- `SyncStates` is an integer singleton row (`CatalogSyncState.SingletonId = 1`).
- `GearModTargets` is keyed by the natural `ModKey` string.
- `GearModCopies` has an integer autoincrement `Id` and is displayed in `Id` order.

The migration chain is `InitialCreate`, `AddItemSlotClassification`, and `AddGearModTracking`.
`DatabaseInitializer` baselines a pre-migration database and then applies pending migrations. The
tests run every storage test through `Database.Migrate()` on an in-memory SQLite connection.

The repository-level `AGENTS.md` now states the database rules: every primary and foreign key is a
GUID, and tables stay narrow by splitting repeated values into referenced tables. This change makes
the existing schema follow those rules.

## Goals / Non-Goals

**Goals:**

- A GUID primary key on every persisted entity, with time-ordered ids for new rows and stable,
  deterministic ids for seeded and migrated rows.
- One table per concern: item identity, details, classification, per-item sync timestamps, and
  collection state.
- Lookup tables for rarity, category, gear slot, and weapon type, referenced by GUID.
- A single migration that preserves every stored value and every user-visible behavior.
- Clear, repeated tests for fresh databases, baselined legacy databases, and populated upgrades.

**Non-Goals:**

- Changing how ProtoTrack is fetched or parsed, or changing the item/mod feature set.
- Adding user accounts, shared state, soft deletes, or audit history.
- A reversible downgrade. GUID identity is not reconstructed once integer ids are gone.
- Reworking the gear-mod catalog into database rows; `GearModCatalog` remains code.
- The portable-publish work, which is a separate OpenSpec change.

## Final Schema

Every table below has a GUID primary key. Lookup rows use fixed GUIDs; item-owned 1:1 tables use the
owning item's GUID as their primary key and foreign key.

| Table | Columns | Key and indexes |
|-------|---------|-----------------|
| `ItemRarities` | `Id` GUID, `Key` text(16), `SortOrder` int | PK `Id`; unique `Key` |
| `ItemCategories` | `Id` GUID, `Key` text(16), `SortOrder` int | PK `Id`; unique `Key` |
| `GearSlots` | `Id` GUID, `Key` text(32), `SortOrder` int | PK `Id`; unique `Key` |
| `WeaponTypes` | `Id` GUID, `Key` text(32), `SortOrder` int | PK `Id`; unique `Key` |
| `Items` | `Id` GUID, `SourceId` text(80), `Name` text(200), `IsActive` bool | PK `Id`; unique `SourceId`; index `IsActive` |
| `ItemDetails` | `ItemId` GUID, `BrandOrVariant` text(200), `TalentName` text(200), `TalentDescription` text, `Attributes` text, `Acquisition` text, `SourceUrl` text(400) | PK/FK `ItemId`; cascade from `Items` |
| `ItemClassifications` | `ItemId` GUID, `RarityId` GUID, `CategoryId` GUID, `Slot` text(64), `GearSlotId` GUID nullable, `WeaponTypeId` GUID nullable | PK/FK `ItemId`; FKs to the four lookups; cascade from `Items`; index `(CategoryId, GearSlotId, WeaponTypeId)` |
| `ItemSyncStates` | `ItemId` GUID, `FirstSeenUtc`, `LastSyncedUtc` | PK/FK `ItemId`; cascade from `Items` |
| `ItemCollections` | `ItemId` GUID, `CollectedUtc` required | PK/FK `ItemId`; cascade from `Items`; no row for an uncollected item |
| `SyncStates` | `Id` GUID, `LastSuccessfulSyncUtc`, `LastAttemptUtc`, `LastError` text(1000), `ItemCount` int | PK `Id`; one row with the fixed `CatalogSyncState.SingletonId` |
| `GearModTargets` | `Id` GUID, `ModKey` text(64), `WantedCount` int | PK `Id`; unique `ModKey` |
| `GearModCopies` | `Id` GUID, `ModKey` text(64), `Value` real, `CollectedUtc` | PK `Id`; index `ModKey` |

`Items` keeps the catalog identity and active flag. Display text, classification, sync timestamps,
and collection each get their own row so a refresh can update the catalog without touching
collection state and the schema no longer repeats rarity or category labels in every item row.

### Lookup values

The lookup keys are the current C# enum names, so the vocabulary stays invariant and the existing
`GearSlotVocabulary`, `WeaponTypeVocabulary`, and `ItemCategoryVocabulary` rules remain the source
of truth for parsing and ordering. `SortOrder` repeats the current vocabulary rank.

| Lookup | Keys, in sort order |
|--------|---------------------|
| `ItemRarities` | `Exotic`, `Named` |
| `ItemCategories` | `Gear`, `Weapon`, `Other` |
| `GearSlots` | `Mask`, `Backpack`, `Chest`, `Gloves`, `Holster`, `Kneepads` |
| `WeaponTypes` | `LightMachineGun`, `AssaultRifle`, `SubmachineGun`, `Shotgun`, `MarksmanRifle`, `Rifle`, `Pistol` |

The fixed GUIDs live in one `CatalogLookup` helper (for example `01000000-0000-7000-8000-...`), are
seeded through EF Core `HasData`, and are used by the migration and the model builder. A test walks
every enum value and every lookup key to prove the mapping is complete in both directions.

The domain keeps the enums. `Item` remains the aggregate the services and pages use, with navigation
properties to the normalized rows and read-only convenience members (`Rarity`, `Category`, `Slot`,
`GearSlot`, `WeaponType`, detail text, `FirstSeenUtc`, `LastSyncedUtc`, `CollectedUtc`). That keeps
filtering, grouping, dashboard, and Razor markup centered on the same concepts while the storage is
normalized. The convenience members read through the navigation; writes go to the owning child row
so EF Core never sees an unmapped setter.

## Decisions

### GUID identity with version 7 for new rows

Every entity id is a `Guid`. New rows use `Guid.CreateVersion7()`, which embeds a millisecond
timestamp and keeps ids roughly creation-ordered while remaining globally unique. EF Core is
configured with `ValueGeneratedNever()` for these keys: the application assigns the id explicitly,
so SQLite never invents one and tests can control identity.

Seeded lookups and the sync singleton use documented constants. Migrated rows use deterministic
GUIDs that are stable across repeated upgrades and restarts. This avoids random identities in a
migration and makes a failed migration easy to diagnose.

Rejected alternatives:

- **Keep integer ids and add GUID public ids.** Two identities per row, more mapping code, and the
  database still depends on insertion order.
- **Use `Guid.NewGuid()` everywhere.** It is not time-ordered, which makes gear-mod copy order and
  debugging harder.
- **Let SQLite generate GUIDs.** SQLite has no GUID type or ordered GUID generator; the value would
  be random text and harder to test.

### Collection as an optional 1:1 record

`ItemCollections` uses `ItemId` as its PK/FK and makes `CollectedUtc` non-null. Checking an item
inserts the row when it is missing and updates the timestamp when it exists; unchecking deletes it.
The alternative of one row per item with a nullable timestamp was rejected because it stores an
"uncollected" fact for every item and makes the schema lie about optional state. The item id is
already unique, so no separate collection id is needed; a 1:1 table keyed by the item is a GUID
primary key in its own right.

### Keep the existing migration chain and add a normalization migration

The applied migrations are not edited. A fresh database runs the original chain and then the
normalization migration; a pre-migration database is still baselined by `DatabaseInitializer` and
then runs the whole chain. Updating `InitialCreate` in place would break every database that already
records it as applied.

The normalization migration rebuilds the affected tables in a transaction:

1. Create and seed the four lookup tables.
2. Create the normalized tables and copy rows from the legacy tables with explicit SQL, using
   deterministic GUID expressions for item and gear-mod identities. Do not use `INSERT OR IGNORE`:
   a lookup or constraint failure must abort the migration.
3. Copy collection state only where the old `CollectedUtc` is not null. Copy `FirstSeenUtc` and
   `LastSyncedUtc` into `ItemSyncStates`, including for inactive items.
4. Copy the sync singleton to the fixed `CatalogSyncState.SingletonId`; copy every gear-mod target
   and copy, including keys no longer in the code catalog.
5. Drop the legacy tables and recreate the final indexes.

SQLite cannot change a primary key in place, so the migration uses temporary/legacy table names and
rebuilds rather than `ALTER COLUMN`. Foreign-key checks are enforced again before commit. The exact
EF Core operations are implementation detail; the requirement is a data-preserving rebuild.

### Deterministic migration ids

The migration uses fixed-width, table-specific GUIDs that sort before future version 7 ids:

- Items: `00000001-0000-7000-8000-` + the old integer id as a 12-digit decimal.
- Gear-mod copies: `00000002-0000-7000-8000-` + the old integer id as a 12-digit decimal.
- Gear-mod targets: `00000003-0000-7000-8000-` + a row number ordered by `ModKey`.
- The sync singleton: `00000004-0000-7000-8000-000000000001`.

The zero-padded suffixes keep `ORDER BY Id` equal to the old integer order. Because the first
segment is lower than the timestamp segment of any version 7 id created now or later, migrated
copies sort before newly added copies and the existing copy-editor order survives. This is why
`GearModCopies` does not need a separate position column. Lookup and sync constants use their own
fixed segments documented beside the seed data.

Every GUID key is stored as canonical lowercase text (`TEXT` in SQLite), so the prefix and suffix
comparisons above are the order SQLite sees. The model configuration makes that explicit instead of
relying on a provider default.

### Rollback deliberately fails

`Down` throws a clear exception explaining that the pre-upgrade backup must be restored. Mapping
GUIDs back to integers would either collide, reorder gear-mod copies, or silently move collection
state, and none of those is acceptable for a data-preserving change. The old application version can
only read the old schema from a backup; this is recorded in the migration error and the docs.

### Service and page impact

- `ItemCatalogService` loads the aggregate with `Details`, `Classification` and its lookups,
  `SyncState`, and optional `Collection`; it orders by lookup sort order, raw slot, and name, and
  keeps the existing read contract. `SetCollectedAsync` takes a `Guid`, inserts or updates the
  collection row, deletes it on uncheck, and throws for an unknown id.
- `CatalogSyncService` builds its `SourceId` and normalized-name indexes from the aggregate, writes
  core, detail, classification, and sync rows, and never writes `ItemCollections` except when adding
  a new item (which starts with no collection row). It uses `CatalogLookup` to map entry enums to
  lookup ids and keeps adoption and deactivation behavior unchanged.
- `GearModService` looks up targets by `ModKey` and writes their GUID ids; copies use GUID ids and
  remain ordered by `Id`. The service still enforces one to three copies and code-catalog keys.
- `Items.razor` keeps using `item.Id` for `@key`, DOM ids, and the toggle, now as a GUID; the other
  pages work through the unchanged aggregate surface. No JS interop parses an item id.
- Tests replace integer item/copy ids with GUIDs, update schema assertions to the normalized tables,
  and add upgrade tests for a populated pre-migration database and for the baseline path.

## Risks / Trade-offs

- **Migration complexity.** Rebuilding several tables is the riskiest part; tests must create a
  populated legacy database, run the real migration chain, and compare every value, including
  collection timestamps, first-seen timestamps, inactive rows, and copy order.
- **More joins for a tiny catalog.** The app has 264 items, so the join cost is irrelevant; the
  clarity and refresh safety are worth it.
- **Lookup drift.** A new enum value without a lookup would break inserts. A vocabulary test and a
  startup/migration check catch the mismatch early.
- **GUID ordering.** Version 7 is time-ordered at millisecond precision; migrated ids use an
  explicitly lower prefix. A future feature that needs a strict user-defined order should add an
  explicit sort column rather than rely on ids.
- **No downgrade.** A user who needs the old version must restore the backup. This is documented in
  the migration error and the docs instead of pretending a lossy rollback is safe.
- **Old binaries cannot read the new database.** This is an intentional breaking schema change; the
  pre-migration database is the rollback artifact.
- **The portable-publish change assumes no schema change.** Its rollback note only holds while the
  schema is unchanged. Once both changes land, moving the database back to an older executable
  requires a pre-upgrade backup, so the publish documentation must say so.
- **Existing `itemtracker.db` files.** The baseline path remains unchanged, and the normalization
  migration runs after it. Deleting the database is never a migration strategy because it would lose
  collection state.

## Migration Plan

1. Add the GUID/lookup/domain model and the EF Core mapping without changing the applied migrations.
2. Add the normalization migration after `AddGearModTracking`, including the data copy and a
   deliberately failing `Down`.
3. Run the suite against a fresh database and against a legacy database populated with items,
   collection timestamps, inactive items, targets, and copies in a known order.
4. Update the services, page, and tests; run the app from source and verify the checklist, filters,
   dashboard, and gear-mod page against the existing database.
5. Document the convention, schema, backup requirement, and rollback behavior. Archive only after
   the change is implemented and verified.

Rollback for the user: stop the app, restore the pre-upgrade `itemtracker.db` backup, and run the old
version. The new version does not offer an in-place downgrade.
