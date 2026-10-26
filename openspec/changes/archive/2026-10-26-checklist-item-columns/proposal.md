# Proposal

## Why

Each item currently stacks its name, brand/talent, and acquisition in a narrow line, leaving most of
the window empty on the right and making the list unnecessarily long. The same data reads faster in
aligned columns, and the layout must still work when the window is narrow.

## What Changes

- Each row SHALL lay out its fields in columns: collection checkbox, rarity, name, slot/type, brand or
  variant, talent, drop location, and the ProtoTrack link.
- A column header SHALL label the fields once above the groups. On narrow viewports the labels SHALL
  move with the fields, or the row SHALL switch to a stacked layout with a label per field.
- The layout SHALL be responsive: fields sit side by side when there is room, wrap into fewer columns
  as the viewport narrows, and stack without horizontal scrolling on small screens.
- Long values SHALL be truncated with an ellipsis and SHALL remain available in full (for example
  through a title/tooltip), so a long drop location cannot break the grid.
- The checkbox, item name, and ProtoTrack link SHALL remain operable in every layout.
- No storage, schema, or source change.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `checklist`: the row presentation changes from stacked meta lines to a responsive column layout with
  labels.

## Impact

- `Pages/Items.razor`: the row markup, per-field labels, and the single column header.
- `Pages/Items.razor.css`: the shared grid template, breakpoints, and truncation.
- `doc.md`: the checklist description.
- No service or test changes expected; filtering, grouping, collection, and item links are unchanged.
