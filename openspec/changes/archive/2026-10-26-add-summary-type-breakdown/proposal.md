# Proposal

## Why

The home page cards show one collected percentage per banner. They say how far along Exotics, Named,
Weapons, or Gear is, but not where the remaining items are. A player who wants to finish a category
has to open the checklist and filter type by type. Showing the per-type completion on hover keeps the
dashboard compact while answering that question directly.

## What Changes

- Hovering or keyboard-focusing a summary card SHALL reveal a breakdown of its collected percentage
  per type. The detail is hidden again when the pointer or focus leaves.
- **Exotics** and **Named** SHALL show the gear slots and weapon types in the same grouped order as
  the checklist's slot/type filter when no category is selected: a **Gear** group first, then a
  **Weapons** group, each in canonical order.
- **Weapons** SHALL show only the weapon types; **Gear** SHALL show only the gear slots. Each entry
  SHALL show its type label followed by its rounded collected percentage.
- A type's percentage SHALL be its collected count over its total count within that banner. A type
  with no items in the banner SHALL be omitted.
- The **Other** card SHALL have no type breakdown.
- Move the card and breakdown calculation out of the Razor component so it can be tested without
  rendering.
- No storage or schema change.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `dashboard`: the Exotics, Named, Weapons, and Gear cards gain a hover/focus type breakdown with
  per-type collected percentages and the canonical taxonomy order.

## Impact

- `Services/`: a plain summary/breakdown class that builds the four cards and their type entries,
  reusing the existing category and slot/type vocabularies for labels and order.
- `Pages/Home.razor`: renders the breakdown from that class, with the card as a hover/focus target.
- `Pages/Home.razor.css`: the revealed detail panel and its hover/focus state.
- `Tests/`: coverage for Exotics/Named grouping, Weapons-only and Gear-only entries, percentage
  calculation, omitted empty types, and the Other card.
- `doc.md`: the home page description; `AGENTS.md` follows the test count.
