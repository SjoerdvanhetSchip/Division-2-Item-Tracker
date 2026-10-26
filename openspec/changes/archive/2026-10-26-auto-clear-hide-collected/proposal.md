# Proposal

## Why

**Hide collected** can stay on from an earlier session while the user searches for an item they have
already collected. The checklist then says "No items match these filters" even though the item exists,
and the user has to notice the checkbox and clear it manually. When a search is specific enough to be
a deliberate lookup, the checklist should reveal collected matches instead of hiding them, and put the
user's filter back once that lookup is over.

## What Changes

- When the search box holds at least 4 characters (after trimming) and the current filters with
  **Hide collected** enabled match no items while the same filters without it match at least one, the
  checklist SHALL turn **Hide collected** off so the matching items, including collected ones, become
  visible.
- When that search later drops below 4 characters, including an empty box, the checklist SHALL turn
  **Hide collected** back on, but only when the checklist itself turned it off for the search. A
  manual checkbox change SHALL end the automatic behavior, so a filter the user turned off stays off.
- The checkbox SHALL reflect each automatic change; no extra notice is added.
- The automatic changes SHALL happen only while the search text changes. Enabling **Hide collected**,
  changing the rarity, category, or slot/type filter, or a search shorter than 4 characters SHALL NOT
  clear it, and a search of 4 or more characters that stays active SHALL NOT restore it.
- A search that matches nothing with **Hide collected** off, or a state where another filter also
  excludes every match, SHALL keep **Hide collected** on and keep showing the no-match message.
- No storage, schema, source, or collection-state change.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `checklist`: the hide-collected filter is cleared automatically while a long search would otherwise
  hide every match, and restored when that search ends.

## Impact

- `Division 2 Item Tracker/Pages/Items.razor`: explicit input handlers for the search box and the
  checkbox, plus a page field that remembers an automatic clear.
- `Division 2 Item Tracker/Services/ChecklistFilter.cs`: a pure decision helper and the search-length
  threshold next to the existing filter rules.
- `Division 2 Item Tracker/Tests/ChecklistFilterTests.cs`: coverage for the threshold and the
  "would reveal something" condition.
- `doc.md`: the checklist description of search and **Hide collected**.
- No CSS and no `ItemFilters` change; the open `color-code-rarities` change also touches
  `Items.razor`, but only its rarity markup, so the two do not overlap.
