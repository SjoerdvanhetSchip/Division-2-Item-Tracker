# Design

## Context

See `proposal.md` — Why. `Pages/GearMods.razor` currently renders a `.mod-summary` flex line, a
separate `.mod-controls` line with the **Want** select and the add action, then one `.mod-copy` grid row
per copy. `Pages/GearMods.razor.css` is scoped to that page, so the layout can change without touching
other pages.

The page already reloads every mod from `GearModService` after each save, and `GearModState` exposes
`Copies`, `WantedCount`, `Percentage`, and `IsComplete`. Values are clamped and rounded in
`GearModService.Normalize`; `GearModUnitVocabulary` holds the step, precision, and formatting per unit.
There is no component-testing library, so the design keeps logic in a testable static helper rather than
in markup.

## Goals / Non-Goals

**Goals:**

- One header line per mod, with the wanted-count control at its right end.
- Up to three copy editors side by side, each with slider, number box, and remove action.
- A number box that commits with blur or Enter and never shows a value the store does not hold.
- Collapse state that is simple, local, and resets on reload.

**Non-Goals:**

- Changing completion, power, clamping, rounding, or any service behavior.
- Persisting collapse state or wanted counts in new storage.
- Extracting a reusable row component; the page has one row shape.
- Component rendering tests (no test library in the project).

## Decisions

### Header line as a flex row with the name taking the free space

`.mod-summary` stays a flex row with `flex-wrap: wrap`. Order in the markup: name, collected/wanted,
percentage, **Complete** badge, then the want control. The name gets `flex: 1 1 auto` so it absorbs the
slack and pushes the want control to the right edge. Alternative considered: a CSS grid with fixed
columns. Rejected because the names vary in length ("Protection from Elites" against "Armor On Kill")
and a fixed column would either clip the name or waste space.

### Copy columns counted by CSS class, not `auto-fit`

`.mod-copies` uses `grid-template-columns: repeat(N, minmax(0, 1fr))` where `N` is the copy count,
supplied as a `copy-count-N` class on the container. `auto-fit` was rejected: at intermediate widths it
produces a 2 + 1 wrap, which reads worse than three equal columns and contradicts the spec's "side by
side" wording. Below 700px the media query forces one column.

Each editor keeps the three-part layout `minmax(0, 1fr) 6.5rem auto`: slider, number box with its unit
suffix, remove action. The remove button is a compact `×` with an `aria-label` that names the mod and
copy, because a full "Remove" label would crowd a third-width column.

### Number box commits through the vocabulary

A new `GearModUnitVocabulary.TryParse(string?, GearModUnit, out double)` parses with
`NumberStyles.Float` and the invariant culture, matching how the page already parses the slider value.
Keeping it in the vocabulary rather than in `@code` keeps parsing out of the markup and makes it
testable. The box renders the stored roll with `Format`-equivalent precision and a static unit suffix;
the service still owns clamping and rounding, so a typed out-of-range value lands on the bound exactly
as a slider drag would.

`@onchange` on `<input type="number">` fires on blur and on Enter, which is the commit the spec asks
for. No per-keystroke saves: a half-typed "17" must not become a stored roll. A number input normalizes
a trailing zero in the DOM (`12.0` renders as `12`), so the box shows the stored roll as typed and the
unit's precision applies to what is saved rather than to trailing zeros; a text input was rejected
because it loses the spinner, the numeric keypad hint, and native range hints.

### Re-key each editor on the stored value

Blazor does not rewrite an input's DOM value when the rendered attribute did not change, so a rejected
entry (an emptied box, or a typed value clamped back to the stored roll) would leave stale text in the
box. Each `.mod-copy` gets `@key="$"{copy.Id}-{copy.Value}""`, so a reload with a different stored value
re-creates the element. The cost is that focus is lost after a save; that is the same reload the page
already performs and is acceptable for a three-field row.

### Collapse state in two sets on the page

`_collapsedGroups` (`HashSet<GearModGroup>`) and `_collapsedMods` (`HashSet<string>` keyed by mod key)
live in the page's `@code`. Group headings render as `<h2><button aria-expanded="…">…</button></h2>` and
mod names as a button with the same attribute; a collapsed group skips rendering its mod rows, a
collapsed mod skips its copy area. The two sets are independent, so expanding a group restores the mods
with their own collapse state intact. Not persisting the state is deliberate: no schema, no JavaScript,
and the spec only requires expansion to be the default.

Alternative considered: `<details>`/`<summary>`. Rejected because styling a `<summary>` like the existing
`h2` and keeping the header-line controls outside the summary is awkward, and the page already manages
its own view state.

### Compact spacing

`.mod-row` padding drops to `0.5rem 0.75rem` with `0.5rem` between cards, group spacing to `1.25rem`,
and the group heading to `1.1rem`. The `.mod-controls` line disappears; the add action joins the copy
row in a `.mod-copies-row` flex container, so it sits beside the last editor instead of on its own line.

## Risks / Trade-offs

- **Focus drops after a save** → Accepted; the box commits on blur, and the page already reloaded on
  every change. A future in-place update could avoid it.
- **`type="number"` and locale decimal separators** → A comma decimal is unreadable under invariant
  parsing and restores the stored value. Matches the rest of the app, which formats with the invariant
  culture; `step` communicates the expected precision.
- **Three columns between 701px and ~900px are narrow** → The slider keeps its usable range and the
  number box keeps its fixed width; if it proves cramped in review, raising the single-column breakpoint
  is a one-line change that only tweaks the existing media query.
- **A collapsed group hides rows that are keyed** → Blazor keeps their state because the mods are
  re-rendered from the reloaded list on expand; no stored state is held in the DOM.

## Migration Plan

No data or schema change. Deploying is a code-only update; reverting restores the previous layout with no
stored state to unwind.
