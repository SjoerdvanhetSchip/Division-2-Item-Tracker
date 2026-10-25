# catalog-source Specification

## Purpose

Defines how the application reads the ProtoTrack wiki and maps its pages to catalog entries. It
isolates the third-party markup behind `ProtoTrackCatalogSource` and `ProtoTrackItemParser`, so the
rest of the application works with `CatalogEntry` records.

## Requirements

### Requirement: Configured page set
The system SHALL read every page listed in `Catalog:Sources` relative to `Catalog:BaseAddress`. When
`Catalog:Sources` is empty, the system SHALL use `exotic-gear.php`, `named-weapons.php`, and
`named-gear.php`.

#### Scenario: Configured sources
- **WHEN** `Catalog:Sources` lists one or more pages
- **THEN** the system reads exactly those pages

#### Scenario: Empty source list
- **WHEN** `Catalog:Sources` is empty
- **THEN** the system reads the three built-in pages

### Requirement: Server-side fetch
The system SHALL fetch every page on the server through the named `ProtoTrackCatalogSource` HTTP
client, never from browser code.

#### Scenario: Catalog refresh
- **WHEN** a refresh reads the catalog
- **THEN** every page request is made by the server

### Requirement: Page read failure
The system SHALL fail the refresh with an `HttpRequestException` that names the page URL when a page
cannot be read.

#### Scenario: Unreachable page
- **WHEN** the source returns an HTTP error for a page
- **THEN** the refresh fails with an error that includes the page URL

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

### Requirement: Duplicate identity rejection
The system SHALL reject a catalog in which one `SourceId` appears more than once, and the error
SHALL name the duplicate id.

#### Scenario: Duplicate item id
- **WHEN** two entries share a `SourceId`
- **THEN** the refresh fails with an error that includes that id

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

### Requirement: Talent selection
The system SHALL store the talent box labelled `Talent` as the item's talent. When no box carries
that label, it SHALL use the first talent box that has a name. A `Standard talent` box SHALL NOT be
selected while a `Talent` box exists.

#### Scenario: Named weapon with a perfect talent
- **WHEN** the detail block contains both a `Standard talent` and a `Talent` box
- **THEN** the entry stores the `Talent` box's name and description

#### Scenario: Item without a talent
- **WHEN** the detail block has no named talent box
- **THEN** the entry stores an empty talent name and description

### Requirement: Attribute and acquisition text
The system SHALL join attribute values with ` · ` and remove case-insensitive duplicates. It SHALL
join acquisition lines with ` · `. Missing sections SHALL produce empty strings.

#### Scenario: Item with attributes and acquisition
- **WHEN** the detail block lists attributes and acquisition lines
- **THEN** the entry stores both as single ` · `-joined strings without duplicates

#### Scenario: Item without a section
- **WHEN** the detail block has no attributes or acquisition section
- **THEN** the corresponding entry field is empty

### Requirement: Source link
The system SHALL set each entry's `SourceUrl` to the page path plus `?item=<SourceId>`.

#### Scenario: Item link
- **WHEN** the parser reads an item from a page
- **THEN** the entry's `SourceUrl` points at that page with the item id as the query value
