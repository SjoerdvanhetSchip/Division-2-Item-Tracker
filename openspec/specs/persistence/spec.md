# persistence Specification

## Purpose

Defines how the local SQLite schema is created and upgraded over time, including databases created
before migrations existed, so catalog and collection data survive schema changes.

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
