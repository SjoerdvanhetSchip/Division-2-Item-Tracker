# Tasks

## 1. Atlas discovery and source fetch

- [x] 1.1 Add a small atlas locator in `Services/ProtoTrack/` that reads the `#wa-app` `data-catalog` value, resolves it against the page URL, and throws an `InvalidDataException` naming the page when the link is missing; cover relative and versioned URLs plus the missing-link case in a new xUnit test, and verify `dotnet test "Division 2 Item Tracker.slnx" --filter "FullyQualifiedName~AtlasLocator"` passes.
- [x] 1.2 Change `ProtoTrackCatalogSource.FetchAsync` to fetch each configured page, locate and fetch its atlas JSON, pass the JSON, page URL, and atlas identity to the parser, and keep the per-page validation and duplicate-id check; wrap page and atlas HTTP failures with the failing URL, verify the build has 0 warnings, and run the parser and page-guard tests.

## 2. Atlas JSON mapping

- [x] 2.1 Replace the card/detail regex path in `ProtoTrackItemParser` with JSON binding and mapping for id, name, rarity, category, slot, brand/variant, talent, attributes, acquisition, and `#item=` source link, skipping an item without an id or name and classifying an unknown `kind` as Other; add trimmed real-atlas fixtures for an exotic weapon, a named weapon with a standard talent, named gear with a brand and named attribute, several talents, a random attribute group, a fixed mod bonus, an unknown kind, and missing fields, and verify the parser tests pass.
- [x] 2.2 Remove the obsolete card/detail regexes and HTML fixtures, and extend `CatalogPageValidatorTests` only if the new mapping changes the empty or all-Other paths; verify `dotnet test "Division 2 Item Tracker.slnx" --filter "FullyQualifiedName~ProtoTrackItemParser|FullyQualifiedName~CatalogPageValidator"` passes.
- [x] 2.3 Update the data-flow and source-constraint paragraphs in `doc.md` and the source description in `README.md` from card HTML to page-discovered atlas JSON, and set the documented item count to the live 264; verify the wording matches the fetched catalogs.

## 3. Identity adoption without losing checkmarks

- [x] 3.1 In `CatalogSyncService`, build a normalized-name index (lowercase letters and digits after stripping diacritics) keyed with category and rarity, adopt exactly one matching row for an unknown `SourceId` while preserving `CollectedUtc` and `FirstSeenUtc`, re-key the id maps so a later entry cannot insert a duplicate, and leave ambiguous or absent matches to the normal insert/deactivate path; add tests for a single match, punctuation and diacritic differences, an inactive match, an ambiguous match, no match, and the adopted row staying active, and verify the sync tests pass.
- [x] 3.2 Update the `SourceId` paragraph, the refresh-behavior bullets, and the data-model notes in `doc.md` to describe atlas slugs and name-based adoption, and verify the wording matches the implemented sync.

## 4. Integration check

- [x] 4.1 Run `dotnet build "Division 2 Item Tracker.slnx"` (0 warnings) and `dotnet test "Division 2 Item Tracker.slnx"` (all tests passing), then run the app against a copy of `itemtracker.db` and the live source, and confirm the refresh stores 264 active items, keeps the 254 matched checkmarks, adds the 10 new items (Blackout, Clockwork, Hearty, Inconspicuous, Magnet, Malinois, Power Spike, Siphon, Specter's Gloves, Thrive), and leaves the 8 absent rows inactive with their timestamps.
- [x] 4.2 Update the test count in `doc.md` and `AGENTS.md`, run `openspec validate --all`, and confirm the checklist filters, hover details, and ProtoTrack links still work in the running app.

## Workflow follow-up

- Archive the change after the project's review requirements are satisfied.
