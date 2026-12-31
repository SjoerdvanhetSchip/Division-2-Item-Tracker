# Spec Delta

## MODIFIED Requirements

### Requirement: Add and edit item modal

The checklist SHALL offer **Add item** next to **Refresh catalog**, and a small edit button next to
each row's external link. Both SHALL open a modal with name, rarity, category, brand or variant,
talent name and description, attributes, and acquisition. Classification controls SHALL be shown
only for the relevant category: Gear slot and Raw slot for Gear, Weapon type and Raw slot for
Weapons, and neither for Other. Choosing a canonical GearSlot or WeaponType SHALL auto-fill Raw slot
with its display label, which the user MAY override. The modal SHALL NOT ask for a source URL; the
system SHALL derive it from rarity, category, and name. Saving a new item SHALL create a user-owned
row with a unique `SourceId`; saving an edit SHALL update the existing row and mark it user-owned.

#### Scenario: Add an item

- **WHEN** the user fills the modal and saves
- **THEN** the item appears in the checklist and a refresh does not remove or overwrite it

#### Scenario: Edit an item

- **WHEN** the user changes fields in the modal and saves
- **THEN** the row shows the new values and the item is user-owned

#### Scenario: Conditional classification

- **WHEN** the user selects Gear
- **THEN** only Gear slot and Raw slot are shown and selecting a gear slot fills Raw slot with its canonical label

#### Scenario: Derived source URL

- **WHEN** an item named `St. Elmo's Engine` is saved as an Exotic
- **THEN** its source URL is `https://prototrack.gg/exotic-gear.php#item=st-elmo-s-engine`

#### Scenario: Cancel

- **WHEN** the user closes the modal without saving
- **THEN** no item is created or changed

### Requirement: Item modal validation

The item modal SHALL reject a blank name, a missing classification for Gear or Weapons, a raw slot
that is blank for Gear or Weapons, and a classification that contradicts the category (a gear slot
for a weapon, or a weapon type for gear), and SHALL save nothing when validation fails.

#### Scenario: Invalid input

- **WHEN** the name is blank or a gear slot is chosen for a weapon
- **THEN** the modal reports the error and saves nothing

#### Scenario: Missing classification for the category

- **WHEN** the user selects Gear without choosing a gear slot
- **THEN** the modal reports the error and saves nothing
