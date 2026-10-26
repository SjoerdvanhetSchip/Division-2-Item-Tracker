# Design

## Context

See `proposal.md` — Why. `ChecklistFilter.Apply` is the single place that decides whether an item
matches the search, and `Item.Acquisition` already holds the cleaned, ` · `-joined acquisition text
that the parser stores. The checklist renders that same field under the item name.

## Goals / Non-Goals

**Goals:**

- Add one more searchable field without changing how the search is triggered or combined with filters.
- Make the new field discoverable from the search box.

**Non-Goals:**

- Searching talent descriptions, attribute summaries, or source URLs.
- Changing how acquisition data is parsed, stored, or refreshed.
- Adding a separate drop-location filter control.

## Decisions

### Add acquisition to the existing OR predicate

Extend `ChecklistFilter.Matches` with
`item.Acquisition.Contains(search, StringComparison.OrdinalIgnoreCase)`. The existing trim, empty
check, and OR semantics stay unchanged, so a drop location combines with rarity, category, type, and
hide-collected exactly like the other searchable fields.

Alternative considered: a searchable-text property on `Item`. Rejected because it duplicates stored
values and adds a persistence concern for no behavioral gain.

### Update the visible hint

Change the input placeholder to
`Search name, talent, brand, slot, or drop location`. Keep the existing `aria-label` as
`Search items`, because the visible hint already describes the fields.

## Risks / Trade-offs

- A short query can match many acquisition strings because they repeat activities and cache names →
  expected search behavior; the existing filters narrow the result.
- Acquisition text contains ` · ` separators and punctuation → substring matching still finds the
  typed text; no tokenization is needed.
- No schema or source change → existing databases keep working.
