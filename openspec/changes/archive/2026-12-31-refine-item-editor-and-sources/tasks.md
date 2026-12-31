# Tasks

## 1. Item editor simplification

- [ ] 1.1 Add `Services/ItemUrlBuilder.cs` deriving the ProtoTrack URL from rarity, category, and name (page mapping and hyphenated slug), and update `ItemAuthoringService` to set `ItemDetails.SourceUrl` on add/edit and reject a missing classification for Gear/Weapons; add xUnit tests for the URL mapping, slug, and validation.
- [ ] 1.2 Update `Pages/ItemEditor.razor` and its resources/styles: show Gear slot + Raw slot only for Gear, Weapon type + Raw slot only for Weapons, neither for Other; auto-fill Raw slot from the chosen canonical label; remove the SourceUrl input; verify conditional visibility, auto-fill, validation, add, and edit.

## 2. Acquisition-source popup

- [ ] 2.1 Add `Services/AvailableAcquisitionSources.cs` with its `d2it.availableAcquisitionSources` cookie, disjointness against hidden sources, and tests for persistence, escaping, and an unreadable cookie.
- [ ] 2.2 Add `Pages/AcquisitionSourcesDialog.razor` with three listboxes (Always available, Possible hidden, Hidden), move buttons, staged Save/Cancel, Escape dismissal, and localized resources; verify each source appears in exactly one list, saving persists, and cancel changes nothing.
- [ ] 2.3 Replace the inline listboxes in `Pages/Settings.razor` with a **Manage acquisition sources** button opening the popup, and update its resources/styles; verify the button and popup work and the settings page renders cleanly.

## 3. Documentation and verification

- [ ] 3.1 Update `doc.md`, `DEVELOPING.md`, and `AGENTS.md` for the derived URL, conditional editor fields, and three-list popup; verify the documented cookie names and behavior match the code.
- [ ] 3.2 Run `dotnet build "Division 2 Item Tracker.slnx"` (0 warnings) and `dotnet test "Division 2 Item Tracker.slnx"` (all tests passing), smoke-check `/settings` and the item modal, and run `openspec validate --all`.

## Workflow follow-up

- Commit the proposal on `change/refine-item-editor-and-sources` with a `spec:` message and wait for review.
- Implement, get a fresh reviewer pass and verifier pass, sync and archive, then merge through the change branch.
