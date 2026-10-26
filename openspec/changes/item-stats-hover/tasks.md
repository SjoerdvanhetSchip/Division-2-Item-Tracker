# Tasks

## 1. Detail helper

- [x] 1.1 Add `Services/ItemDetails.cs` with `SplitAttributes`, `HasAttributes`, and `BuildWikiSearchUrl`; add `Tests/ItemDetailsTests.cs` for a multi-attribute summary, an empty summary, and a name with spaces and an apostrophe; run `dotnet test "Division 2 Item Tracker.slnx"` and verify the new and existing tests pass.

## 2. Hover detail

- [x] 2.1 Render the stats panel on `.item-row` with the attribute list and the wide-layout talent section, and render the narrow-layout talent popover on the talent field in `Pages/Items.razor`; add `tabindex="0"` to targets that have detail and build the solution.
- [x] 2.2 Add the popover positioning, hover/focus visibility, the `max-width: 700px` talent split, `:has()` suppression, and the panel height limit to `Pages/Items.razor.css`; verify in the running app that a wide row's panel includes stats and talent, a narrow row moves the talent to its own hover without showing both panels, keyboard focus opens the right panel, and the last row is not clipped.
- [x] 2.3 Verify the fallback panel shows the missing-stats note and a working Fandom search link for an item without attributes, and that opening the link does not trigger a server-side wiki request.
- [x] 2.4 Add `wwwroot/js/item-hover.js` and register it from `Pages/Items.razor`; flip the active panel above its anchor when it does not fit below and there is more room above.
- [x] 2.5 Add the `opens-up` rules to `Pages/Items.razor.css`; verify a row near the bottom of the window and the last row at the end of the page open upward without moving the page, while a row near the top still opens downward.

## 3. Documentation

- [x] 3.1 Update the checklist description in `doc.md` for the stats and talent hover, the wide/narrow talent split, the wiki link fallback, and the no-new-source boundary, and update the test counts in `doc.md` and `AGENTS.md` if the suite grew; verify the description matches the page.
- [x] 3.2 Document the upward flip in `doc.md` and keep the module's placement behavior described next to the hover text.

## 4. Integration verification

- [x] 4.1 Run `dotnet build "Division 2 Item Tracker.slnx"` and `dotnet test "Division 2 Item Tracker.slnx"`; both succeed and the manual checklist scenarios from the `checklist` delta pass.
- [x] 4.2 Run `openspec validate --all` and verify the change and the baseline specs pass.

## Workflow follow-up

- Archive the change after the project's review requirements are satisfied.
