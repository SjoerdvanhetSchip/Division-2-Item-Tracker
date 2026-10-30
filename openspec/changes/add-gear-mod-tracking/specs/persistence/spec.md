# Spec Delta

## ADDED Requirements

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
