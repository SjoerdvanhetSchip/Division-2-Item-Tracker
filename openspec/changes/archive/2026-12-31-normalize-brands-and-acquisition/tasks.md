# Tasks

## 1. Schema and catalog sync

- [x] 1.1 Add `ItemBrand`, `AcquisitionSource`, and `ItemAcquisitionSource` models; update `ItemDetail` with `BrandId`, `HasPerfectVariant`, and acquisition links; update `Item` convenience members; configure the `DbContext`; add one data-preserving migration with Designer and updated snapshot; verify EF's model differ reports no pending changes and fresh/upgraded databases pass.
- [x] 1.2 Update `CatalogSyncService` to upsert brand and acquisition lookup rows, map non-user-owned items to `BrandId` and `ItemAcquisitionSource` links, and initialize `HasPerfectVariant` from `TalentName` on insert only; update `CatalogSyncServiceTests` and add tests for new lookups, removed links, perfect-variant seeding, and user-owned immunity.

## 2. Services and item editor

- [x] 2.1 Update `ItemCatalogService` to load brand and acquisition links, add `GetBrandsAsync`, and make `GetAcquisitionSourcesAsync` read the lookup table; update `ItemFields` and `ItemAuthoringService` for `BrandId`, `AcquisitionSourceIds`, `HasPerfectVariant`, and staged `NewAcquisitionSources` created atomically with the item (blank/duplicate validation); add xUnit tests.
- [x] 2.2 Update `Pages/ItemEditor.razor`, its resources, and styles: brand select, acquisition multi-select with inline **New source** staging input/button, perfect-variant checkbox, conditional classification fields, auto Raw slot, derived URL, and validation; verify add/edit/cancel and no free-text brand or acquisition inputs.

## 3. Readable acquisition popup

- [x] 3.1 Widen `Pages/AcquisitionSourcesDialog.razor` (`modal-xl`), widen listboxes with horizontal scrolling, add full-text `title` tooltips on options, and keep narrow-window stacking and dark-theme readability; verify the rendered markup and styles.

## 4. Documentation and verification

- [x] 4.1 Update `doc.md`, `DEVELOPING.md`, and `AGENTS.md` for the new lookup tables, perfect-variant flag, editor selections, and popup readability; verify documented names match the code.
- [x] 4.2 Run `dotnet build "Division 2 Item Tracker.slnx"` (0 warnings) and `dotnet test "Division 2 Item Tracker.slnx"` (all tests passing), check a real refresh against the populated database, and run `openspec validate --all`.

## Workflow follow-up

- Commit the proposal on `change/normalize-brands-and-acquisition` with a `spec:` message and wait for review.
- Implement, get a fresh reviewer pass and verifier pass, sync and archive, then merge through the change branch.
