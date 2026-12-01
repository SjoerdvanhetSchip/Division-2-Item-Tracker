# Proposal

## Why

ProtoTrack rebuilt `exotic-gear.php`, `named-weapons.php`, and `named-gear.php` as a JavaScript
atlas. The pages no longer contain the server-rendered `a.set-card.reference-card` cards and
`template[data-reference-details]` blocks that `ProtoTrackItemParser` reads. Every page now parses
to zero items, so `CatalogPageValidator` aborts the refresh with the reported error and no item
from the new patch reaches the checklist.

The replacement data is public and server-readable: each page embeds a `#wa-app` element with a
`data-catalog` URL pointing at a JSON atlas. A live check found 83 exotics, 109 named weapons, and
72 named gear pieces (264 items). The stored catalog has 262 rows from the old markup, including
10 items that are new in the atlas (Blackout, Clockwork, Hearty, Inconspicuous, Magnet, Malinois,
Power Spike, Siphon, Specter's Gloves, and Thrive) and 8 that the atlas no longer lists (six named
sidearms, Eagles Grasp, and Visionario). The atlas also replaced the old hash-based reference ids
with slugs, so the identity migration must be handled deliberately.

## What Changes

- The source SHALL read each configured page, resolve the `#wa-app[data-catalog]` URL, and fetch
  that JSON atlas instead of parsing item cards from the page HTML.
- The source SHALL map each atlas item to a `CatalogEntry`:
  - identity from the atlas `id` slug, with the item name, `kind`, and `category`;
  - rarity from the page atlas (`exotic` pages are Exotic, named pages are Named);
  - slot text from `category`, classified into the existing gear-slot and weapon-type vocabularies;
  - brand from named gear's `brand`, weapon variant from `model`;
  - talent from the first item talent, keeping the named item's perfect talent rather than a nested
    standard talent;
  - attributes from core, fixed, random, and named attribute entries plus fixed mod bonuses;
  - acquisition from the atlas source titles;
  - source link to `<page>#item=<id>`, the atlas's own deep link.
- **Identity migration**: when an incoming atlas id is not stored, the sync SHALL adopt exactly one
  stored item whose name matches by letters and digits only, case-insensitively, and whose category
  and rarity also match, updating that row's `SourceId` in place. This keeps `CollectedUtc` and
  `FirstSeenUtc` for the 254 rows that survived the rename. An ambiguous or missing match inserts a
  new row; the old row is deactivated, not deleted, as it is today.
- **Failure stays loud**: a page without a `data-catalog` link, an unreadable or malformed atlas, an
  atlas with no items, an all-Other atlas, and a duplicate atlas id SHALL fail the refresh with an
  `InvalidDataException` or `HttpRequestException` that names the page URL.
- No database schema change is required: `SourceId` is updated in place and the existing unique index
  still applies.
- Documentation and tests SHALL follow: parser fixtures become trimmed atlas JSON, the sync tests
  gain adoption cases, and `doc.md` and `README.md` describe the JSON source and the 264-item count.

Out of scope: rendering or scraping the atlas in a browser, changing the checklist UI, touching the
gear-mod tracker, and archiving this change.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `catalog-source`: the page-to-catalog mapping moves from card HTML to page-discovered atlas JSON;
  rarity, category, slot, talent, attributes, acquisition, identity, and source-link requirements all
  change with it.
- `catalog-sync`: adding source-identity adoption so a new atlas id can take over an existing row
  instead of orphaning its collection state; upsert and deactivation behavior otherwise stays.

## Impact

- `Services/ProtoTrack/ProtoTrackCatalogSource.cs`: fetch the page and its atlas, resolve the catalog
  URL, and keep the per-page validation and duplicate check.
- `Services/ProtoTrack/ProtoTrackItemParser.cs`: replace the card/detail regexes with JSON mapping and
  the attribute/talent/source composition.
- `Services/CatalogSyncService.cs`: adopt a stored row by normalized name, category, and rarity before
  inserting, without changing `CollectedUtc` or `FirstSeenUtc`.
- `Tests/ProtoTrackItemParserTests.cs`, `Tests/CatalogSyncServiceTests.cs`, and the fixtures: trimmed
  atlas JSON and adoption scenarios.
- `doc.md`, `README.md`, and `AGENTS.md`: source shape, item count (264), and the one-time identity
  migration.
- Stored data: 254 rows keep their checkmarks under new `SourceId` values; 10 items are added; 8
  disappear from the active checklist but keep their rows and timestamps.
