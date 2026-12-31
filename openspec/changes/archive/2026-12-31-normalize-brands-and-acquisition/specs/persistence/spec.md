# Spec Delta

## ADDED Requirements

### Requirement: Brand lookup table

Brand or variant values SHALL be stored in a GUID-keyed lookup table with a unique stable key
populated from ProtoTrack. An item's brand SHALL be referenced by a nullable GUID foreign key, and
`Item.BrandOrVariant` SHALL expose the key as a read-only convenience member so display and search
stay unchanged. Migrated brand identifiers SHALL be deterministic.

#### Scenario: Shared brand

- **WHEN** several items share a brand
- **THEN** one lookup row is shared by all of them through their foreign keys

#### Scenario: Upgrade preserves brands

- **WHEN** an existing database is upgraded
- **THEN** existing brand text becomes lookup rows and every item keeps the same displayed brand

### Requirement: Acquisition source lookup table

Acquisition source titles SHALL be stored in a GUID-keyed lookup table with a unique stable key
populated from ProtoTrack, and linked to items through a narrow table with a GUID primary key and
GUID foreign keys so an item can have several sources. `Item.Acquisition` SHALL expose the
`" · "`-joined source titles as a read-only convenience member so search, filtering, and hidden
sources stay unchanged. Migrated identifiers SHALL be deterministic.

#### Scenario: Item with two sources

- **WHEN** an item has two acquisition sources
- **THEN** two link rows connect it to two acquisition-source lookup rows

#### Scenario: Upgrade preserves acquisition

- **WHEN** an existing database is upgraded
- **THEN** existing acquisition titles become lookup rows and every item keeps the same displayed sources

### Requirement: Perfect variant flag

The item details SHALL carry a `HasPerfectVariant` boolean, false by default. On insert from
ProtoTrack it SHALL be initialized true when the talent name starts with `Perfect ` (case-insensitive)
and false otherwise. Once the user sets it in the editor, a refresh SHALL NOT overwrite it.

#### Scenario: Perfect talent name

- **WHEN** an item with talent `Perfect Skill Haste` is inserted from the source
- **THEN** its perfect-variant flag is true

#### Scenario: Standard talent name

- **WHEN** an item with talent `Skill Haste` is inserted from the source
- **THEN** its perfect-variant flag is false

#### Scenario: User overrides the flag

- **WHEN** the user ticks or unticks the flag and a refresh runs
- **THEN** the chosen value remains
