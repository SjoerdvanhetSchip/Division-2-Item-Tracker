# Proposal

## Why

The mods page lists each collected copy in the order it was collected, so comparing rolls means
reading across the row instead of scanning from the strongest copy. The side navigation is also
inconsistent: Home and Mods show an icon, but the Items entry renders blank because its icon class
was never defined in `NavMenu.razor.css`.

## What Changes

- Add a **Sort copies by roll** toggle to the mods page. While it is on, every mod's copy editors are
  ordered by roll from highest to lowest, with the slider and value box of the highest roll on the
  left.
- Keep sorting display-only: the stored order, rolls, collected times, completion, and wanted count do
  not change. Equal rolls keep their stored order, turning the toggle off restores the stored order,
  and a reload starts unsorted.
- Add the missing Items navigation icon rule so Home, Items, and Mods all show an icon. This is
  presentational only and adds no requirement.
- No database migration, no service change, and no stored preference.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `gear-mods`: the mods page gains a requirement for ordering the copy editors by roll, including how
  the toggle behaves and that the ordering is display-only.

## Impact

- `Division 2 Item Tracker/Pages/GearMods.razor` and `GearMods.razor.css`: the toggle, the ordered
  rendering, and the toolbar styling.
- `Division 2 Item Tracker/Models/GearModState.cs`: a read-only copy list ordered highest roll first.
- `Division 2 Item Tracker/Layout/NavMenu.razor.css`: the Items icon rule.
- `Division 2 Item Tracker/Tests/GearModStateTests.cs`: ordering tests.
- `doc.md` and `AGENTS.md`: describe the toggle and the current test count.
- No schema, source, parser, sync, or gear-mod service behavior changes.
