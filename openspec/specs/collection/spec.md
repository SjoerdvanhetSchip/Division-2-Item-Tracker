# collection Specification

## Purpose

Defines how the application reads the active catalog and stores what the user has collected. One
row per item carries both the catalog fields and the collection timestamp, so the checklist can
render and update collection state without a separate table.

## Requirements

### Requirement: Active catalog read
The system SHALL return only active items from the stored catalog, ordered by rarity, then
category, then slot, then name.

#### Scenario: Inactive item stored
- **WHEN** the catalog contains an inactive item
- **THEN** the read returns only the active items

#### Scenario: Ordered catalog
- **WHEN** several active items are stored
- **THEN** the read orders them by rarity, category, slot, and name

### Requirement: Collection check
Checking an item SHALL store the current UTC time from `TimeProvider` in `CollectedUtc` and return
that timestamp.

#### Scenario: User checks an item
- **WHEN** the user checks an item
- **THEN** the stored `CollectedUtc` is the current UTC time

### Requirement: Collection uncheck
Unchecking an item SHALL set `CollectedUtc` to null and return null.

#### Scenario: User unchecks an item
- **WHEN** the user unchecks a collected item
- **THEN** the stored `CollectedUtc` becomes null

### Requirement: Unknown item
Setting collection state for an unknown item id SHALL throw an `InvalidOperationException` that
includes the id.

#### Scenario: Item id is not stored
- **WHEN** the user toggles an item that is not in the catalog
- **THEN** the update fails with an error that includes the id

### Requirement: Sync state read
Reading the sync state SHALL return the stored singleton state, or an empty default state when none
is stored.

#### Scenario: First run
- **WHEN** no sync state row exists
- **THEN** the read returns an empty state instead of null
