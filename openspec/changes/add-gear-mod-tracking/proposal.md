# Proposal

## Why

The tracker covers every exotic and named item, but the gear mods that finish a build are still
tracked outside it. A mod is not a one-off unlock: a build needs one to three copies, and each copy
rolls between the mod's own minimum and maximum. A single checkbox cannot express the wanted count,
the roll of each copy, or whether those copies are at the top of their range, and the home page gives
no signal that the mod collection is unfinished. Completion has to reflect both the count and the
power of the copies, or a mod with minimum rolls would look finished.

ProtoTrack has no gear-mod catalog page. Mods therefore cannot be read like items without inventing
a source. A fixed list in code keeps the source boundary unchanged, needs no network access, and
still gives the user a useful set to track.

## What Changes

- Add a fixed gear-mod catalog in code, grouped as **Offensive**, **Defensive**, and **Utility**.
  Each mod has a stable key, a name, a unit, and a minimum and maximum roll.
- The final mod list and its min/max values are still pending from the user's Google Docs **mods**
  tab. `design.md` holds a provisional table, and task 0.1 records the handoff. Implementation must
  not start until the complete list arrives.
- For each mod the user SHALL choose a wanted count of **1**, **2**, or **3**. The default SHALL be
  1, and the choice SHALL persist.
- For each collected copy the user SHALL record the roll on a slider between the mod's minimum and
  maximum. A mod SHALL hold at most three collected copies, and adding one SHALL store the time.
- A mod's completion SHALL combine its wanted count with the power of its copies. A copy's power
  SHALL be its roll over the mod's maximum; the best wanted copies SHALL count, and a mod SHALL be
  100% only when the wanted count is collected at the maximum roll. Lowering the wanted count SHALL
  keep the collected copies, and extra copies SHALL NOT count beyond the wanted count.
- The overall gear-mod counter SHALL average the mods' power-weighted completion. Its count SHALL be
  the number of mods at 100%, and its percentage SHALL reach 100% only when every mod has its wanted
  count at maximum power.
- Add a `/mods` page that shows the mods in their groups and saves every change immediately.
- Add a **Gear mods** card to the home page with the fully complete and total mod counts, the average
  power percentage, and a link to `/mods`.
- Add the mods page to the navigation menu.
- Store the wanted counts and collected copies in SQLite through a new EF Core migration.
- No change to the ProtoTrack source, the item catalog, or item collection state.

## Capabilities

### New Capabilities

- `gear-mods`: the fixed catalog, the wanted count per mod, the rolls of collected copies, progress,
  and the `/mods` page behavior.

### Modified Capabilities

- `app-host`: the navigation menu also links to the gear-mod page.
- `dashboard`: the home page gains a gear-mod summary card and entry point.
- `persistence`: the schema gains the gear-mod target and copy tables through a migration that keeps
  the existing item and collection data.

## Impact

- `Models/`: the gear-mod group and vocabulary, the catalog definition, the target and copy entities,
  and the read model.
- `Services/`: the fixed catalog, a service for targets and copies, and the home card calculation.
- `Data/`: the context sets and a new migration.
- `Pages/`: a new `GearMods.razor` page and its scoped CSS; the home page card and link.
- `Layout/NavMenu.razor`: the mods link.
- `Tests/`: catalog validation, service behavior, the home card, and the migration.
- `doc.md`, `README.md`, and `AGENTS.md`: the new capability, pages, data model, and test count.
