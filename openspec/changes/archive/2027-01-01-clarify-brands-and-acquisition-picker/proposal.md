# Proposal

## Why

The brand/variant select currently mixes gear brands and weapon variants, so a user can pick a
brand for a weapon or a variant for a gear piece. The acquisition multi-select and inline new-source
input also crowd the item editor, making the modal harder to scan.

## What Changes

- Key `ItemBrands` by category as well as name: a Gear brand row is distinct from a Weapon variant
  row with the same text, and the editor's brand select shows only values for the selected category
  (none for Other). Switching category clears the brand selection.
- Move acquisition selection into a dedicated **Acquisition sources** modal launched from the item
  editor by a button showing the current selection. It holds the multi-select and the **New source**
  staging; confirming returns the chosen sources and staged new names to the editor, which saves them
  with the item. Cancelling the picker changes nothing.
- Add one data-preserving migration for the category-keyed brand table and its deterministic ids.

Out of scope: editing or deleting brand lookup rows, changing the acquisition settings popup, and
changing collection or sync-state rules.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `persistence`: `ItemBrands` gains a category foreign key and `(CategoryId, Key)` uniqueness.
- `catalog-sync`: brand lookup upserts and item brand mapping are category-aware.
- `item-authoring`: category-filtered brand select and a separate acquisition picker modal.

## Impact

- `Division 2 Item Tracker/Models/ItemBrand.cs`, `Data/ItemTrackerDbContext.cs`, and a new migration.
- `Division 2 Item Tracker/Services/CatalogSyncService.cs`, `ItemCatalogService.cs`,
  `ItemAuthoringService.cs`, and `Models/ItemFields.cs`.
- `Division 2 Item Tracker/Pages/ItemEditor.razor`, a new `Pages/AcquisitionPicker.razor`,
  resources, styles, and tests.
- `doc.md`, `DEVELOPING.md`, `AGENTS.md`, and the specs.
