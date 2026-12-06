# Spec Delta

## MODIFIED Requirements

### Requirement: Application information

The settings page SHALL show the running application version, the catalog item count, the last
successful catalog sync time, and the configured source address. A catalog that has never synced
SHALL be shown as such instead of an empty timestamp. Next to the version it SHALL show the update
status when it is known: up to date, or an update available with a link to the release.

#### Scenario: Synced catalog

- **WHEN** a successful sync is recorded
- **THEN** the page shows the item count, the sync time, and the source address

#### Scenario: Never synced

- **WHEN** no successful sync is recorded
- **THEN** the page states that the catalog has not synced instead of showing a blank time

#### Scenario: Update status shown

- **WHEN** the update check finds a newer release
- **THEN** the page shows it next to the version with a link to the release
