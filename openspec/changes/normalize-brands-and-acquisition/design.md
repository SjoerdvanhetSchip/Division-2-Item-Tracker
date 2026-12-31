# Design

## Context

See `proposal.md` - Why. `ItemDetail` currently stores `BrandOrVariant` and `Acquisition` as free
text; `Acquisition` holds `" · "`-joined distinct source titles produced by
`ProtoTrackItemParser.ReadAcquisition`. `CatalogSyncService` writes those strings on every refresh
for non-user-owned items. `Pages/ItemEditor.razor` offers free-text inputs for both, and
`Pages/AcquisitionSourcesDialog.razor` shows three listboxes inside a standard modal where long
titles clip.

## Goals / Non-Goals

**Goals:**

- Follow the repository database rules: GUID keys, narrow tables, repeated values in referenced
  lookup tables.
- Keep existing search, display, and hidden-source behavior unchanged via read-only convenience
  members on `Item`.
- Give the editor real selections for brand and acquisition and a stored perfect-variant flag.
- Make long acquisition titles readable in the settings popup.

**Non-Goals:**

- Editing or deleting brand lookup rows from the UI.
- Fetching a separate "perfect variant" indicator from ProtoTrack (it is derived from the talent
  name on insert, then user-owned).
- Changing the hidden-source cookie format or the checklist filter rule.

## Decisions

### Lookup and link tables

- `ItemBrand`: `Id` GUID PK, `Key` text(200) unique.
- `AcquisitionSource`: `Id` GUID PK, `Key` text(200) unique.
- `ItemAcquisitionSource`: `Id` GUID PK, `ItemId` GUID FK (cascade), `AcquisitionSourceId` GUID FK
  (cascade), unique `(ItemId, AcquisitionSourceId)`.
- `ItemDetail`: `BrandId` GUID nullable FK to `ItemBrand`, `HasPerfectVariant` bool (default false),
  and a navigation collection of `ItemAcquisitionSource`. The stored `BrandOrVariant` and
  `Acquisition` text columns are dropped.

`Item.BrandOrVariant` reads `Details.Brand?.Key`; `Item.Acquisition` joins the linked source keys
with `" · "` in case-insensitive order, matching `AcquisitionSources.Split`. The parser preserved
the atlas's source order, while the new convenience member sorts case-insensitively, so
`ChecklistFilter`, `AcquisitionSources.Split`, `HiddenAcquisitionSources`, and dashboard code keep
working without changing their contracts.

Alternative rejected: keeping the text columns alongside GUID lookups. It would duplicate the same
value in two places and let them drift after a refresh or an edit.

### Deterministic migration identifiers

The migration derives lookup GUIDs from a SHA-256 hash of `kind + ":" + key` (lowercase-invariant
key), with version-7 and variant bits set, so repeated upgrades and restarts produce the same ids.
It copies distinct brand strings and distinct split acquisition titles from `ItemDetails`, inserts
link rows for every item/source pair, sets `HasPerfectVariant` from `TalentName`, then drops the two
old text columns. `Down` can reconstruct the text columns by joining the lookups, so unlike the
GUID normalization this migration is reversible for data still in the lookup tables.

### Sync populates lookups and maps links

`CatalogSyncService` loads `ItemBrands` and `AcquisitionSources` once per refresh, upserts new keys
from the fetched entries (creating deterministic or version-7 GUIDs for new keys), and for each
non-user-owned item sets `Details.BrandId` and replaces its `ItemAcquisitionSource` links from
`CatalogEntry.Acquisition`. Lookup rows are never deleted when an item stops using them, so a
returning source keeps its id and hidden-source state. On insert, `HasPerfectVariant` is initialized
from `TalentName.StartsWith("Perfect ", OrdinalIgnoreCase)`; on update it is left alone so a user
choice survives a refresh.

### Editor controls

`ItemFields` replaces `BrandOrVariant` and `Acquisition` strings with `BrandId` (nullable GUID),
`AcquisitionSourceIds` (list of GUIDs), `HasPerfectVariant` (bool), and `NewAcquisitionSources`
(list of staged names). `ItemEditor.razor` loads brands via `ItemCatalogService.GetBrandLookupsAsync()`
and sources via `GetAcquisitionSourceLookupsAsync()`, renders a brand `<select>`, an acquisition
`<select multiple>`, and a perfect-variant checkbox. A **New source** button stages a name in the
modal (no browser `prompt()`, no database write), validates blank/duplicate keys against both
catalog and staged sources, and selects the staged option. `ItemAuthoringService.AddAsync` and
`UpdateAsync` create the new lookup rows and item links in the same `SaveChangesAsync`, so
cancelling the modal creates nothing and saving is atomic.

### Readable acquisition popup

`AcquisitionSourcesDialog.razor` uses `modal-xl`; each listbox gets a wider minimum width,
`overflow-x: auto`, and a `title` attribute with the full source title on every `<option>`, plus
wrapping columns on narrow screens. Move buttons, staged Save/Cancel, and the two cookies are
unchanged.

## Risks / Trade-offs

- **A brand or source title contains a comma or tilde** -> lookup keys are stored as whole text,
  so no escaping is needed; only the hidden/available cookie values escape those characters.
- **Source titles change case or punctuation in ProtoTrack** -> a new lookup row is created with a
  new id; hidden-source preferences are keyed by the displayed title, so a renamed title must be
  re-hidden.
- **New lookup rows accumulate** -> they are small text rows and keeping them preserves ids for
  returning sources and user selections.
- **Three tables and four joins for a 264-item catalog** -> negligible cost, consistent with the
  project's normalized schema rules.
- **EF Core SQLite warning 20410 during the upgrade** -> SQLite cannot change foreign-key enforcement
  inside a transaction, so EF emits an advisory for its generated `PRAGMA foreign_keys = 0;` when
  `DropColumn` rebuilds `ItemDetails`. The migration's own SQL runs in the transaction; marking it
  `suppressTransaction: true` only replaces the advisory with one per script, so this is a known EF
  SQLite advisory rather than a migration failure. The migration is verified against a populated
  legacy database in `MigrationTests`.
