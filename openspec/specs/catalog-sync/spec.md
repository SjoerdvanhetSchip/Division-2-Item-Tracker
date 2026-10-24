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

### Requirement: Upsert catalog entries
The system SHALL add entries that are not stored and update the catalog columns of entries that
are. Every stored entry present in the source SHALL be marked active and have `LastSyncedUtc` set to
the refresh time.

#### Scenario: New item
- **WHEN** an entry's `SourceId` is not stored
- **THEN** the system inserts it with `FirstSeenUtc` and `LastSyncedUtc` set to the refresh time

#### Scenario: Changed item
- **WHEN** a stored item's catalog fields differ from the source
- **THEN** the system overwrites those fields and updates `LastSyncedUtc`

### Requirement: Preserve collection state
A refresh SHALL NOT change `CollectedUtc` or `FirstSeenUtc` for any item.

#### Scenario: Collected item changes name
- **WHEN** a refresh updates a collected item's name
- **THEN** the item's `CollectedUtc` keeps its previous value

### Requirement: Deactivate missing items
The system SHALL mark previously active items that are absent from the source as inactive and SHALL
NOT delete them. An item that reappears SHALL be reactivated.

#### Scenario: Item removed from the source
- **WHEN** an active item's `SourceId` is absent from the fetched entries
- **THEN** the system sets `IsActive` to false and keeps the row

#### Scenario: Item returns to the source
- **WHEN** a stored inactive item's `SourceId` appears in the fetched entries again
- **THEN** the system sets `IsActive` to true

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
