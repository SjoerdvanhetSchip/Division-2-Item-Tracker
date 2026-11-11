# Tasks

## 1. Ordered copy read model

- [x] 1.1 Add `GearModState.CopiesHighestFirst`, ordered by roll descending and then by id, next to `Copies`, and cover it in `Tests/GearModStateTests.cs` with a descending case and an equal-roll case that keeps the stored order; verify `dotnet test "Division 2 Item Tracker.slnx" --filter "FullyQualifiedName~GearModStateTests"` passes.

## 2. Sort button on the mods page

- [x] 2.1 Add the page-level **Sort copies by roll** button with a session-only flag, render each mod from `CopiesHighestFirst` once it has been pressed and from `Copies` before, and style the toolbar in `GearMods.razor.css`; verify in the running app that a 3-copy mod shows 6.0, 5.9, 5.9 left to right after the click, that the button reports no pressed state, and that a reload starts unsorted.
- [x] 2.2 Verify that sorting is display-only after an edit: sort the copies, lower the leftmost copy below its neighbor, confirm it moves toward the right after the save, then reload and confirm the stored order still holds the edited copy in its collected slot.

## 3. Items navigation icon

- [x] 3.1 Add `.bi-check2-square-nav-menu` to `Layout/NavMenu.razor.css` with the Bootstrap `check2-square` SVG encoded like the existing rules; verify in the running app that the Items entry shows the icon next to Home and Mods.

## 4. Documentation and integration check

- [x] 4.1 Describe the sort button in the `/mods` paragraph and the page-table row in `doc.md`, update the current-state line in `AGENTS.md`, and bump the documented test count; verify the wording matches the rendered page.
- [x] 4.2 Run `dotnet build "Division 2 Item Tracker.slnx"` and `dotnet test "Division 2 Item Tracker.slnx"` (0 warnings, all tests passing), run `openspec validate sort-mod-copies-and-items-icon`, and check `/mods` at full width and below 700px.

## Workflow follow-up

- Archive the change after the project's review requirements are satisfied.
