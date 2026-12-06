# Spec Delta

## ADDED Requirements

### Requirement: Collection record per collected item
Collection state SHALL live in its own table keyed by the item's GUID id with a required collection timestamp. There SHALL be at most one record per item, and an item SHALL have a record only while it is collected.

#### Scenario: First check creates a record
- **WHEN** an uncollected item is checked
- **THEN** one collection record exists for it with the current timestamp

#### Scenario: Record is not duplicated
- **WHEN** an already collected item is checked again
- **THEN** it still has exactly one collection record

#### Scenario: Catalog read includes collection state
- **WHEN** the active catalog is read
- **THEN** each item exposes its collection timestamp when it has a record and no timestamp when it has none

## MODIFIED Requirements

### Requirement: Collection check
Checking an item SHALL create its collection record, or update the existing record, with the current UTC time from `TimeProvider`, and SHALL return that timestamp. Checking one item SHALL NOT change another item's collection state.

#### Scenario: User checks an item
- **WHEN** the user checks an item
- **THEN** its collection record stores the current UTC time and that time is returned

#### Scenario: Another item is unaffected
- **WHEN** the user checks one item while other items are collected
- **THEN** the other collection timestamps are unchanged

### Requirement: Collection uncheck
Unchecking an item SHALL remove its collection record and return null. Unchecking an item with no collection record SHALL return null without changing any stored state.

#### Scenario: User unchecks an item
- **WHEN** the user unchecks a collected item
- **THEN** its collection record is removed and the returned timestamp is null

#### Scenario: Item was not collected
- **WHEN** the user unchecks an item that has no collection record
- **THEN** the operation returns null and no row is written
