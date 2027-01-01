# Tasks

## 1. Category-keyed brands

- [ ] 1.1 Add `CategoryId` FK and category-scoped unique index to `Models/ItemBrand.cs` and `Data/ItemTrackerDbContext.cs`; add one migration after `20261231210000_NormalizeBrandsAndAcquisition` (with Designer and snapshot) that derives categories from referencing items, splits mixed rows, assigns category-aware deterministic GUIDs, and remaps `ItemDetails.BrandId`; verify with EF's model differ and fresh/legacy upgrade tests.
- [ ] 1.2 Update `CatalogSyncService` to upsert and map brands by `(category, key)`, `ItemCatalogService` to return brand rows with `CategoryId`, and `ItemAuthoringService` to validate the brand against the item's category; add/update xUnit tests for same text in both categories, cross-category rejection, and user-owned immunity.

## 2. Editor and acquisition picker

- [ ] 2.1 Update `Pages/ItemEditor.razor`: filter the brand select by category, clear the brand on category change, and replace the inline acquisition controls with an **Acquisition sources** button showing the selection count and opening `AcquisitionPicker`; update resources and tests.
- [ ] 2.2 Add `Pages/AcquisitionPicker.razor` (+ resources/styles) with the acquisition multi-select, staged **New source** input/button (blank/duplicate validation), OK/Cancel, Escape dismissal, and initial focus; confirm returns selected source ids and staged names to the editor without writing until the item is saved.

## 3. Documentation and verification

- [ ] 3.1 Update `doc.md`, `DEVELOPING.md`, and `AGENTS.md` for category-keyed brands and the acquisition picker; verify names match the code.
- [ ] 3.2 Run `dotnet build "Division 2 Item Tracker.slnx"` (0 warnings) and `dotnet test "Division 2 Item Tracker.slnx"` (all tests passing), smoke-check the item modal and picker, and run `openspec validate --all`.

## Workflow follow-up

- Commit the proposal on `change/clarify-brands-and-acquisition-picker` with a `spec:` message and wait for review.
- Implement, get a fresh reviewer pass and verifier pass, sync and archive, then merge through the change branch.
