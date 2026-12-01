# Design

## Context

See `proposal.md` — Why. Today `ProtoTrackCatalogSource` fetches three pages and
`ProtoTrackItemParser` reads `a.set-card.reference-card` plus `template[data-reference-details]`
blocks with regexes. The live pages now expose a `#wa-app` element with `data-atlas` and
`data-catalog` values, and all item data sits in a JSON atlas at the catalog URL.

The JSON atlas shape, confirmed against all three live catalogs:

- `meta`, `categories`, `exoticIcon`, and `items`.
- Each item has `id` (slug), `itemId`, `name`, `kind` (`gear`/`weapon`), `category` (slot label),
  `talents` (first entry is the item's perfect/own talent, with an optional nested `standard`),
  `attributes` (core, fixed, random, named groups with `bonuses[].name` and `.display`), `mods`
  (fixed exotic attachments with `attached.bonuses`), `sources` (titles and descriptive text), and
  optional `brand`/`model`.
- The atlas deep link is `#item=<id>`.

The stored database has 262 rows with hash-based ids such as `exotic-weapon-a30862a6566aafdb`. A
normalized-name comparison against the new catalogs matches 254 rows with no ambiguity. Ten items
are genuinely new (Blackout, Clockwork, Hearty, Inconspicuous, Magnet, Malinois, Power Spike, Siphon,
Specter's Gloves, and Thrive) and eight old items are absent (six named sidearms, Eagles Grasp,
Visionario).

Constraints: fetching stays server-side, tests never touch the network, and there is no schema
change budgeted for this fix.

## Goals / Non-Goals

**Goals:**

- Read the atlas JSON discovered from each configured page and keep `CatalogEntry` as the source
  boundary.
- Map identity, rarity, category, slot, brand/variant, talent, attributes, acquisition, and source
  link without regressing the checklist's filters or hover details.
- Preserve collection timestamps when the atlas switch changes every `SourceId`.
- Keep a broken or empty atlas a loud refresh failure that names the URL.

**Non-Goals:**

- Rendering or scraping the JavaScript atlas in a browser, or adding a headless browser dependency.
- A schema migration, alias table, or user-visible remapping step.
- Changing the checklist UI, gear-mod tracker, or item detail presentation.
- Capturing every atlas field (stats, mod compatibility, lore); the app's existing summary is the
  scope.

## Decisions

### Discover the atlas URL from the page instead of hardcoding it

`ProtoTrackCatalogSource` keeps the configured page list and fetches each page. A small locator reads
the `data-catalog` value from `#wa-app`, resolves it against the page URL, and fetches that exact URL,
including its version query. This survives a CDN rename or cache-buster change without a code edit,
and it keeps `Catalog:Sources` meaning "wiki pages" rather than "asset files".

Alternatives considered: hardcode the three JSON URLs (breaks when the version query or asset path
changes); parse the `<noscript>` item list (names only, no attributes or ids); execute the page
JavaScript (new runtime dependency and brittle). Rejected for robustness or scope.

### Keep fetching in the source and parsing pure

The source fetches the page and the atlas; the parser receives the JSON text, the page URL, and the
page's atlas identity. The parser stays a pure, testable function with no HTTP. JSON binding uses
small private DTOs with `System.Text.Json` and explicit `JsonSerializerOptions` (case-insensitive
names, tolerate unknown fields) rather than `JsonDocument` navigation, so the mapping reads like the
record it produces. A malformed atlas surfaces as an `InvalidDataException` at the boundary.

### Use the atlas slug as `SourceId` and its deep link as `SourceUrl`

The atlas `id` is unique across the three catalogs today (checked: 264 items, no duplicate ids) and
fits the existing 80-character column. `SourceUrl` becomes
`<page path>#item=<id>`, matching the atlas JavaScript's own `location.hash` contract. The existing
duplicate-id check remains the guard if a future atlas reintroduces collisions.

Alternative considered: prefix the id with the page kind. It would guarantee uniqueness but adds a
second identity scheme and does not match the atlas deep link; rejected while the duplicate check
covers the risk.

### Read rarity from the page atlas and category from `kind`

`data-atlas` distinguishes `exotics` from the named atlases. The page path is the fallback when the
attribute is missing. `kind` maps `weapon` to Weapon, `gear` to Gear, and anything else to Other.
The item's `category` is the raw slot text, which the existing vocabularies classify exactly as the
old card slot line did.

### Compose the stored summary fields from the richest atlas sections

- **Brand/variant:** named gear's `brand`, a weapon's `model`; empty when neither exists.
- **Talent:** the first `talents` entry. For a named weapon that is the perfect talent; its nested
  `standard` is never selected. Additional exotic talents are ignored, matching the old single-talent
  field.
- **Attributes:** core, fixed, and named bonuses contribute their names; one `Random Attribute`
  marker stands in for each random group; fixed mod bonuses contribute `<display without +> <name>`
  (for example `15% Critical Hit Damage`). Values are joined with ` · ` and de-duplicated
  case-insensitively, which keeps the hover panel's existing split behavior.
- **Acquisition:** distinct source titles joined with ` · `. The atlas text is longer than the old
  drop line, so the summary stays at title level and the row's ProtoTrack link carries the detail.

### Adopt stored rows by normalized name during sync

`CatalogSyncService` keeps its SourceId-first upsert. Before inserting an unknown id, it looks for
stored rows whose `Name` normalized to lowercase letters and digits (after stripping diacritics),
with equal `Category` and `Rarity`. Exactly one candidate is adopted: its `SourceId` changes to the
atlas id, its catalog columns are updated, and `CollectedUtc`/`FirstSeenUtc` stay untouched. A row
claimed by one entry is removed from the candidate index so two entries cannot adopt it. No candidate
or several candidates means insert a new row; the old rows then follow normal deactivation.

The dictionary of stored rows must be re-keyed when an id changes, otherwise a later entry with the
new id would insert a duplicate. The implementation should build explicit `byId` and `byName` maps,
remove an adopted row from `byName`, and add it to `byId` under the new id before continuing.

Alternatives considered: an alias table or `LegacySourceId` column (needs a migration and seeded
mapping for a one-time source change); matching by `itemId` (the app never stored it); keeping old
hash ids (not reproducible from the atlas); clearing the catalog (loses 259 checkmarks). Rejected.

### Preserve the existing failure model

The page URL stays in every error. A missing `data-catalog`, unreadable atlas, malformed JSON, empty
atlas, all-Other atlas, or duplicate id fails the refresh before any single catalog change is stored.
Partial recovery per item mirrors today: an atlas item without an id or name is skipped and the rest
of the page still loads.

## Risks / Trade-offs

- **The atlas JSON can change shape again** → The parser validates required fields and the page
  guard still fails loudly; trimmed live fixtures make the next break obvious in tests.
- **Name adoption can attach a checkmark to the wrong item** → Adoption requires an exact
  normalized name plus matching category and rarity, and refuses when several rows match.
- **Eight old items disappear** → Their rows stay inactive with timestamps intact; the checklist
  hides them as it does any removed item. They can be reactivated if the source lists them again.
- **The atlas summary loses detail** (only the first talent, no stats or lore) → Accepted; the
  existing UI only exposes one talent and an attribute summary, and a detail view remains an open
  product question.
- **Two HTTP reads per page** → Three pages plus three atlases per refresh; the 24-hour interval and
  5-minute failure backoff keep traffic low, and the payload is comparable to the old HTML.

## Migration Plan

Code-only; no EF Core migration. On the first refresh after deploying, the sync adopts 254 rows,
inserts the 10 new items, and deactivates the 8 absent ones. Back up `itemtracker.db` before the
first run, then verify the checklist still shows the collected counts and that the new items appear.
Rollback is not meaningful after adoption because the old parser cannot read the new markup; the
database itself remains intact, so the data can be inspected or re-adopted by a later fix.
