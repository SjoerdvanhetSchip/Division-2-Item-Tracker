# Spec Delta

## ADDED Requirements

### Requirement: User ownership and pending removals storage

The item core table SHALL carry an `IsUserOwned` flag, false by default, set when an item is added,
edited, or kept by the user. Pending removals SHALL be stored in their own table keyed by the item's
GUID with the UTC time the removal was detected. Every primary and foreign key SHALL remain a GUID,
and a schema change SHALL be a new EF Core migration that preserves existing items, details,
classification, sync state, and collection rows.

#### Scenario: Fresh or upgraded database

- **WHEN** the application starts on a fresh or existing database
- **THEN** `IsUserOwned` and the pending-removals table exist and all stored state is preserved

#### Scenario: Pending removal persists

- **WHEN** a pending removal is recorded and the application restarts
- **THEN** the pending removal is still present

### Requirement: Hidden acquisition preference

The hidden acquisition sources SHALL be stored in a per-browser preference cookie under the `d2it.`
prefix, using the same cookie and request-to-circuit mechanism as the other preferences. A missing
or unreadable cookie SHALL mean no hidden sources.

#### Scenario: Preference survives reload

- **WHEN** the user hides a source and reloads the settings or checklist page
- **THEN** the hidden source is still applied
