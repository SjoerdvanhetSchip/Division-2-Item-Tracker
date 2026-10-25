# Spec Delta

## MODIFIED Requirements

### Requirement: Slot/type filter options
The page SHALL provide a slot/type filter defaulting to all types, listing the gear slots and weapon
types that occur among the active items in scope. Gear slots SHALL precede weapon types, each
category SHALL be its own labelled group when both appear, and each group SHALL follow its canonical
order. Selecting Other SHALL offer no specific types.

#### Scenario: No category selected
- **WHEN** no category is selected
- **THEN** the options show a Gear group with the occurring gear slots and then a Weapons group with the occurring weapon types

#### Scenario: Gear group order
- **WHEN** the filter offers Mask, Chest, and Kneepads
- **THEN** they appear in the order Mask, Chest, Kneepads

#### Scenario: Weapons group order
- **WHEN** the filter offers every weapon type
- **THEN** they appear in the order LMG, Assault Rifle, SMG, Shotgun, Marksman Rifle, Rifle, Pistol

#### Scenario: Gear selected
- **WHEN** the user selects Gear
- **THEN** the options list only the occurring gear slots in canonical order

#### Scenario: Weapons selected
- **WHEN** the user selects Weapons
- **THEN** the options list only the occurring weapon types in canonical order

#### Scenario: Other selected
- **WHEN** the user selects Other
- **THEN** the filter offers no specific types

### Requirement: Grouping and progress
The page SHALL group visible items by `"<category> · <raw slot text>"`. Groups SHALL be ordered by
category — Gear, Weapons, then Other — and within a category by canonical slot or type order. A
recognized slot or type SHALL show its canonical label. Groups with an unrecognized type SHALL follow
the recognized types in their category, ordered case-insensitively by raw text. Each group SHALL
show its collected count over its total count, and the page SHALL show the collected count and
rounded percentage across all active items.

#### Scenario: Gear groups are ordered by slot
- **WHEN** the visible gear includes Mask, Backpack, and Kneepads
- **THEN** the groups appear in the order Mask, Backpack, Kneepads

#### Scenario: Weapon groups are ordered by type
- **WHEN** the visible weapons include Rifle, LMG, and Marksman Rifle
- **THEN** the groups appear in the order LMG, Marksman Rifle, Rifle

#### Scenario: Categories are not interleaved
- **WHEN** the visible items include gear and weapons
- **THEN** every Gear group precedes every Weapons group, and Other groups come last

#### Scenario: Unknown type follows the recognized types
- **WHEN** a category has a recognized type and an item with unrecognized slot text
- **THEN** the unrecognized group follows the recognized groups and is named after its raw text

#### Scenario: Grouped rows
- **WHEN** the catalog contains gear and weapons in several slots
- **THEN** the page shows one group per category and slot with its own collected count

#### Scenario: Unknown type grouping
- **WHEN** two items have different unrecognized slot texts
- **THEN** they appear in separate groups named after their raw slot text, ordered case-insensitively

#### Scenario: Overall progress
- **WHEN** the catalog is loaded
- **THEN** the page shows how many of all active items are collected and the rounded percentage
