# Proposal

## Why

The mods page is taller than it needs to be: every collected copy stacks its slider, its value, and
its **Remove** button on a separate line, so a mod with three copies takes three rows, and the **Want**
select adds a second line under the name. With 17 mods the page needs a lot of scrolling and is slow to
compare. The slider is also the only input, so entering an exact known roll means nudging a 0.1 step
until it lands.

## What Changes

- Each mod SHALL become a compact row: one header line holding the name on the left and the **Want**
  select on the right, with the collected/wanted count, the power percentage, and the **Complete**
  marker.
- The copy editors of one mod SHALL sit side by side in up to three columns instead of stacking, each
  column holding its slider, its value box, and its remove action.
- Each copy SHALL gain a number box next to its slider that shows the stored roll and accepts a typed
  one. It SHALL save when the user commits it (blur or Enter) through the same clamp and rounding as
  the slider, and SHALL restore the stored value when the text cannot be read.
- Group sections and individual mods SHALL be collapsible and expandable. A collapsed group keeps its
  heading; a collapsed mod keeps its header line. Everything starts expanded and the state is per page
  visit, not stored.
- Narrow viewports SHALL fall back to one column so the controls stay usable.
- No service, storage, schema, or source change; completion and power behave exactly as they do today.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `gear-mods`: the **Mods page** requirement now describes the compact header line and the editable
  value box, and the change adds requirements for the side-by-side copy row, the typed value box, and
  collapsible groups and mods.

## Impact

- `Pages/GearMods.razor`: the header line, the copy row, the value box, and the collapse state and
  toggles.
- `Pages/GearMods.razor.css`: the header layout, the three-column copy grid, the compact spacing, and
  the narrow-width fallback.
- `Models/GearModUnitVocabulary.cs`: a parse helper so the typed value follows the same unit rules as
  the slider, and so the parsing stays out of the markup.
- `Tests/GearModUnitVocabularyTests.cs`: new tests for the parse helper.
- `doc.md`: the `/mods` description and the page table row.
