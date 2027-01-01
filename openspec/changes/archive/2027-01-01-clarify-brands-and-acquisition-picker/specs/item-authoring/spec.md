# Spec Delta

## MODIFIED Requirements

### Requirement: Add and edit item modal

The checklist SHALL offer **Add item** next to **Refresh catalog**, and a small edit button next to
each row's external link. Both SHALL open a modal with name, rarity, category, category-filtered
brand selection, talent name and description, attributes, an acquisition button, and a **Has perfect
variant** checkbox. Classification controls SHALL be shown only for the relevant category: Gear slot
and Raw slot for Gear, Weapon type and Raw slot for Weapons, and neither for Other. Choosing a
canonical slot or type SHALL auto-fill Raw slot, which the user MAY override. The brand select SHALL
offer only Gear brands for Gear and only Weapon variants for Weapons, with no selection for Other;
changing category SHALL clear the brand. The acquisition button SHALL show the current selection
count and open a dedicated **Acquisition sources** modal containing the multi-select and the **New
source** staging action; confirming it returns the choices to the editor, where they are saved with
the item. The modal SHALL NOT ask for a source URL; the system SHALL derive it from rarity, category,
and name. Saving a new item SHALL create a user-owned row with a unique `SourceId`; saving an edit
SHALL update the existing row and mark it user-owned.

#### Scenario: Add an item

- **WHEN** the user fills the modal and saves
- **THEN** the item appears in the checklist and a refresh does not remove or overwrite it

#### Scenario: Edit an item

- **WHEN** the user changes fields in the modal and saves
- **THEN** the row shows the new values and the item is user-owned

#### Scenario: Conditional classification

- **WHEN** the user selects Gear
- **THEN** only Gear slot and Raw slot are shown and selecting a gear slot fills Raw slot with its canonical label

#### Scenario: Category-filtered brand

- **WHEN** the user switches from Gear to Weapons
- **THEN** the brand selection is cleared and only Weapon variants are offered

#### Scenario: Brand and acquisition selections

- **WHEN** the user opens the modal
- **THEN** brand is a select filtered by the selected category, and acquisition is opened through a dedicated button with a **New source** action plus the perfect-variant checkbox

#### Scenario: Derived source URL

- **WHEN** an item named `St. Elmo's Engine` is saved as an Exotic
- **THEN** its source URL is `https://prototrack.gg/exotic-gear.php#item=st-elmo-s-engine`

#### Scenario: Acquisition picker

- **WHEN** the user opens the acquisition modal from the item editor, selects sources or stages a new one, and confirms
- **THEN** the editor shows the updated selection count and saves those sources with the item

#### Scenario: Cancel

- **WHEN** the user closes either modal without saving
- **THEN** no item or lookup row is created or changed

### Requirement: Item modal validation

The item modal and its acquisition picker SHALL reject a blank name, a missing classification for
Gear or Weapons, a raw slot that is blank for Gear or Weapons, a classification that contradicts the
category, a brand from another category, a blank new source name, and a duplicate acquisition-source
lookup key, and SHALL save nothing when validation fails.

#### Scenario: Invalid input

- **WHEN** the name is blank or a gear slot is chosen for a weapon
- **THEN** the modal reports the error and saves nothing

#### Scenario: Missing classification for the category

- **WHEN** the user selects Gear without choosing a gear slot
- **THEN** the modal reports the error and saves nothing

#### Scenario: Invalid new source

- **WHEN** the user stages a blank or already existing acquisition source in the picker
- **THEN** the picker reports the error and does not create a lookup row
