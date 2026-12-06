# Tasks

## 1. Model and vocabulary

- [ ] 1.1 Add a `CatalogLookup` helper with the fixed GUIDs, stable keys, and sort orders for
      `ItemRarities`, `ItemCategories`, `GearSlots`, and `WeaponTypes`; seed the same values through
      EF Core `HasData`, and add xUnit tests that every existing enum value maps to a lookup and
      every lookup key parses back to its enum value.
- [ ] 1.2 Split the item aggregate into `Item` (GUID id, `SourceId`, `Name`, `IsActive`) with
      required 1:1 `ItemDetails`, `ItemClassification`, and `ItemSyncState` rows and an optional
      `ItemCollection` row; keep read-only convenience members for the catalog fields the services
      and pages already use, and add tests for the aggregate's collection and classification
      behavior.
- [ ] 1.3 Switch `CatalogSyncState`, `GearModTarget`, and `GearModCopy` to GUID primary keys; give
      `CatalogSyncState` a fixed GUID `SingletonId`, keep `GearModTarget.ModKey` unique, and assign
      new ids with `Guid.CreateVersion7()`. Cover the singleton, unique key, and non-empty id
      behavior in tests.

## 2. EF Core and data migration

- [ ] 2.1 Configure the `DbContext` for the normalized tables: GUID keys stored as canonical
      lowercase text with `ValueGeneratedNever()`, 1:1 foreign keys with cascade delete, lookup
      foreign keys, max lengths, the unique `SourceId`, lookup `Key`, and `ModKey` indexes, and the
      filter indexes. Regenerate the model snapshot and verify the model builds with no pending
      model changes.
- [ ] 2.2 Add one migration after `20261030120000_AddGearModTracking` that creates and seeds the
      lookups, rebuilds the item tables, copies every stored value, creates collection rows only
      where `CollectedUtc` is non-null, copies first-seen and last-synced timestamps, maps the sync
      singleton, and copies gear-mod targets and copies with deterministic ids. Use plain inserts
      so an unmappable row aborts the migration, and make `Down` throw with a restore-a-backup
      message.
- [ ] 2.3 Add migration tests for a fresh database and for a populated legacy database: every item,
      collection timestamp, first-seen timestamp, active flag, target, copy, roll, and copy order
      survives; an uncollected item has no collection row; retired gear-mod keys remain stored; no
      primary key is an integer autoincrement. Verify a failed mapping aborts instead of skipping
      rows.
- [ ] 2.4 Keep `DatabaseInitializer` baselining the pre-migration schema exactly as it does now, and
      extend `DatabaseInitializerTests` to prove a baselined legacy database ends in the normalized
      schema with its collection and first-seen state intact. Run
      `dotnet test "Division 2 Item Tracker.slnx" --filter "FullyQualifiedName~DatabaseInitializer|FullyQualifiedName~Migration"`
      and confirm it passes.

## 3. Services and UI

- [ ] 3.1 Change `ItemCatalogService` to load the normalized aggregate and order by lookup sort
      order, raw slot, and name; change `SetCollectedAsync` to take a GUID, insert or update the
      collection row on check, delete it on uncheck, and throw for an unknown id. Update
      `ItemCatalogServiceTests` and add a test that unchecking a never-collected item writes no row.
- [ ] 3.2 Change `CatalogSyncService` to write the core, details, classification, and sync rows,
      map entry enums through `CatalogLookup`, and never create a collection row for a new or
      refreshed uncollected item. Keep the source-id adoption, reclassification, deactivation, and
      first-seen/collection preservation behavior. Update `CatalogSyncServiceTests` and add a test
      that an adopted collected item keeps its collection record and first-seen timestamp.
- [ ] 3.3 Change `GearModService` to write GUID target and copy ids, find targets by the unique
      `ModKey`, and keep copies ordered by GUID id. Update `GearModServiceTests`,
      `GearModStateTests`, and `GearModCatalogTests` for GUID ids, the three-copy limit, clamping,
      deletion, and the retired-key behavior.
- [ ] 3.4 Update `Items.razor` for GUID `@key` and DOM ids and the normalized collection access;
      confirm the toggle, hide-collected filters, grouping, dashboard summaries, and hover panels
      still use the aggregate surface. Update the item builders in `ChecklistFilterTests`,
      `ChecklistGroupingTests`, and `DashboardSummaryTests` to GUID ids and run the full suite.
- [ ] 3.5 Search the solution for remaining integer item, target, copy, or sync ids and for
      `CollectedUtc` writes on the old item row; verify none remain outside the migration and
      legacy-baseline fixtures.

## 4. Documentation and verification

- [ ] 4.1 Record the database conventions in `styleguide.md` (GUID primary and foreign keys, version
      7 ids for new rows, deterministic migrated/seed ids, narrow tables, no integer identities)
      and update the schema notes in `AGENTS.md`, `doc.md`, and `README.md` with the normalized
      tables, the collection record rule, the migration preservation guarantee, and the backup
      requirement for rollback.
- [ ] 4.2 Run `dotnet build "Division 2 Item Tracker.slnx"` and
      `dotnet test "Division 2 Item Tracker.slnx"`; confirm 0 warnings, 0 errors, and every test
      passing. Do not present the build as test evidence.
- [ ] 4.3 Start from source with a populated pre-change database, confirm the startup migration
      succeeds, `/` and `/items` show the same 264 items and collection state, `/mods` shows the 17
      mods with the same copy order and rolls, and checking, unchecking, refreshing, filtering, and
      sorting still work.
- [ ] 4.4 Create a fresh database and repeat the page check: 264 items after the first sync, no
      integer identity columns, 17 gear mods, and the collection row appears when an item is checked
      and disappears when it is unchecked.
- [ ] 4.5 Run `openspec validate --all` and confirm the change, its deltas, and every main spec pass.

## Workflow follow-up

- Stage the change artifacts and leave the commit to the user as a `spec:` commit of 50 characters
  or fewer.
- Implement only after review and the explicit start signal, then archive after the project's review
  requirements are satisfied.
