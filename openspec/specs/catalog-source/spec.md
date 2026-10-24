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
The system SHALL reject a page that yields no items with an `InvalidDataException` that names the
page URL. A refresh SHALL NOT store an empty catalog when a page stops yielding items.

#### Scenario: Changed markup
- **WHEN** a page parses to zero items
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
block, or without a name, rarity, or category, SHALL be skipped without failing the page.

#### Scenario: Complete item
- **WHEN** a card has a matching detail block and a name, rarity, and category
- **THEN** the parser returns one catalog entry with the card's identity and the block's detail

#### Scenario: Incomplete item
- **WHEN** a card has no matching detail block or lacks a name, rarity, or category
- **THEN** the parser skips that item and keeps the other items on the page

### Requirement: Rarity and category
The system SHALL read rarity from the card's slot line prefix (`Exotic` or `Named`). It SHALL read
category from the `SourceId` (`-weapon-` or `-gear-`), falling back to the detail block's
`Weapon type`, `Gear slot`, or `Core attribute` labels.

#### Scenario: Exotic weapon
- **WHEN** a card's slot line starts with `Exotic` and its id contains `-weapon-`
- **THEN** the entry is an exotic weapon

#### Scenario: Named gear
- **WHEN** a card's slot line starts with `Named` and its id contains `-gear-`
- **THEN** the entry is a named gear item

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
