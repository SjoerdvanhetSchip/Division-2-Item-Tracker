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
The system SHALL fetch every configured page and every atlas it points at on the server through the
named `ProtoTrackCatalogSource` HTTP client, never from browser code.

#### Scenario: Catalog refresh
- **WHEN** a refresh reads the catalog
- **THEN** every page and atlas request is made by the server

### Requirement: Page read failure
The system SHALL fail the refresh with an `HttpRequestException` that names the URL when a page or its
atlas cannot be read.

#### Scenario: Unreachable page
- **WHEN** the source returns an HTTP error for a page
- **THEN** the refresh fails with an error that includes the page URL

#### Scenario: Unreachable atlas
- **WHEN** the source returns an HTTP error for an atlas URL
- **THEN** the refresh fails with an error that includes the atlas URL

### Requirement: Empty page rejection
The system SHALL reject an atlas that yields no items, or yields items but none with a recognized
Gear or Weapon category, with an `InvalidDataException` that names the page URL. A refresh SHALL NOT
store an empty or entirely unclassified catalog when a page stops yielding recognizable items.

#### Scenario: Changed markup
- **WHEN** an atlas parses to zero items
- **THEN** the refresh fails with an error that includes the page URL

#### Scenario: Category detection breaks
- **WHEN** an atlas yields items but every one of them has the Other category
- **THEN** the refresh fails with an error that includes the page URL

### Requirement: Duplicate identity rejection
The system SHALL reject a catalog in which one `SourceId` appears more than once, and the error
SHALL name the duplicate id.

#### Scenario: Duplicate item id
- **WHEN** two entries share a `SourceId`
- **THEN** the refresh fails with an error that includes that id

### Requirement: Atlas discovery
The system SHALL read each configured page, locate the `data-catalog` URL on its `#wa-app` element,
resolve that URL against the page, and fetch the JSON atlas on the server. A page without a catalog
URL SHALL fail the refresh with an `InvalidDataException` that names the page URL.

#### Scenario: Catalog link found
- **WHEN** a page contains `#wa-app` with a `data-catalog` URL
- **THEN** the system fetches that resolved atlas URL

#### Scenario: Versioned catalog URL
- **WHEN** the `data-catalog` URL carries a version query value
- **THEN** the system requests that exact URL

#### Scenario: Missing catalog link
- **WHEN** a page has no `#wa-app` catalogue URL
- **THEN** the refresh fails with an error that names the page URL

### Requirement: Atlas item mapping
The system SHALL map each atlas item to one `CatalogEntry`: `SourceId` from the item `id`, name from
`name`, category from `kind` (`weapon` is Weapon, `gear` is Gear, anything else is Other), slot text
from `category`, and the page's atlas identity to rarity. An item without an `id` or `name` SHALL be
skipped without failing the page.

#### Scenario: Complete item
- **WHEN** an atlas item has an id, a name, a kind, and a category
- **THEN** the parser returns one entry with those identity and classification fields

#### Scenario: Incomplete item
- **WHEN** an atlas item has no id or no name
- **THEN** the parser skips that item and keeps the other items in the atlas

#### Scenario: Unknown kind
- **WHEN** an atlas item's `kind` is neither `gear` nor `weapon`
- **THEN** the entry's category is Other

### Requirement: Rarity and category
The system SHALL read rarity from the page's atlas identity: an exotic atlas is Exotic and a named
atlas is Named. It SHALL read category from the atlas item's `kind`, mapping `weapon` to Weapon,
`gear` to Gear, and anything else to Other. It SHALL read the raw slot text from the item's
`category`.

#### Scenario: Exotic weapon
- **WHEN** an item from the exotic atlas has `kind` `weapon`
- **THEN** the entry is an exotic weapon

#### Scenario: Named gear
- **WHEN** an item from a named atlas has `kind` `gear`
- **THEN** the entry is a named gear item

#### Scenario: Unknown category
- **WHEN** an atlas item's `kind` is neither `gear` nor `weapon`
- **THEN** the entry's category is Other

### Requirement: Type classification
The system SHALL classify the atlas `category` text within the entry's category. For a gear entry it
SHALL classify the text, case-insensitively, as a gear slot; for a weapon entry it SHALL classify it
as a weapon type. A recognized text SHALL be stored with its canonical label. A text that is not in
the entry's category vocabulary SHALL leave the type empty and be stored verbatim. An Other entry
SHALL have no type.

#### Scenario: Recognized gear slot
- **WHEN** a gear item's `category` reads `Kneepads`
- **THEN** the entry's gear slot is kneepads and its slot text is `Kneepads`

#### Scenario: Recognized weapon type
- **WHEN** a weapon item's `category` reads `Assault Rifle`
- **THEN** the entry's weapon type is assault rifle and its slot text is `Assault Rifle`

#### Scenario: Slot text differs in case
- **WHEN** a weapon item's `category` reads `smg`
- **THEN** the entry stores the canonical label `SMG` and its weapon type is SMG

#### Scenario: Unknown type
- **WHEN** a weapon item's `category` reads `Crossbow`
- **THEN** the entry keeps `Crossbow` verbatim, has no weapon type, and the other items in the atlas are still returned

#### Scenario: Type from the other category
- **WHEN** a gear item's `category` reads `Assault Rifle`
- **THEN** the entry keeps the text, has no gear slot, and stays in the Gear category

### Requirement: Talent selection
The system SHALL store the item's first talent entry as its talent. A standard talent nested inside
a named item's perfect talent SHALL NOT replace it. An item with no talent entry SHALL store an
empty talent name and description.

#### Scenario: Named weapon with a perfect talent
- **WHEN** the first talent entry holds a perfect talent and nests a standard talent beneath it
- **THEN** the entry stores the perfect talent's name and description

#### Scenario: Several talents
- **WHEN** an item has more than one talent entry
- **THEN** the entry stores the first one

#### Scenario: Item without a talent
- **WHEN** the item has no talent entry
- **THEN** the entry stores an empty talent name and description

### Requirement: Attribute and acquisition text
The system SHALL build the attribute summary from the atlas attribute entries: core, fixed, and named
entries contribute their bonus names, each random group contributes one `Random Attribute` marker,
and each fixed mod bonus contributes its display value followed by its bonus name. It SHALL join the
values with ` · ` and remove case-insensitive duplicates. It SHALL join the distinct source titles
with ` · ` as the acquisition text. Missing sections SHALL produce empty strings.

#### Scenario: Item with attributes and acquisition
- **WHEN** an item lists attributes, fixed mod bonuses, and sources
- **THEN** the entry stores a de-duplicated ` · `-joined attribute summary and a ` · `-joined source summary

#### Scenario: Random attribute group
- **WHEN** an attribute entry is a random group listing several possible bonuses
- **THEN** the summary holds one `Random Attribute` marker for that group, not every possible bonus

#### Scenario: Fixed mod bonus
- **WHEN** a fixed mod attaches `Critical Hit Damage` with display `+15%`
- **THEN** the summary holds `15% Critical Hit Damage`

#### Scenario: Item without a section
- **WHEN** the item has no attributes or sources
- **THEN** the corresponding entry field is empty

### Requirement: Source link
The system SHALL set each entry's `SourceUrl` to the page path plus `#item=<SourceId>`, the atlas's
deep link.

#### Scenario: Item link
- **WHEN** the parser reads an item from a page
- **THEN** the entry's `SourceUrl` points at that page with the item id as the hash value
