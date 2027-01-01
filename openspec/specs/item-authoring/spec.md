# item-authoring Specification

## Purpose

Lets the user decide whether items that disappeared from ProtoTrack should be removed, and add or
edit catalog items locally without a refresh undoing those changes.

## Requirements

### Requirement: Pending removal confirmation

When an active, non-user-owned item is absent from a refresh, the system SHALL leave it active and
record it as a pending removal. The checklist SHALL list the pending removals and offer **Deactivate**
or **Keep** for each one. **Deactivate** clears the item's active flag and clears its pending record;
**Keep** clears the pending record and marks the item user-owned. Pending removals SHALL survive a
restart.

#### Scenario: Item disappears from the source

- **WHEN** a refresh no longer lists an active ProtoTrack item
- **THEN** the item stays active and visible, with a pending removal awaiting a decision

#### Scenario: User keeps the item

- **WHEN** the user chooses **Keep** for a pending removal
- **THEN** the item stays active, its collection state is untouched, and a later refresh does not propose removing it

#### Scenario: User deactivates the item

- **WHEN** the user chooses **Deactivate** for a pending removal
- **THEN** the item is inactive with its details and collection record preserved, and the pending record is gone

#### Scenario: Startup refresh

- **WHEN** the automatic startup refresh finds missing items
- **THEN** no item is deactivated and the pending removals are waiting on the checklist

#### Scenario: Item returns before a decision

- **WHEN** a pending removal appears in a later refresh
- **THEN** its pending record is cleared and the item stays active

### Requirement: User-owned catalog items

An item's catalog fields SHALL be marked user-owned when it is added or edited in the app, or when
the user keeps a pending removal. A refresh SHALL NOT overwrite, adopt for another `SourceId`, or
deactivate a user-owned item, and SHALL NOT change its collection record or first-seen timestamp.

#### Scenario: Refresh after an edit

- **WHEN** the user edits a ProtoTrack item and a refresh runs
- **THEN** the edited fields remain and the item stays active

#### Scenario: Source renames a user-owned item

- **WHEN** a user-owned item's `SourceId` is absent and another entry has a matching name, category, and rarity
- **THEN** the user-owned row is not adopted and the entry inserts a new row

#### Scenario: Collection state survives authoring

- **WHEN** the user edits a collected item
- **THEN** its collection timestamp and first-seen timestamp are unchanged

### Requirement: Add and edit item modal

The checklist SHALL offer **Add item** next to **Refresh catalog**, and a small edit button next to
each row's external link. Both SHALL open a modal containing every required item field: name, rarity,
category, raw slot text, gear slot or weapon type, brand or variant, talent name and description,
attributes, acquisition, and source URL. Saving a new item SHALL create a user-owned row with a
unique `SourceId`; saving an edit SHALL update the existing row and mark it user-owned.

#### Scenario: Add an item

- **WHEN** the user fills the modal and saves
- **THEN** the item appears in the checklist and a refresh does not remove or overwrite it

#### Scenario: Edit an item

- **WHEN** the user changes fields in the modal and saves
- **THEN** the row shows the new values and the item is user-owned

#### Scenario: Cancel

- **WHEN** the user closes the modal without saving
- **THEN** no item is created or changed

### Requirement: Item modal validation

The item modal SHALL reject a blank name and a classification that contradicts the category (a gear
slot for a weapon, or a weapon type for gear), and SHALL save nothing when validation fails.

#### Scenario: Invalid input

- **WHEN** the name is blank or a gear slot is chosen for a weapon
- **THEN** the modal reports the error and saves nothing
