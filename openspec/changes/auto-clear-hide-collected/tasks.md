# Tasks

## 1. Filter rule

- [ ] 1.1 Add `MinimumRevealSearchLength`, `IsSearchSpecific`, and `ChecklistFilter.ShouldRevealCollected` to `Division 2 Item Tracker/Services/ChecklistFilter.cs` using the four conditions in `design.md`, and verify `dotnet build "Division 2 Item Tracker.slnx"` succeeds.
- [ ] 1.2 Add xUnit tests to `Division 2 Item Tracker/Tests/ChecklistFilterTests.cs` for the three/four-character boundary after trimming, a long search that reveals collected matches, a search that matches nothing either way, a rarity/category/type filter that excludes every match, and an already-disabled filter; verify `dotnet test "Division 2 Item Tracker.slnx"` passes.

## 2. Checklist wiring

- [ ] 2.1 Extract `CurrentFilters` in `Division 2 Item Tracker/Pages/Items.razor`, bind the search input with `value` and `@oninput`, and bind the checkbox with `checked` and `@onchange`. Track an automatic clear in `_hideCollectedClearedForSearch`, restore **Hide collected** when the search drops below four characters, and reset the flag on a manual checkbox change; verify in the running app that four matching characters uncheck the box and show the collected row, and that shortening or clearing the search checks it again.
- [ ] 2.2 Verify in the running app that manually unchecking **Hide collected** and then clearing the search leaves it unchecked, that manually re-checking it during a long search leaves it checked after the search is cleared, and that three characters, a non-matching four-character search, and a category/rarity filter that excludes every match keep it checked with "No items match these filters" shown.

## 3. Documentation

- [ ] 3.1 Update the `/items` checklist description in `doc.md` with the temporary search/hide-collected rule, and verify it matches the behavior implemented in task 2.

## Workflow follow-up

- Archive the change after the project's review requirements are satisfied.
