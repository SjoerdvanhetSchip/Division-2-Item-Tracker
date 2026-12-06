# Spec Delta

## REMOVED Requirements

### Requirement: Collapsible groups and mods

**Reason**: The collapse behavior is kept, but its state is now remembered per browser instead of
resetting on reload, so the requirement is replaced by a behavior requirement and a persistence
requirement.

**Migration**: None needed. A browser with no stored state starts with every group and mod expanded,
as before.

## ADDED Requirements

### Requirement: Mods collapse and expand

Each group heading and each mod header SHALL carry a toggle button that collapses and expands it and
reports whether it is expanded. Collapsing a group SHALL hide its mod rows and keep its heading.
Collapsing a mod SHALL hide its copy editors, its empty message, and its **Add collected copy**
action, and SHALL keep its header line.

#### Scenario: Collapse a group

- **WHEN** the user collapses the Offensive group
- **THEN** its heading stays and its mods are hidden

#### Scenario: Expand a group

- **WHEN** the user expands a collapsed group
- **THEN** its mods are shown again

#### Scenario: Collapse a mod

- **WHEN** the user collapses a mod
- **THEN** its header line, counts, percentage, and wanted-count control stay visible and its copy editors are hidden

#### Scenario: Collapse keeps mod state

- **WHEN** the user collapses one mod, collapses its group, and expands the group again
- **THEN** that mod is still collapsed and its siblings are expanded

#### Scenario: Keyboard toggle

- **WHEN** the user focuses a toggle with the keyboard and activates it
- **THEN** the section collapses or expands and the toggle reports its new state

### Requirement: Remembered collapse state

Every group and mod SHALL start expanded when no state is stored. The collapsed state of each group
and each mod SHALL be remembered per browser and restored on the next visit, so a reload keeps what
the user collapsed. A remembered key that no longer exists in the catalog SHALL have no visible
effect.

#### Scenario: Initial state

- **WHEN** the user opens `/mods` with no remembered state
- **THEN** every group and every mod is expanded

#### Scenario: Reload restores

- **WHEN** the user collapses a mod and reloads the page
- **THEN** the mod is still collapsed

#### Scenario: Collapsed group is remembered

- **WHEN** the user collapses a group and reloads the page
- **THEN** the group is still collapsed and its mods are hidden

#### Scenario: Retired mod key

- **WHEN** a remembered collapsed key no longer exists in the catalog
- **THEN** it has no visible effect and the remaining remembered state still applies
