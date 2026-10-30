# Tasks

## 0. Blocked input

- [ ] 0.1 Ask the user for the complete gear-mod list from the Google Docs **mods** tab before starting implementation: [the mods tab](https://docs.google.com/spreadsheets/d/1NJNMHs8s837V5HSPMgIjfSmq44X47wlqv4XioE9QRd0/edit?gid=665608229). Get the mod name, group, minimum, and maximum for every mod, replace the provisional table in `design.md`, and do not implement section 1 until the list arrives. The link is private, so the user must paste the rows, export the tab, or share it.

## 1. Catalog and model

- [ ] 1.1 Add `GearModGroup`, `GearModGroupVocabulary`, `GearModDefinition`, and `GearModCatalog` using the complete list from task 0.1 (not the provisional table), with stable keys, canonical group order, and min/max values on the 0.1 grid; build the solution.
- [ ] 1.2 Add `GearModTarget`, `GearModCopy`, and the `GearModState` read model with its power-weighted completion, percentage, and complete-at-maximum calculation; configure `GearModTargets` and `GearModCopies` in `ItemTrackerDbContext`, including the 64-character `ModKey` limit and the copy index; build the solution.

## 2. Persistence

- [ ] 2.1 Generate the `AddGearModTracking` migration, inspect that it creates only the two tables and the `ModKey` index, and verify a fresh database and a copy of an existing database both migrate without touching `Items` or `SyncStates`.
- [ ] 2.2 Extend `DatabaseInitializerTests` to assert the new tables after a fresh migration and that an upgraded database keeps every item's collection timestamp; run the tests.

## 3. Service

- [ ] 3.1 Add `GearModService` with `GetModsAsync`, `SetWantedCountAsync`, `AddCopyAsync`, `SetCopyValueAsync`, and `RemoveCopyAsync`; validate the 1-3 wanted count, reject a fourth copy, clamp and round rolls to one decimal, stamp `CollectedUtc` from `TimeProvider`, compute power as roll over maximum using the best wanted copies, mark complete only when every counted copy is at maximum, ignore catalog keys that are no longer defined, and throw on unknown writes; register it scoped in `Program.cs`.
- [ ] 3.2 Add tests for the catalog (unique keys, groups present, minimum below maximum, one-decimal bounds) and for every service scenario in the `gear-mods` delta, including partial power, minimum-roll credit, best-copy selection, count-without-maximum, extra copies, lowered targets, and the overall average; use `SqliteTestDatabase` and `TestTimeProvider`; run the tests.

## 4. UI

- [ ] 4.1 Add `Pages/GearMods.razor` (`/mods`) and its scoped CSS: loading state, group sections in canonical order, wanted-count select, collected/wanted counts, power percentage, a complete marker only at 100%, add and remove copy actions, a labeled 0.1-step slider per copy, inline error naming the mod, reload of stored state after a failed save, and an empty-catalog message.
- [ ] 4.2 Add `DashboardSummary.BuildGearModCard`, give `SummaryCard` its detail label, load the mods on `Pages/Home.razor`, render the **Gear mods** card after the item cards with the complete count and average power, and add the link to `/mods`; build the solution.
- [ ] 4.3 Add the **Mods** link to `Layout/NavMenu.razor`.
- [ ] 4.4 Run the app against a fresh database and against a copy of an existing database: change a wanted count, add, move, and remove copies, confirm the percentage and complete marker react to power, refresh and restart to confirm persistence, check the home card and group order, and confirm the item checklist is unchanged.

## 5. Tests

- [ ] 5.1 Add `DashboardSummaryTests` cases for the gear-mod card: fully complete over total with the average power, a partly powered set, the all-complete 100% case, and the 0/0 empty case.
- [ ] 5.2 Run `dotnet build "Division 2 Item Tracker.slnx"` and `dotnet test "Division 2 Item Tracker.slnx"` from the repository root; record the new test count.

## 6. Documentation

- [ ] 6.1 Update `doc.md`: the purpose (mods alongside items), the fixed code catalog and why it is not synced, the two new tables, the power-weighted completion rule, the `/mods` page, the home card, the seed table or a pointer to it, and the verification steps and counts.
- [ ] 6.2 Update `README.md` so the public description, run notes, and layout mention gear mods and `/mods`.
- [ ] 6.3 Update `AGENTS.md` where it describes the pages, data model, test count, or source boundary, so it matches the implemented behavior.

## Workflow follow-up

- Archive the change after the project's review requirements are satisfied.
