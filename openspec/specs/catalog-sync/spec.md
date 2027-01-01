# catalog-sync Specification

## Purpose

Defines when the catalog is refreshed, how a refresh is stored, and how collection state survives
it. The sync layer owns freshness, concurrency, upserts, deactivation, and sync bookkeeping.

## Requirements

### Requirement: Automatic freshness check
The system SHALL refresh the catalog on an automatic check only when the last successful sync is
older than `Catalog:RefreshIntervalHours`. A fresh catalog SHALL produce no refresh result.

#### Scenario: Fresh catalog
- **WHEN** the last successful sync is younger than the configured interval
- **THEN** the automatic check returns without reading the source

#### Scenario: Stale catalog
- **WHEN** the last successful sync is older than the configured interval
- **THEN** the automatic check refreshes the catalog

#### Scenario: Never synced
- **WHEN** no successful sync is recorded
- **THEN** the automatic check refreshes the catalog

### Requirement: Failure backoff
After a failed refresh, the system SHALL skip automatic refreshes for 5 minutes from the last
attempt while the failure is recorded.

#### Scenario: Recent failure
- **WHEN** the last attempt failed less than 5 minutes ago and the error is still recorded
- **THEN** the automatic check returns without reading the source

#### Scenario: Backoff elapsed
- **WHEN** the last attempt failed at least 5 minutes ago
- **THEN** the automatic check retries the refresh

### Requirement: Manual refresh
The system SHALL refresh regardless of freshness or failure backoff when the user presses
**Refresh catalog**.

#### Scenario: Manual refresh of a fresh catalog
- **WHEN** the user presses **Refresh catalog** while the stored catalog is fresh
- **THEN** the system reads the source and stores the result

### Requirement: One refresh at a time
The system SHALL run at most one catalog refresh at a time. A second caller SHALL wait for the
running refresh instead of starting another.

#### Scenario: Startup and page overlap
- **WHEN** the Items page requests a freshness check while the startup refresh is running
- **THEN** the page waits for the running refresh

### Requirement: Source identity adoption
Before inserting an entry whose `SourceId` is not stored, the system SHALL look for stored items
whose name matches by letters and digits only, case-insensitively, and whose category and rarity
equal the entry's. When exactly one stored item matches, the system SHALL update that row's
`SourceId` to the entry's id and apply the entry's catalog fields, preserving its collection record
and first-seen timestamp. When none or several match, the system SHALL insert a new row. An adopted
row remains active.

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

### Requirement: Slot/type classification storage
An insert or update SHALL store the entry's category, gear slot, weapon type, and raw slot text. A
change to any of them SHALL count as a catalog update. A refresh SHALL reapply the classification
from the source's slot text, so a vocabulary change takes effect without losing collection state.

#### Scenario: New gear item stores its slot
- **WHEN** an entry with category Gear and slot text `Chest` is inserted
- **THEN** the stored item has the chest gear slot and no weapon type

#### Scenario: New weapon item stores its type
- **WHEN** an entry with category Weapon and slot text `LMG` is inserted
- **THEN** the stored item has the LMG weapon type and no gear slot

#### Scenario: Unknown type is stored without a classification
- **WHEN** an entry's slot text is not in its category vocabulary
- **THEN** the stored item keeps the raw text and both type fields are empty

#### Scenario: Unknown category is stored as Other
- **WHEN** an entry's category is Other
- **THEN** the stored item is in Other and both type fields are empty

#### Scenario: Type changes
- **WHEN** a stored item's slot text changes from `Rifle` to `Marksman Rifle`
- **THEN** the refresh updates the raw text and weapon type and counts the item as updated

#### Scenario: Reclassification on refresh
- **WHEN** a stored item has an empty type and its slot text is now recognized
- **THEN** the next refresh stores the matching type

#### Scenario: Collection survives a type change
- **WHEN** a collected item's type classification changes during a refresh
- **THEN** its collection timestamp is unchanged

### Requirement: Preserve collection state
A refresh SHALL NOT change any item's collection record or first-seen timestamp, and SHALL NOT create a collection record for an uncollected item.

#### Scenario: Collected item changes name
- **WHEN** a refresh updates a collected item's name
- **THEN** the item's collection record keeps its previous timestamp

#### Scenario: Uncollected item is refreshed
- **WHEN** a refresh updates an uncollected item
- **THEN** the item still has no collection record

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

### Requirement: Sync state bookkeeping
A successful refresh SHALL record `LastSuccessfulSyncUtc`, `LastAttemptUtc`, `ItemCount`, and clear
`LastError`. A failed refresh SHALL record `LastAttemptUtc` and `LastError`, SHALL keep the previous
`LastSuccessfulSyncUtc`, and SHALL leave stored items unchanged.

#### Scenario: Successful refresh
- **WHEN** a refresh completes
- **THEN** the sync state records the time, the item count, and no error

#### Scenario: Failed refresh
- **WHEN** reading or storing the catalog throws
- **THEN** the sync state records the attempt time and the error message and keeps the last success

### Requirement: Startup refresh
At startup the system SHALL run the freshness check in the background without delaying the first
request. A startup failure SHALL be logged and stored, and SHALL NOT stop the application.

#### Scenario: Startup with a stale catalog
- **WHEN** the application starts
- **THEN** it begins the freshness check without blocking the first request

#### Scenario: Startup refresh fails
- **WHEN** the startup refresh throws
- **THEN** the failure is logged and recorded, and the application keeps running

### Requirement: Refresh result
The system SHALL report the number of added, updated, and deactivated items, the total item count,
and the completion time of a refresh.

#### Scenario: Refresh summary
- **WHEN** a refresh completes
- **THEN** the result contains added, updated, and deactivated counts, the item count, and the completion time

### Requirement: Lookup population during sync

A refresh SHALL collect distinct non-empty brand or variant values and distinct acquisition source
titles from the fetched entries into the lookup tables, keeping existing lookup rows for values that
remain and adding rows for new values. Brand rows SHALL be keyed by the entry's category as well as
its text. For every non-user-owned stored item, the refresh SHALL map its brand and acquisition links
from the entry, clearing links for sources no longer listed. Collection state, first-seen timestamps,
and user-owned items SHALL be untouched.

#### Scenario: New brand and source appear

- **WHEN** a refresh introduces a brand and an acquisition title not seen before
- **THEN** new lookup rows are created and linked to the matching items

#### Scenario: Source title disappears from an item

- **WHEN** a non-user-owned item's acquisition list drops a source
- **THEN** that item's link to the source is removed while the lookup row stays for other items

#### Scenario: User-owned item is untouched

- **WHEN** a refresh sees a user-owned item
- **THEN** its brand, acquisition links, and perfect-variant flag are unchanged
