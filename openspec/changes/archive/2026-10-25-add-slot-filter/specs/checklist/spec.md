# Spec Delta

## ADDED Requirements

### Requirement: Slot/type filter options
The page SHALL provide a slot/type filter defaulting to all types. Its options SHALL be the gear
slots and weapon types that occur among the active items in scope, ordered gear slots before weapon
types and in each vocabulary's canonical order. When the selected category is Other, the filter
SHALL offer no specific types.

#### Scenario: No category selected
- **WHEN** no category is selected
- **THEN** the options include the gear slots and weapon types that occur in the catalog

#### Scenario: Gear selected
- **WHEN** the user selects Gear
- **THEN** the options list the gear slots that occur and no weapon types

#### Scenario: Weapons selected
- **WHEN** the user selects Weapons
- **THEN** the options list the weapon types that occur and no gear slots

#### Scenario: Other selected
- **WHEN** the user selects Other
- **THEN** the filter offers no specific types

### Requirement: Slot/type filtering
Selecting a gear slot or weapon type SHALL limit the rows to items with that classification and
SHALL combine with the rarity, category, search, and hide-collected filters. Changing the category
SHALL reset the filter to all types when the selected type no longer occurs in that category.

#### Scenario: Filter by gear slot
- **WHEN** the user selects Chest
- **THEN** the page shows only items whose gear slot is chest

#### Scenario: Filter by weapon type
- **WHEN** the user selects Marksman Rifle
- **THEN** the page shows only items whose weapon type is marksman rifle

#### Scenario: Type combines with another filter
- **WHEN** the user selects a type and a rarity
- **THEN** the page shows only items matching both

#### Scenario: Selected type does not apply to the new category
- **WHEN** the user selects a gear slot and then changes the category to Weapons
- **THEN** the slot/type filter returns to all types

#### Scenario: Category changes to Other
- **WHEN** the user changes the category to Other
- **THEN** the slot/type filter returns to all types

## MODIFIED Requirements

### Requirement: Rarity and category filters
The page SHALL filter by the selected rarity and category. The category options SHALL be Gear,
Weapons, and Other. The default SHALL include all rarities and categories.

#### Scenario: Filter by rarity
- **WHEN** the user selects a rarity
- **THEN** the page shows only items of that rarity

#### Scenario: Filter by category
- **WHEN** the user selects Other
- **THEN** the page shows only items in the Other category

#### Scenario: Default filters
- **WHEN** the page opens
- **THEN** all rarities and categories are included

### Requirement: Search
The page SHALL filter items as the user types, case-insensitively, by name, talent name, brand or
variant, and the raw slot text, including the text of an item with an unrecognized type.

#### Scenario: Search matches a talent
- **WHEN** the user types part of a talent name
- **THEN** the page shows the items whose talent name contains the text

#### Scenario: Search matches a slot
- **WHEN** the user types part of a slot or type name
- **THEN** the page shows the items whose raw slot text contains the text

### Requirement: Grouping and progress
The page SHALL group visible items by `"<category> · <raw slot text>"` and order the groups
case-insensitively. A recognized slot or type SHALL show its canonical label; an unrecognized type
SHALL show its raw text so different unknown types stay in separate groups. Each group SHALL show
its collected count over its total count. The page SHALL show the collected count and rounded
percentage across all active items.

#### Scenario: Grouped rows
- **WHEN** the catalog contains gear and weapons in several slots
- **THEN** the page shows one group per category and slot with its own collected count

#### Scenario: Unknown type grouping
- **WHEN** two items have different unrecognized slot texts
- **THEN** they appear in separate groups named after their raw slot text

#### Scenario: Overall progress
- **WHEN** the catalog is loaded
- **THEN** the page shows how many of all active items are collected and the rounded percentage
