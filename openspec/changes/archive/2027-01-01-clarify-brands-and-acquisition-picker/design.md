# Design

## Context

See `proposal.md` - Why. `ItemBrands` currently has a single global unique `Key`, so a gear brand
and a weapon variant with the same text would collide, and `ItemEditor.razor` shows one brand select
alongside an acquisition multi-select and inline new-source input.

## Goals / Non-Goals

**Goals:**

- Category-scoped brand/variant lookup values enforced by the database, sync, and authoring service.
- A clean item editor with acquisition managed in its own modal.
- Keep Cancel atomic: neither editor nor picker cancel creates lookup rows.

**Non-Goals:**

- Editing or deleting brand lookup rows from the UI.
- Changing the acquisition settings popup or the hidden-source cookies.
- Changing collection or sync-state rules.

## Decisions

### Category-keyed `ItemBrand`

`ItemBrand` gains `Guid CategoryId` referencing `ItemCategories` (only Gear or Weapon) and a unique
`(CategoryId, Key)` index; the global unique `Key` index is removed. Deterministic brand GUIDs are
SHA-256 of `"brand:" + categoryName + ":" + key.ToLowerInvariant()` with version-7/variant bits, so
`Gear/Fox` and `Weapon/Fox` get distinct stable ids.

One migration after `20261231210000_NormalizeBrandsAndAcquisition` adds `CategoryId`, derives each
existing brand row's category from the items referencing it, splits a brand row into two when both
Gear and Weapon items referenced it (remapping each item's `BrandId`), assigns the deterministic
category-aware ids, and enforces NOT NULL plus the new unique index. `Down` merges duplicate keys
back to a single row and drops `CategoryId`, so the migration is reversible.

### Sync and service validation

`CatalogSyncService` upserts brands by `(category, key)` using the category-aware deterministic GUID
for existing keys and `Guid.CreateVersion7()` for new keys, and maps each non-user-owned item's
`BrandId` from its own category plus `CatalogEntry.BrandOrVariant`. `ItemCatalogService` returns
brand rows with their `CategoryId`; `ItemAuthoringService` resolves `BrandId` within the item's
category and rejects a brand belonging to another category.

### Editor brand select and acquisition picker

`ItemEditor.razor` filters brand options by the selected category (Gear brands for Gear, Weapon
variants for Weapons, none for Other) and clears `_brandId` when the category changes. It replaces
the acquisition multi-select and inline new-source input with an **Acquisition sources** button
showing the current selection count; clicking it opens `Pages/AcquisitionPicker.razor`, a dedicated
modal holding the multi-select, the staged **New source** input/button, and OK/Cancel (with Escape
dismissal). Confirming returns selected source ids and staged new names to `ItemEditor`, which saves
them with the item in one `SaveChangesAsync`. Cancelling either modal writes nothing.

Alternative rejected: two independent buttons on the item row (editor and acquisition picker) -
it would save acquisition changes separately from the rest of the item and make the edit flow harder
to reason about.

## Risks / Trade-offs

- **A brand text appears in both Gear and Weapon items** -> the migration splits it into two rows and
  remaps each item; sync then keeps them separate.
- **Brand rows with no referencing items** -> assigned to Gear by default; they are unused and will
  not appear in the Weapon select.
- **Nested modal focus** -> `AcquisitionPicker` handles its own Escape and initial focus, and returns
  focus to the editor's acquisition button on close.
- **Category-aware deterministic ids differ from the previous migration's ids** -> the new migration
  remaps `ItemDetails.BrandId` in the same transaction, so no collection or item data is lost.
