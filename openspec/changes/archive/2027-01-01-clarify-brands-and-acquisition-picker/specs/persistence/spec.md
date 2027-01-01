# Spec Delta

## MODIFIED Requirements

### Requirement: Brand lookup table

Brand or variant values SHALL be stored in a GUID-keyed lookup table with a unique `(CategoryId,
Key)` pair, where `CategoryId` references the Gear or Weapon category lookup. An item's brand SHALL
reference a brand row whose category equals the item's category, and `Item.BrandOrVariant` SHALL
expose the key as a read-only convenience member so display and search stay unchanged. Migrated brand
identifiers SHALL be deterministic and distinguished by category.

#### Scenario: Same text in both categories

- **WHEN** a Gear brand and a Weapon variant share the same text
- **THEN** two lookup rows exist, each with its own category and GUID

#### Scenario: Shared brand

- **WHEN** several items in the same category share a brand
- **THEN** one lookup row is shared by all of them through their foreign keys

#### Scenario: Upgrade preserves brands

- **WHEN** an existing database is upgraded
- **THEN** each brand row gets the category of the items using it and every item keeps the same displayed brand
