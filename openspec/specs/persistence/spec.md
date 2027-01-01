# persistence Specification

## Purpose

Defines how the local SQLite schema is created and upgraded over time, including databases created
before migrations existed, so catalog, collection, and gear-mod data survive schema changes.

## Requirements

### Requirement: Migrations at startup
The system SHALL create and upgrade the database by applying versioned schema migrations at startup.
It SHALL NOT create the schema implicitly, and it SHALL apply pending migrations before the
application serves requests.

#### Scenario: Fresh database
- **WHEN** the application starts and no database file exists
- **THEN** it creates the file and applies every migration before serving requests

#### Scenario: Up-to-date database
- **WHEN** the application starts and every migration is already applied
- **THEN** it starts without changing the schema

### Requirement: Baseline a pre-migration database
When the database already contains the application tables but has no migration history, the system
SHALL record the initial schema as applied and then apply the pending migrations. It SHALL NOT drop,
recreate, or empty the existing tables.

#### Scenario: Database created by the previous version
- **WHEN** an `itemtracker.db` created without migrations is opened
- **THEN** its items and collection timestamps are kept and the pending migrations are applied

### Requirement: Type backfill
The migration that adds the slot/type classification SHALL fill it for every stored item from the
stored slot text and category. A text recognized in the item's category vocabulary SHALL become the
matching gear slot or weapon type; any other text SHALL leave the type empty and the stored slot
text unchanged.

#### Scenario: Known stored gear slot
- **WHEN** an item stored with category Gear and slot text `Chest` is upgraded
- **THEN** its gear slot is chest

#### Scenario: Known stored weapon type
- **WHEN** an item stored with category Weapon and slot text `Assault Rifle` is upgraded
- **THEN** its weapon type is assault rifle

#### Scenario: Unknown stored type
- **WHEN** an item's slot text is not in its category vocabulary
- **THEN** both type fields are empty and its slot text is unchanged

### Requirement: Collection state survives the upgrade
Upgrading the schema SHALL NOT change any item's collection timestamp or first-seen timestamp. A collected item SHALL keep its collection row, and an uncollected item SHALL gain no collection row.

#### Scenario: Collected item is upgraded
- **WHEN** a collected item is present while the normalization migration runs
- **THEN** it is still collected with the same timestamp

#### Scenario: Uncollected item is upgraded
- **WHEN** an uncollected item is present while the normalization migration runs
- **THEN** it has no collection row

#### Scenario: First-seen timestamp is upgraded
- **WHEN** any item is present while the normalization migration runs
- **THEN** its first-seen timestamp is unchanged

### Requirement: Migration failure is loud
When a migration fails, the system SHALL stop startup and report the error. It SHALL NOT continue
with a partially upgraded schema.

#### Scenario: Migration throws
- **WHEN** a migration fails while the application starts
- **THEN** startup fails with an error that identifies the failure

### Requirement: Gear-mod schema
The schema SHALL gain a target table and a copy table for gear mods through a versioned migration.
The target table SHALL hold one row per mod key with its wanted count. The copy table SHALL hold one
row per collected copy with its mod key, roll, and collection timestamp. The migration SHALL NOT
change the item table, the sync-state table, or the baseline logic for a database created before
migrations existed.

#### Scenario: Fresh database
- **WHEN** the application starts with no database file
- **THEN** the gear-mod tables are created by the migration chain before the application serves requests

#### Scenario: Existing database
- **WHEN** an existing database is upgraded
- **THEN** the gear-mod tables are added and every item keeps its data

### Requirement: Gear-mod state survives
Applying the gear-mod migration and restarting the application SHALL preserve every stored wanted
count and collected copy. A mod definition removed from the code catalog SHALL NOT delete its stored
target or copies.

#### Scenario: Collection survives the upgrade
- **WHEN** a collected item and stored gear-mod state are present while the migration runs
- **THEN** the item collection timestamp, the wanted counts, and the copies are unchanged

#### Scenario: Restart
- **WHEN** the application restarts
- **THEN** the wanted counts and copy rolls read back exactly as they were stored

#### Scenario: Definition removed from code
- **WHEN** a mod is removed from the code catalog
- **THEN** its target and copy rows remain in the database

### Requirement: GUID entity identity
Every persisted entity SHALL use a GUID primary key. New identities SHALL be time-ordered version 7 GUIDs, while seeded and migrated identities SHALL be deterministic and stable across upgrades. An identity SHALL NOT be an integer, an autoincrement value, or an identity reused after deletion.

#### Scenario: New entity
- **WHEN** an item, sync state, gear-mod target, gear-mod copy, or collection record is inserted without an id
- **THEN** its stored primary key is a non-empty version 7 GUID

#### Scenario: Existing identity
- **WHEN** a database is upgraded and then opened again
- **THEN** every migrated entity keeps the GUID assigned by the migration

#### Scenario: Seeded lookup
- **WHEN** a fresh database is created
- **THEN** every rarity, category, gear slot, and weapon type lookup has its documented fixed GUID

#### Scenario: No integer identity
- **WHEN** the schema is inspected after the upgrade
- **THEN** no primary key is an integer autoincrement column

### Requirement: Normalized catalog tables
Item identity, display details, classification, per-item sync timestamps, and collection state SHALL be stored in separate tables. Each item SHALL have one core row and one row in each required 1:1 table, while collection state SHALL be optional. Rarity, category, gear slot, and weapon type SHALL be lookup rows referenced by GUID, each with a unique stable key and a sort order.

#### Scenario: One row per concern
- **WHEN** an item is stored
- **THEN** its name and active flag are in the core row, its display text is in the details row, its slot data is in the classification row, and its timestamps are in the sync row

#### Scenario: Lookup reference
- **WHEN** an item is exotic, in the Gear category, and in the Mask slot
- **THEN** its classification references the Exotic, Gear, and Mask lookup rows

#### Scenario: Unknown type
- **WHEN** an item's raw slot text is not in the category vocabulary
- **THEN** its gear-slot and weapon-type references are empty and the raw slot text is kept

#### Scenario: Deactivated item
- **WHEN** an item disappears from the source
- **THEN** its core row and 1:1 rows are kept with the active flag cleared

### Requirement: Collection row shape
The collection table SHALL use the item id as its GUID primary key and SHALL store a non-null collection timestamp. It SHALL contain a row only for a collected item, with at most one row per item.

#### Scenario: Collected item
- **WHEN** an item is collected
- **THEN** exactly one collection row exists for its GUID with a non-null timestamp

#### Scenario: Uncollected item
- **WHEN** an item has never been collected or has been unchecked
- **THEN** no collection row exists for its GUID

#### Scenario: Timestamp is required
- **WHEN** the collection table is written
- **THEN** a row without a collection timestamp is rejected

### Requirement: Data-preserving normalized migration
Upgrading SHALL map every stored item, collection timestamp, first-seen timestamp, active flag, gear-mod target, and gear-mod copy into the normalized schema without loss. A collected item SHALL keep its collection timestamp, an uncollected item SHALL gain no collection row, and gear-mod copy order SHALL survive the id change. The migration SHALL fail loudly rather than drop or recreate data when a row cannot be mapped.

#### Scenario: Collected item is migrated
- **WHEN** an item with a collection timestamp is upgraded
- **THEN** its collection row keeps the same timestamp

#### Scenario: Uncollected item is migrated
- **WHEN** an item without a collection timestamp is upgraded
- **THEN** it has no collection row after the upgrade

#### Scenario: Inactive item is migrated
- **WHEN** an inactive item is upgraded
- **THEN** it remains inactive and keeps its details, classification, and first-seen timestamp

#### Scenario: Gear-mod copies keep their order
- **WHEN** a mod has copies added in an order
- **THEN** the migrated copies are read back in that same order

#### Scenario: Retired gear mod is migrated
- **WHEN** a target or copy references a mod key no longer in the code catalog
- **THEN** the row is migrated and remains hidden by the application

#### Scenario: Mapping fails
- **WHEN** a stored row cannot be mapped into the normalized schema
- **THEN** the migration fails and startup reports the error instead of discarding the row

### Requirement: Downgrade is not data-safe
Rolling back the normalized migration SHALL fail with an error that says recovery requires a database backup. It SHALL NOT map GUIDs back to integers, reuse old identities, or discard data.

#### Scenario: Rollback attempted
- **WHEN** the normalized migration is rolled back
- **THEN** the rollback fails with an error that points to restoring a backup

#### Scenario: Backup restored
- **WHEN** the pre-upgrade database backup is restored
- **THEN** the previous application version reads its original data

### Requirement: User ownership and pending removals storage

The item core table SHALL carry an `IsUserOwned` flag, false by default, set when an item is added,
edited, or kept by the user. Pending removals SHALL be stored in their own table keyed by the item's
GUID with the UTC time the removal was detected. Every primary and foreign key SHALL remain a GUID,
and a schema change SHALL be a new EF Core migration that preserves existing items, details,
classification, sync state, and collection rows.

#### Scenario: Fresh or upgraded database

- **WHEN** the application starts on a fresh or existing database
- **THEN** `IsUserOwned` and the pending-removals table exist and all stored state is preserved

#### Scenario: Pending removal persists

- **WHEN** a pending removal is recorded and the application restarts
- **THEN** the pending removal is still present

### Requirement: Hidden acquisition preference

The hidden acquisition sources and the always-available acquisition sources SHALL be stored in
per-browser preference cookies under the `d2it.` prefix, using the same cookie and request-to-circuit
mechanism as the other preferences. A missing or unreadable cookie SHALL mean an empty set.

#### Scenario: Preference survives reload

- **WHEN** the user hides or marks always-available sources and reloads the settings or checklist page
- **THEN** those classifications are still applied

### Requirement: Brand lookup table

Brand or variant values SHALL be stored in a GUID-keyed lookup table with a unique `(CategoryId,
Key)` pair, where `CategoryId` references the Gear or Weapon category lookup. An item's brand SHALL
reference a brand row whose category equals the item's category, and `Item.BrandOrVariant` SHALL
expose the key as a read-only convenience member so display and search stay unchanged. Migrated brand
identifiers SHALL be deterministic and distinguished by category.

#### Scenario: Same text in both categories

- **WHEN** a Gear brand and a Weapon variant share the same text
- **THEN** two lookup rows exist, each with its own category and GUID

#### Scenario: Shared brand

- **WHEN** several items in the same category share a brand
- **THEN** one lookup row is shared by all of them through their foreign keys

#### Scenario: Upgrade preserves brands

- **WHEN** an existing database is upgraded
- **THEN** each brand row gets the category of the items using it and every item keeps the same displayed brand

### Requirement: Acquisition source lookup table

Acquisition source titles SHALL be stored in a GUID-keyed lookup table with a unique stable key
populated from ProtoTrack, and linked to items through a narrow table with a GUID primary key and
GUID foreign keys so an item can have several sources. `Item.Acquisition` SHALL expose the
`" · "`-joined source titles as a read-only convenience member so search, filtering, and hidden
sources stay unchanged. Migrated identifiers SHALL be deterministic.

#### Scenario: Item with two sources

- **WHEN** an item has two acquisition sources
- **THEN** two link rows connect it to two acquisition-source lookup rows

#### Scenario: Upgrade preserves acquisition

- **WHEN** an existing database is upgraded
- **THEN** existing acquisition titles become lookup rows and every item keeps the same displayed sources

### Requirement: Perfect variant flag

The item details SHALL carry a `HasPerfectVariant` boolean, false by default. On insert from
ProtoTrack it SHALL be initialized true when the talent name starts with `Perfect ` (case-insensitive)
and false otherwise. Once the user sets it in the editor, a refresh SHALL NOT overwrite it.

#### Scenario: Perfect talent name

- **WHEN** an item with talent `Perfect Skill Haste` is inserted from the source
- **THEN** its perfect-variant flag is true

#### Scenario: Standard talent name

- **WHEN** an item with talent `Skill Haste` is inserted from the source
- **THEN** its perfect-variant flag is false

#### Scenario: User overrides the flag

- **WHEN** the user ticks or unticks the flag and a refresh runs
- **THEN** the chosen value remains
