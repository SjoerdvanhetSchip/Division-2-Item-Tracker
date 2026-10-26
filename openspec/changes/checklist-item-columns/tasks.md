# Tasks

## 1. Column layout

- [ ] 1.1 Restructure the row markup in `Pages/Items.razor` into labelled fields (rarity, name, type, brand, talent, drop location, link), make only the item name a checkbox label, and add the single column header; build the solution and verify the fields render for a gear and a weapon group.
- [ ] 1.2 Add the shared grid template, the wide/medium/narrow breakpoints, and the truncation rules to `Pages/Items.razor.css`; verify in the running app that the wide layout uses the empty right side, the medium layout wraps to two lines, and the narrow layout stacks without horizontal scrolling.
- [ ] 1.3 Add full-value `title` fallbacks for the truncatable fields and verify a long acquisition and a long talent remain inspectable; verify the checkbox, name label, and ProtoTrack link still work in all three layouts.

## 2. Documentation

- [ ] 2.1 Update the checklist description in `doc.md` for the column layout and its responsive breakpoints; verify it matches the rendered page.

## Workflow follow-up

- Archive the change after the project's review requirements are satisfied.
