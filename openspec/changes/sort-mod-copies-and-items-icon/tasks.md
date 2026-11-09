# Tasks

## 1. Ordered copy read model

- [ ] 1.1 Add `GearModState.CopiesHighestFirst`, ordered by roll descending and then by id, next to `Copies`, and cover it in `Tests/GearModStateTests.cs` with a descending case and an equal-roll case that keeps the stored order; verify `dotnet test "Division 2 Item Tracker.slnx" --filter "FullyQualifiedName~GearModStateTests"` passes.

## 2. Sort toggle on the mods page

- [ ] 2.1 Add the page-level **Sort copies by roll** toggle with `aria-pressed` and a session-only flag, render each mod from `CopiesHighestFirst` when it is on and from `Copies` when it is off, and style the toolbar in `GearMods.razor.css`; verify in the running app that a 3-copy mod shows 6.0, 5.9, 5.9 left to right when sorted, toggling off restores the collected order, and a reload starts unsorted.
- [ ] 2.2 Verify that sorting is display-only after an edit: with sorting on, lower the leftmost copy below its neighbor, confirm it moves toward the right after the save, then turn sorting off and confirm the stored order still holds the edited copy in its collected slot.

## 3. Items navigation icon

- [ ] 3.1 Add `.bi-check2-square-nav-menu` to `Layout/NavMenu.razor.css` with the Bootstrap `check2-square` SVG encoded like the existing rules; verify in the running app that the Items entry shows the icon next to Home and Mods.

## 4. Documentation and integration check

- [ ] 4.1 Describe the sort toggle in the `/mods` paragraph and the page-table row in `doc.md`, update the current-state line in `AGENTS.md`, and bump the documented test count; verify the wording matches the rendered page.
- [ ] 4.2 Run `dotnet build "Division 2 Item Tracker.slnx"` and `dotnet test "Division 2 Item Tracker.slnx"` (0 warnings, all tests passing), run `openspec validate sort-mod-copies-and-items-icon`, and check `/mods` at full width and below 700px.

## Workflow follow-up

- Archive the change after the project's review requirements are satisfied.
