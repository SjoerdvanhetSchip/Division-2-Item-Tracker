# Spec Delta

## MODIFIED Requirements

### Requirement: Upsert catalog entries

The system SHALL add entries that are not stored and update the catalog fields of non-user-owned
entries that are, except that an entry with a new `SourceId` SHALL adopt a single matching
non-user-owned stored row as described in **Source identity adoption**. Every non-user-owned entry
present in the source SHALL be marked active and have its last-synced timestamp set to the refresh
time. User-owned items SHALL be left alone.

#### Scenario: New item
- **WHEN** an entry's `SourceId` is not stored and no stored row is adopted
- **THEN** the system inserts it with first-seen and last-synced timestamps set to the refresh time

#### Scenario: Changed item
- **WHEN** a stored non-user-owned item's catalog fields differ from the source
- **THEN** the system overwrites those fields and updates the last-synced timestamp

#### Scenario: Adopted item
- **WHEN** an entry adopts a stored row under a new `SourceId`
- **THEN** the system updates that row and sets its last-synced timestamp to the refresh time

#### Scenario: User-owned item is untouched
- **WHEN** a refresh sees a user-owned item
- **THEN** its catalog fields, active flag, collection record, and first-seen timestamp are unchanged

### Requirement: Deactivate missing items

The system SHALL NOT deactivate items that are absent from the source during a refresh. Instead it
SHALL record them as pending removals for the user to confirm, as defined in **Pending removal
confirmation**. An item whose `SourceId` was adopted by an incoming entry is present under its new id
and SHALL NOT be added to pending removals. A user-owned item SHALL NOT be added to pending removals.

#### Scenario: Item removed from the source
- **WHEN** an active non-user-owned item's `SourceId` is absent from the fetched entries and no entry adopted it
- **THEN** the system records a pending removal and keeps the item active

#### Scenario: Item returns to the source
- **WHEN** a stored inactive item's `SourceId` appears in the fetched entries again
- **THEN** the system sets `IsActive` to true and clears any pending removal for that item

#### Scenario: Adopted item stays active
- **WHEN** a row takes a new `SourceId` during the refresh
- **THEN** the old id is not treated as a missing item and the adopted row stays active

### Requirement: Preserve collection state
A refresh SHALL NOT change any item's collection record or first-seen timestamp, and SHALL NOT create a collection record for an uncollected item.

#### Scenario: Collected item changes name
- **WHEN** a refresh updates a collected item's name
- **THEN** the item's collection record keeps its previous timestamp

#### Scenario: Uncollected item is refreshed
- **WHEN** a refresh updates an uncollected item
- **THEN** the item still has no collection record
