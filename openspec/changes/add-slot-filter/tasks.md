# Tasks

## 1. Baseline the current schema

- [ ] 1.1 Hand-author `Data/Migrations/` with an `InitialCreate` migration and a model snapshot that match the current `ItemTrackerDbContext` (the `Items` and `SyncStates` tables and their two explicit indexes), because `dotnet-ef` and the Design package are unavailable offline. Verify `dotnet build "Division 2 Item Tracker.slnx"` succeeds and applying the migration to a temporary SQLite file creates the same tables, columns, and indexes as the existing `itemtracker.db`.

## 2. Two-level taxonomy

- [ ] 2.1 Add `Other` to `ItemCategory`, add `Models/GearSlot.cs` and `Models/WeaponType.cs` with the six gear slots and seven weapon types, and add `GearSlotVocabulary` and `WeaponTypeVocabulary` with the ordered labels, `TryParse`, and `Label`. Verify `dotnet test "Division 2 Item Tracker.slnx"` passes new vocabulary tests for known text, case-insensitive text, unknown text, canonical labels, and order.
- [ ] 2.2 Document the two-level taxonomy (Category: Gear, Weapons, Other; the six gear slots; the seven weapon types; the raw slot text) in `doc.md` and verify the lists and order match the vocabulary types.

## 3. Parser, catalog entry, and sync

- [ ] 3.1 Add nullable `GearSlot` and `WeaponType` to `CatalogEntry` and `Item`; classify the type within the entry's category in `ProtoTrackItemParser`; return Other when the category cannot be determined; add `CatalogPageValidator` and call it from `ProtoTrackCatalogSource`; store and compare both classifications in `CatalogSyncService`. Verify `dotnet build "Division 2 Item Tracker.slnx"` succeeds.
- [ ] 3.2 Extend `ProtoTrackItemParserTests` for a gear slot, a weapon type, case-insensitive text, an unknown type that stays verbatim with no type, a type from the other category, and an unknown category that becomes Other. Verify those tests pass with `dotnet test "Division 2 Item Tracker.slnx"`.
- [ ] 3.3 Add `CatalogPageValidatorTests` for an empty page, an all-Other page, and a mixed page; verify the first two throw with the page URL and the mixed page passes. Run `dotnet test "Division 2 Item Tracker.slnx"`.
- [ ] 3.4 Extend `CatalogSyncServiceTests` so `BuildEntry` supplies the category and nullable types, and cover storing a gear slot and a weapon type, empty types for unknown text, an Other entry, updating on a type change, reclassifying an item, and keeping `CollectedUtc`. Verify those tests pass with `dotnet test "Division 2 Item Tracker.slnx"`.
- [ ] 3.5 Update the data-flow and data-model sections of `doc.md` for the two classification columns and the Other fallback, and verify the description matches the parser, validator, and sync behavior.

## 4. Checklist slot/type filter

- [ ] 4.1 Add `Services/ItemTypeOption.cs`, `Services/ItemFilters.cs`, and `Services/ChecklistFilter.cs` with `GetTypeOptions`, `NormalizeType`, `Apply`, and the slot-aware search match. Verify `dotnet build "Division 2 Item Tracker.slnx"` succeeds.
- [ ] 4.2 Add `Tests/ChecklistFilterTests.cs` covering options under All, Gear, Weapons, and Other; gear slots before weapon types; only occurring options; resetting a type that no longer applies; combined rarity, category, and type filters; and searching a known and an unknown slot text. Verify those tests pass with `dotnet test "Division 2 Item Tracker.slnx"`.
- [ ] 4.3 Add the type select to `Pages/Items.razor`, add Other to the category options with Gear, Weapons, and Other labels, update the group label so Other is not shown as Weapons, bind the type options to `GetTypeOptions`, apply `ItemFilters`, hide the type select under Other, and call `NormalizeType` after a category change and after a catalog reload. Verify `dotnet build "Division 2 Item Tracker.slnx"` succeeds and, in the running app with a temporary Other item, Weapons narrows to weapon types, Gear narrows to gear slots, changing category resets an incompatible type, and Other filters the item.
- [ ] 4.4 Update the `/items` row of the `doc.md` page table for the category and slot/type filters and verify the description matches the rendered controls.

## 5. Dashboard Other summary

- [ ] 5.1 Add the Other summary to `Pages/Home.razor` only when at least one active item is in the Other category. Verify with a temporary Other item in a copy of the database that the card appears with its counts and disappears when the item is removed.
- [ ] 5.2 Update the home-page description in `doc.md` for the conditional Other summary and verify it matches the rendered cards.

## 6. Schema migration and startup

- [ ] 6.1 Map `GearSlot` and `WeaponType` in `ItemTrackerDbContext` as nullable strings with a maximum length, and replace the `(IsActive, Category, Slot)` index with `(IsActive, Category, GearSlot, WeaponType)`. Verify `dotnet build "Division 2 Item Tracker.slnx"` succeeds.
- [ ] 6.2 Hand-author the `AddItemSlotClassification` migration and update the model snapshot: add the nullable `GearSlot` and `WeaponType` columns, backfill them from `Category` and `Slot` with a case-insensitive `CASE`, leave unrecognized text empty, drop the old index, and create the new one. Verify by applying the migrations to a temporary database and checking `PRAGMA table_info(Items)`, the backfilled gear, weapon, and unknown rows, and `sqlite_master`.
- [ ] 6.3 Add `Data/DatabaseInitializer` that baselines a database with `Items` but no migration history by recording the first migration, then calls `MigrateAsync`; replace `EnsureCreatedAsync` in `Program.cs`. Verify a fresh database and a legacy-shaped database both start, and a baseline mismatch fails startup.
- [ ] 6.4 Switch `SqliteTestDatabase` to `Migrate` and add persistence tests for the fresh schema and for a legacy database with collected gear, weapon, and unknown-type items: the initializer keeps the items and timestamps and backfills the matching classifications. Verify those tests pass with `dotnet test "Division 2 Item Tracker.slnx"`.
- [ ] 6.5 Update `doc.md` (database creation, data model, test counts, and resolve open question 1 in favor of migrations), the `EnsureCreated` gotcha and test count in `AGENTS.md`, the schema note in `openspec/config.yaml`, and the README startup wording. Verify `openspec validate --all` passes and the docs no longer say the schema is created without migrations.
- [ ] 6.6 Copy the existing `Division 2 Item Tracker/itemtracker.db`, start the new build against the copy, and verify the catalog still holds 260 items with collection timestamps intact and every gear and weapon item has its specific slot or type. Record the result when reporting the change.

## 7. Integration verification

- [ ] 7.1 Run `dotnet build "Division 2 Item Tracker.slnx"` and `dotnet test "Division 2 Item Tracker.slnx"`; both succeed with no failures.
- [ ] 7.2 In the running app, check the rarity, category, and slot/type filters together with search and hide-collected, the category cascade, the Other category and summary with a temporary Other item, grouping, and a manual refresh; verify each against the `checklist` and `dashboard` scenarios.
- [ ] 7.3 Run `openspec validate --all` and verify the change and baseline specs pass.

## Workflow follow-up

- Archive the change after review, then verify the archived specs and `doc.md` agree.
