# Tasks

## 1. Typed value parsing

- [ ] 1.1 Add `GearModUnitVocabulary.TryParse(string? text, GearModUnit unit, out double value)` next to the existing step and precision helpers, parsing with the invariant culture, and add `Tests/GearModUnitVocabularyTests.cs` covering a whole percent, a one-decimal percent, armor points, a value with a decimal on armor, and unreadable text; verify `dotnet test "Division 2 Item Tracker.slnx"` passes.

## 2. Compact header line

- [ ] 2.1 Move the **Want** select into the header line in `Pages/GearMods.razor`, after the percentage and the **Complete** marker, and drop the separate `.mod-controls` line; make `.mod-summary` a wrapping flex row where `.mod-name` absorbs the slack so the select sits at the right edge, following `design.md`; build and verify a mod with a long name and a mod with the badge both keep one header line at full width and wrap without hiding the select when the window narrows.

## 3. Side-by-side copy editors

- [ ] 3.1 Lay the copy editors out in one row that uses `copy-count-1`, `copy-count-2`, and `copy-count-3` classes for the column count, add the 700px single-column media query, and move the **Add collected copy** action and the empty message beside the editors in a flex row; build and verify a 1-copy, a 2-copy, and a 3-copy mod show one, two, and three equal columns, and that the editors stack below 700px.

## 4. Editable value box

- [ ] 4.1 Render a number box beside each slider with the stored roll, the unit's step and precision, a unit suffix, and a compact remove action; commit through the new parse helper on change, reload on success, and re-key each editor on its stored value so a rejected entry shows the stored roll again; build and verify typing a roll updates the slider, a value above the maximum lands on the maximum, and an emptied box restores the stored roll.

## 5. Collapsible groups and mods

- [ ] 5.1 Add the group and mod toggle buttons with `aria-expanded` and the two `HashSet` collapse sets in `Pages/GearMods.razor`, hide mod rows inside a collapsed group and the copy area inside a collapsed mod, and start everything expanded; build and verify a collapsed group keeps its heading, a collapsed mod keeps its header line, expanding a group keeps a previously collapsed mod collapsed, and a reload expands everything again.

## 6. Documentation and integration check

- [ ] 6.1 Update the `/mods` paragraph and the `/mods` row in the page table in `doc.md` for the compact header, the side-by-side editors, the value box, and the collapse behavior; verify the wording matches the rendered page.
- [ ] 6.2 Run `dotnet build "Division 2 Item Tracker.slnx"` and `dotnet test "Division 2 Item Tracker.slnx"` (0 warnings, all tests passing) and check `/mods` in the running app at full width and below 700px, confirming completion, power, clamping, and the stored-state reload still behave as before.

## Workflow follow-up

- Archive the change after the project's review requirements are satisfied.
