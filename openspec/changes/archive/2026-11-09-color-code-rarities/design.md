# Design

## Context

See `proposal.md` — Why. `ItemRarity` has exactly two values, `Exotic` and `Named`. `Pages/Items.razor`
already sets `is-collected` on `.item-row`, and the checklist styles are scoped in
`Pages/Items.razor.css`. The column-layout change will also touch `.item-row`, so the rarity styling
must stay independent of the row's display mode.

## Goals / Non-Goals

**Goals:**

- A consistent two-colour palette that is defined once.
- A row-level cue plus a text label that works for colour-blind users.
- A cue that composes with the collected state and the responsive column layout.

**Non-Goals:**

- New rarity values or a rarity filter.
- Theming the rest of the app.
- Changing group order, filters, or collection behavior.

## Decisions

### Palette as CSS custom properties

Define `--rarity-exotic: #ff6337` and `--rarity-named: #ffaf10` in the checklist scope. A rarity class
on `.item-row` (`rarity-exotic` or `rarity-named`) sets `--rarity-colour`, and the left border and
badge consume it. Alternative considered: inline styles per row. Rejected because it duplicates the
palette and makes the column and hover styles harder to compose.

### Badge instead of coloured name text

Use a small badge with dark text on the rarity colour. `#FFAF10` on white is too low-contrast for
text; a filled badge with `#212529` text keeps the requested hex visible while staying readable. The
left border gives the row-level cue. The item name keeps its existing collected colour.

### Keep the rarity rule to the edge and the badge

The rarity class owns `border-left` and the badge only; it does not set `display`, padding, or the
grid template. The column-layout change owns the row layout, so both changes can be applied in either
order without fighting over `.item-row`.

## Risks / Trade-offs

- Orange and yellow accents can compete with the collected green name → keep the accent on the edge and
  badge, not the name, and check a collected row.
- Two vivid badges could dominate the row → keep the badge small and the left border thin.
- The colours are fixed by the user → define them once in CSS so a future change is a one-line edit.
