# Spec Delta

## ADDED Requirements

### Requirement: Source identity adoption

Before inserting an entry whose `SourceId` is not stored, the system SHALL look for stored items
whose name matches by letters and digits only, case-insensitively, and whose category and rarity
equal the entry's. When exactly one stored item matches, the system SHALL update that row's
`SourceId` to the entry's id and apply the entry's catalog fields, preserving `CollectedUtc` and
`FirstSeenUtc`. When none or several match, the system SHALL insert a new row. An adopted row remains
active.

#### Scenario: Single name match adopts the row

- **WHEN** an entry's new `SourceId` is absent and one stored item has the same normalized name, category, and rarity
- **THEN** that stored row takes the new `SourceId`, keeps its collection timestamp, and counts as updated

#### Scenario: Punctuation and case differ

- **WHEN** the stored name differs from the atlas name only in case, apostrophes, or other punctuation
- **THEN** the name still matches and the row is adopted

#### Scenario: Inactive row returns under a new id

- **WHEN** the only match is an inactive stored item
- **THEN** the row is adopted, marked active, and keeps its collection timestamp

#### Scenario: Ambiguous name match

- **WHEN** several stored items match the normalized name, category, and rarity
- **THEN** the system inserts a new row and does not move collection state

#### Scenario: No name match

- **WHEN** no stored item matches the normalized name, category, and rarity
- **THEN** the system inserts a new row

## MODIFIED Requirements

### Requirement: Upsert catalog entries

The system SHALL add entries that are not stored and update the catalog columns of entries that are,
except that an entry with a new `SourceId` SHALL adopt a single matching stored row as described in
**Source identity adoption**. Every stored entry present in the source SHALL be marked active and
have `LastSyncedUtc` set to the refresh time.

#### Scenario: New item

- **WHEN** an entry's `SourceId` is not stored and no stored row is adopted
- **THEN** the system inserts it with `FirstSeenUtc` and `LastSyncedUtc` set to the refresh time

#### Scenario: Changed item

- **WHEN** a stored item's catalog fields differ from the source
- **THEN** the system overwrites those fields and updates `LastSyncedUtc`

#### Scenario: Adopted item

- **WHEN** an entry adopts a stored row under a new `SourceId`
- **THEN** the system updates that row and sets `LastSyncedUtc` to the refresh time

### Requirement: Deactivate missing items

The system SHALL mark previously active items that are absent from the source as inactive and SHALL
NOT delete them. An item whose `SourceId` was adopted by an incoming entry is present under its new
id and SHALL NOT be deactivated. An item that reappears SHALL be reactivated.

#### Scenario: Item removed from the source

- **WHEN** an active item's `SourceId` is absent from the fetched entries and no entry adopted it
- **THEN** the system sets `IsActive` to false and keeps the row

#### Scenario: Item returns to the source

- **WHEN** a stored inactive item's `SourceId` appears in the fetched entries again
- **THEN** the system sets `IsActive` to true

#### Scenario: Adopted item stays active

- **WHEN** a row takes a new `SourceId` during the refresh
- **THEN** the old id is not treated as a missing item and the adopted row stays active
