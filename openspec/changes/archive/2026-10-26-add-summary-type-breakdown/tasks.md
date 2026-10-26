# Tasks

## 1. Summary breakdown service

- [x] 1.1 Add `Services/DashboardSummary.cs` with the card and type records and a `Build` method that keeps the existing Exotics, Named, Weapons, Gear, and conditional Other cards; add `Tests/DashboardSummaryTests.cs` for the card labels, counts, and percentages. Verify `dotnet build "Division 2 Item Tracker.slnx"` and the new tests pass.
- [x] 1.2 Extend the breakdown so Exotics and Named produce a Gear group then a Weapons group, Weapons produces only weapon types, and Gear produces only gear slots, all in canonical order and only for occurring types; cover the per-type percentage, an omitted empty type, and an unrecognized type that counts toward the card but has no entry. Verify `dotnet test "Division 2 Item Tracker.slnx"` passes.

## 2. Home page hover detail

- [x] 2.1 Render the breakdown panel in `Pages/Home.razor` and add the hover/focus styling in `Pages/Home.razor.css`, with the card focusable and the panel hidden otherwise; verify the build succeeds and, in the running app, hovering or focusing each of the four cards reveals its entries and the Other card reveals none.
- [x] 2.2 Update the home page description in `doc.md` for the hover/focus type breakdown and verify it matches the rendered cards.

## 3. Integration verification

- [x] 3.1 Run `dotnet build "Division 2 Item Tracker.slnx"` and `dotnet test "Division 2 Item Tracker.slnx"`; both succeed, and update the test counts in `doc.md` and `AGENTS.md` if they changed.
- [x] 3.2 In the running app, check the Exotics, Named, Weapons, and Gear breakdowns for order, grouped Gear/Weapons entries, percentages, hidden empty types, pointer leave, and keyboard focus; verify each against the `dashboard` scenarios.
- [x] 3.3 Run `openspec validate --all` and verify the change and baseline specs pass.

## Workflow follow-up

- Archive the change after the project's review requirements are satisfied.
