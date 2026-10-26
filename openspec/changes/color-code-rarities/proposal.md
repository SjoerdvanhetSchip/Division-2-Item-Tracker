# Proposal

## Why

The checklist can show every item at once, and the rows currently look the same apart from the item
name. A player cannot tell an exotic from a named item at a glance. Colour-coding the rarity makes the
two groups immediately distinguishable without adding another filter.

## What Changes

- Each row SHALL carry a rarity accent in the project palette: Exotic `#FF6337` and Named `#FFAF10`.
- The accent SHALL be a coloured left edge and a rarity badge rather than body text, so the colours
  stay legible on the light background.
- Each row SHALL also show the rarity as text (`Exotic` or `Named`), so colour is never the only cue.
- A collected row SHALL keep its collected marker and its rarity cue.
- No storage, schema, or source change.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `checklist`: rows gain a rarity colour cue and a text label.

## Impact

- `Pages/Items.razor`: the rarity badge and a rarity class on each row.
- `Pages/Items.razor.css`: the palette custom properties, the accent, the badge, and its responsive
  behavior.
- `doc.md`: the checklist appearance.
- No service or test changes expected because the change is presentational.
