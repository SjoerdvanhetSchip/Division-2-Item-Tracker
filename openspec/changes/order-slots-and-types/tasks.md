# Tasks

## 1. Canonical order

- [ ] 1.1 Reorder `WeaponTypeVocabulary` to LMG, Assault Rifle, SMG, Shotgun, Marksman Rifle, Rifle, Pistol, align the `WeaponType` enum declaration order with it, and add a canonical rank lookup to both slot vocabularies. Verify `dotnet build "Division 2 Item Tracker.slnx"` succeeds and the updated `SlotVocabularyTests` order expectations pass.
- [ ] 1.2 Update the taxonomy table and ordering note in `doc.md` to the new weapon order, and verify the lists match `GearSlotVocabulary` and `WeaponTypeVocabulary` exactly.

## 2. Slot/type filter

- [ ] 2.1 Update `ChecklistFilterTests` for the new weapon order and add a case that asserts the full canonical weapon sequence from `GetTypeOptions`; verify `dotnet test "Division 2 Item Tracker.slnx"` passes.
- [ ] 2.2 Render the type select in `Pages/Items.razor` as a labelled Gear group followed by a labelled Weapons group when both categories are offered, and as plain options when only one is; verify the build succeeds and, in the running app, the no-category select shows Gear then Weapons with no interleaving.

## 3. Checklist group order

- [ ] 3.1 Add `Services/ChecklistGrouping.cs` with the ordered group record and grouping rule, and add `Tests/ChecklistGroupingTests.cs` covering gear-slot order, weapon-type order, Gear before Weapons before Other, unrecognized groups after recognized ones, case-insensitive raw-text order, and the empty-text label; verify `dotnet test "Division 2 Item Tracker.slnx"` passes.
- [ ] 3.2 Use `ChecklistGrouping` for the headings in `Pages/Items.razor` and update the `/items` row in the `doc.md` page table for the taxonomy ordering; verify the build succeeds and the rendered headings follow Gear, Weapons, Other with the canonical slot and type order.

## 4. Integration verification

- [ ] 4.1 Run `dotnet build "Division 2 Item Tracker.slnx"` and `dotnet test "Division 2 Item Tracker.slnx"`; both succeed, and update the test counts in `doc.md` and `AGENTS.md` if they changed.
- [ ] 4.2 In the running app, check the type select with no category, Gear, and Weapons, plus the group headings for gear, weapons, an unrecognized slot text, and Other; verify each against the `checklist` scenarios.
- [ ] 4.3 Run `openspec validate --all` and verify the change and baseline specs pass.

## Workflow follow-up

- Archive the change after the project's review requirements are satisfied.
