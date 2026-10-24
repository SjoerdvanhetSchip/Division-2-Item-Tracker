# Spec Delta

## ADDED Requirements

### Requirement: Type classification
The system SHALL read the slot text from the card's slot line after the rarity prefix. For a gear
entry it SHALL classify the text, case-insensitively, as a gear slot; for a weapon entry it SHALL
classify it as a weapon type. A recognized text SHALL be stored with its canonical label. A text
that is not in the entry's category vocabulary SHALL leave the type empty and be stored verbatim.
An Other entry SHALL have no type.

#### Scenario: Recognized gear slot
- **WHEN** a gear card's slot line reads `Named · Kneepads`
- **THEN** the entry's gear slot is kneepads and its slot text is `Kneepads`

#### Scenario: Recognized weapon type
- **WHEN** a weapon card's slot line reads `Exotic · Assault Rifle`
- **THEN** the entry's weapon type is assault rifle and its slot text is `Assault Rifle`

#### Scenario: Slot text differs in case
- **WHEN** a weapon card's slot text is `smg`
- **THEN** the entry stores the canonical label `SMG` and its weapon type is SMG

#### Scenario: Unknown type
- **WHEN** a weapon card's slot text is `Crossbow`
- **THEN** the entry keeps `Crossbow` verbatim, has no weapon type, and the other items on the page are still returned

#### Scenario: Type from the other category
- **WHEN** a gear card's slot text is `Assault Rifle`
- **THEN** the entry keeps the text, has no gear slot, and stays in the Gear category

## MODIFIED Requirements

### Requirement: Empty page rejection
The system SHALL reject a page that yields no items, or yields items but none with a recognized
Gear or Weapon category, with an `InvalidDataException` that names the page URL. A refresh SHALL NOT
store an empty or entirely unclassified catalog when a page stops yielding recognizable items.

#### Scenario: Changed markup
- **WHEN** a page parses to zero items
- **THEN** the refresh fails with an error that includes the page URL

#### Scenario: Category detection breaks
- **WHEN** a page yields items but every one of them has the Other category
- **THEN** the refresh fails with an error that includes the page URL

### Requirement: Card and detail mapping
The system SHALL map each `a.set-card.reference-card` card together with its
`template[data-reference-details]` block into one `CatalogEntry`. A card without a matching detail
block, a name, or a rarity SHALL be skipped without failing the page. A card whose category cannot
be determined SHALL become an Other entry instead of being skipped.

#### Scenario: Complete item
- **WHEN** a card has a matching detail block, a name, and a rarity
- **THEN** the parser returns one catalog entry with the card's identity and the block's detail

#### Scenario: Incomplete item
- **WHEN** a card has no matching detail block or lacks a name or rarity
- **THEN** the parser skips that item and keeps the other items on the page

#### Scenario: Unknown category
- **WHEN** a card has a name, rarity, and detail block but its category cannot be determined
- **THEN** the parser returns an entry in the Other category

### Requirement: Rarity and category
The system SHALL read rarity from the card's slot line prefix (`Exotic` or `Named`). It SHALL read
category from the `SourceId` (`-weapon-` or `-gear-`), falling back to the detail block's
`Weapon type`, `Gear slot`, or `Core attribute` labels. When neither recognizes the category, the
entry SHALL be classified Other.

#### Scenario: Exotic weapon
- **WHEN** a card's slot line starts with `Exotic` and its id contains `-weapon-`
- **THEN** the entry is an exotic weapon

#### Scenario: Named gear
- **WHEN** a card's slot line starts with `Named` and its id contains `-gear-`
- **THEN** the entry is a named gear item

#### Scenario: Unknown category
- **WHEN** a card's id and detail block do not identify a gear or weapon
- **THEN** the entry's category is Other
