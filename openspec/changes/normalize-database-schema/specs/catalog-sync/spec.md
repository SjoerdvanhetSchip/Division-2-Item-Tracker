# Spec Delta

## MODIFIED Requirements

### Requirement: Source identity adoption
Before inserting an entry whose `SourceId` is not stored, the system SHALL look for stored items whose name matches by letters and digits only, case-insensitively, and whose category and rarity equal the entry's. When exactly one stored item matches, the system SHALL update that row's `SourceId` to the entry's id and apply the entry's catalog fields, preserving its collection record and first-seen timestamp. When none or several match, the system SHALL insert a new row. An adopted row remains active.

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

### Requirement: Upsert catalog entries
The system SHALL add entries that are not stored and update the catalog fields of entries that are, except that an entry with a new `SourceId` SHALL adopt a single matching stored row as described in **Source identity adoption**. Every stored entry present in the source SHALL be marked active and have its last-synced timestamp set to the refresh time.

#### Scenario: New item
- **WHEN** an entry's `SourceId` is not stored and no stored row is adopted
- **THEN** the system inserts it with first-seen and last-synced timestamps set to the refresh time

#### Scenario: Changed item
- **WHEN** a stored item's catalog fields differ from the source
- **THEN** the system overwrites those fields and updates the last-synced timestamp

#### Scenario: Adopted item
- **WHEN** an entry adopts a stored row under a new `SourceId`
- **THEN** the system updates that row and sets its last-synced timestamp to the refresh time

### Requirement: Preserve collection state
A refresh SHALL NOT change any item's collection record or first-seen timestamp, and SHALL NOT create a collection record for an uncollected item.

#### Scenario: Collected item changes name
- **WHEN** a refresh updates a collected item's name
- **THEN** the item's collection record keeps its previous timestamp

#### Scenario: Uncollected item is refreshed
- **WHEN** a refresh updates an uncollected item
- **THEN** the item still has no collection record
