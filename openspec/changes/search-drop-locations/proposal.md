# Proposal

## Why

The checklist search covers name, talent, brand, and slot, but not the stored acquisition text. A
player who remembers where an item drops — an activity, a boss, a cache, or a vendor — cannot search
for it and has to scan the whole list.

## What Changes

- The search SHALL also match the acquisition (drop location) text, case-insensitively, as the user
  types.
- The search box hint SHALL mention drop location so the capability is discoverable.
- Search SHALL continue to match name, talent name, brand or variant, and raw slot text, and SHALL
  combine with every other filter.
- No storage, schema, or source change.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `checklist`: the search requirement gains acquisition/drop-location matching.

## Impact

- `Services/ChecklistFilter.cs`: add acquisition to the existing match predicate.
- `Tests/ChecklistFilterTests.cs`: coverage for a drop-location match and case-insensitive matching.
- `Pages/Items.razor`: the search placeholder.
- `doc.md`: the checklist search description; `AGENTS.md` follows the test count.
