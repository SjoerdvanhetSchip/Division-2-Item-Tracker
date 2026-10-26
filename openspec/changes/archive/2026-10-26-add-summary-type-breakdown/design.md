# Design

## Context

See `proposal.md` — Why. The home page currently builds its five cards inside `Pages/Home.razor` with
`BuildSummary`, and the only CSS is a static grid of cards. The canonical category, gear-slot, and
weapon-type labels and order already live in `ItemCategoryVocabulary`, `GearSlotVocabulary`, and
`WeaponTypeVocabulary`, so the breakdown can reuse them instead of duplicating order rules.

## Goals / Non-Goals

**Goals:**

- Compute the card totals and the per-type breakdown in one plain, testable class.
- Reuse the existing vocabulary order and labels for every breakdown.
- Reveal the detail without reflowing the summary grid.

**Non-Goals:**

- No change to the card totals, percentages, or the Other card.
- No navigation or filtering from a breakdown entry.
- No storage or schema change.

## Decisions

### A dashboard summary service owns the cards and breakdowns

Add `Services/DashboardSummary.cs` with three records — `SummaryType` (`Label`, `Collected`, `Total`,
`Percentage`), `SummaryTypeGroup` (`Label`, `Types`), and `SummaryCard` (`Label`, `Collected`,
`Total`, `Percentage`, `Groups`) — plus a `Build(items)` method returning the cards in display order:
Exotics, Named, Weapons, Gear, then Other when it has items.

- Exotics and Named take their rarity slice and produce a Gear group followed by a Weapons group.
- Weapons takes the Weapon category and produces only a Weapons group; Gear takes the Gear category
  and produces only a Gear group.
- A type is included only when it occurs in that card. Entries use the vocabulary labels and rank,
  and each percentage is `Math.Round(100.0 * collected / total)`, matching the card calculation.
- An item with an unrecognized slot/type still counts toward the card total but has no type entry,
  because there is no canonical label to show.
- The Other card has no groups.

Alternative considered: extending `ChecklistGrouping`. Rejected because that service groups every
row, including unrecognized raw text, while the dashboard only wants recognized types and also needs
per-type counts.

### The card itself is the hover and focus target

`Pages/Home.razor` renders a breakdown panel inside each card when `Groups` is non-empty, and gives
the card `tabindex="0"` so keyboard focus reaches it. CSS reveals the panel with
`.summary-card:hover` and `.summary-card:focus-within`, and hides it otherwise. Group labels are
rendered only when a card has more than one group, matching the checklist filter.

The panel is absolutely positioned inside the card (`position: relative` on the card), so revealing
it does not resize the grid or move the other cards. It is plain text, so it needs no JavaScript and
works in the existing Interactive Server render.

Alternative considered: expanding the card in normal flow. Rejected because a card growing on hover
would shift the entire grid and make the pointer leave the target.

## Risks / Trade-offs

- **Overlay clips or covers neighboring cards** → keep the panel inside the card bounds, above its
  own content, and verify at the narrowest grid column in the running app.
- **Hover-only information is inaccessible** → the card is focusable and the panel also opens on
  `:focus-within`, so keyboard users get the same detail.
- **Touch has no hover** → focusing the card by tapping opens the panel on the same CSS rule.
- **Percentage rounding disagrees with a manual count** → use the same `Math.Round` rule as the card
  percentage and cover a fractional case in the tests.
