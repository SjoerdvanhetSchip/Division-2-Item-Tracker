# Tasks

## 1. Model, migration, and catalog sync

- [ ] 1.1 Add `IsUserOwned` to `Item` and a `PendingItemRemoval` entity; add the EF Core mapping, a new migration after `20261206120000_NormalizeCatalogSchema`, and the updated snapshot/Designer; verify a fresh database and an upgraded database both pass.
- [ ] 1.2 Change `CatalogSyncService` to skip user-owned items during updates, adoption, and removal detection, and to record pending removals instead of deactivating; extend `SyncResult` with the pending count; update `CatalogSyncServiceTests` and add tests for pending removals, keep immunity, and returning items.
- [ ] 1.3 Add `ItemAuthoringService` (add, edit, deactivate pending, keep pending) with validation, `local:<guid>` source ids, and collection-state preservation, plus xUnit tests for all four actions.

## 2. Checklist UI

- [ ] 2.1 Add the pending-removals panel with **Deactivate** and **Keep** actions to `Pages/Items.razor` and its resources; verify both actions update the database and the visible list.
- [ ] 2.2 Add `Pages/ItemEditor.razor` modal with every required item field and validation, triggered by **Add item** next to **Refresh catalog** and an edit button beside each row's external link; verify add, edit, cancel, and invalid input.
- [ ] 2.3 Add `AcquisitionSources` splitting and the checklist filter against hidden sources; verify single-source, multi-source, and empty-acquisition items.

## 3. Settings UI

- [ ] 3.1 Add the hidden-source preference cookie helper, extend `Pages/Settings.razor` with the two listboxes and move buttons, and add its resources; verify hiding, unhiding, reload persistence, and an unreadable cookie.

## 4. Documentation and verification

- [ ] 4.1 Update `doc.md`, `DEVELOPING.md`, `AGENTS.md`, and the hand-over guide for pending removals, user-owned items, item editing, and hidden acquisition sources; verify the documented behavior matches the code.
- [ ] 4.2 Run `dotnet build "Division 2 Item Tracker.slnx"` (0 warnings) and `dotnet test "Division 2 Item Tracker.slnx"` (all tests passing), check a real refresh against the populated database, and run `openspec validate --all`.

## Workflow follow-up

- Commit the proposal on `change/catalog-user-controls` with a `spec:` message and wait for review.
- Implement, review, verify, sync and archive, then merge through a Pull Request.
