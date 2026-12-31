# Proposal

## Why

Brand/variant and acquisition are still free text on each item even though they repeat across the
catalog, and the acquisition settings popup clips long source names. With GUID-keyed lookup tables
for brands and acquisition sources, the editor can offer real selections, the database follows the
repository's narrow-table rule, and long names get room to read.

## What Changes

- Add GUID-keyed `ItemBrands` and `AcquisitionSources` lookup tables populated from ProtoTrack
  during sync, plus an `ItemAcquisitionSources` link table so an item can have several sources.
  Replace `ItemDetails.BrandOrVariant` and `ItemDetails.Acquisition` stored text with foreign keys;
  keep read-only convenience members on `Item` so filtering, search, and display stay unchanged.
- Add a stored `HasPerfectVariant` boolean on `ItemDetails`, initialized from a ProtoTrack talent
  name starting with "Perfect " and overridable in the editor; a refresh does not overwrite it once
  set.
- Replace the brand and acquisition free-text inputs in `ItemEditor` with a brand select, a
  multi-select acquisition list, a **New source** button creating a lookup row, and a **Has perfect
  variant** checkbox.
- Widen the acquisition settings popup and its listboxes, add full-text tooltips and horizontal
  scrolling for long source names.
- Add one data-preserving migration with deterministic GUIDs for migrated lookup values.

Out of scope: editing or deleting lookup rows beyond adding a new acquisition source, changing
talent names or descriptions, and a separate page for managing brands.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `persistence`: GUID-keyed brand and acquisition lookup tables, the item-to-source link table, the
  perfect-variant flag, and their migration.
- `catalog-sync`: sync populates the brand and acquisition lookup tables and maps item rows to them.
- `item-authoring`: the editor's brand select, acquisition multi-select with a new-source action,
  and perfect-variant checkbox.
- `settings`: the wider, readable acquisition-source popup.

## Impact

- `Division 2 Item Tracker/Models/` and `Division 2 Item Tracker/Data/`: new lookup/link entities,
  `DbContext` mapping, migration, Designer, and snapshot.
- `Division 2 Item Tracker/Services/`: `CatalogSyncService`, `ItemCatalogService`,
  `ItemAuthoringService`, `ItemFields`, and `ItemUrlBuilder` unaffected.
- `Division 2 Item Tracker/Pages/ItemEditor.razor`, `Pages/AcquisitionSourcesDialog.razor`,
  resources, styles, and tests.
- `doc.md`, `DEVELOPING.md`, `AGENTS.md`, and the specs.
