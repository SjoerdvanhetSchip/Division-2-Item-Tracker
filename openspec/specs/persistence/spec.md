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
Upgrading the schema SHALL NOT change any item's collection timestamp or first-seen timestamp.

#### Scenario: Collected item is upgraded
- **WHEN** a collected item is present while the slot/type migration runs
- **THEN** it is still collected with the same timestamp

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
