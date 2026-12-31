# Design

## Context

See `proposal.md` - Why. Currently `CatalogSyncService.SyncAsync` loads all items, matches by
`SourceId`, adopts a single normalized-name match, updates catalog fields, and deactivates active
items whose `SourceId` is absent. `CatalogSyncRunner` calls it from startup (unattended) and from the
Items page's manual Refresh button. `Item.Acquisition` is a `" · "`-joined list of distinct source
titles produced by `ProtoTrackItemParser.ReadAcquisition`. Preferences already use per-browser
cookies through `Preferences`, `PreferenceCookies`, and `PersistentPreferenceSnapshot`.

## Goals / Non-Goals

**Goals:**

- Never silently hide an item the user still has in game: ask before deactivating.
- Let the user add and correct items without the next refresh undoing it.
- Hide acquisition sources the user considers unobtainable, per browser, with no schema change for
  that preference.
- Keep collection state and first-seen timestamps untouched in every path.

**Non-Goals:**

- Deleting items or clearing their collection records.
- Shared hidden sources across browsers or accounts.
- Editing gear mods or changing the ProtoTrack source/parser boundary.
- A source of acquisition types other than the stored catalog.

## Decisions

### Pending removals instead of direct deactivation

Add a `PendingItemRemovals` table (`ItemId` GUID PK/FK to `Items`, `DetectedUtc` TEXT) and a
`SyncResult.PendingRemovalCount`. A sync records an active, non-user-owned item whose `SourceId` is
absent and not adopted, rather than setting `IsActive = false`. The Items page shows the pending
list; **Deactivate** sets `IsActive = false` and deletes the pending row, **Keep** sets
`IsUserOwned = true` and deletes the pending row. If the item returns to a later refresh, the pending
row is cleared. This works identically for the unattended startup sync and the manual button.

Alternative rejected: a modal during the manual sync alone. Startup sync has no UI and would still
deactivate items, so the user would already have lost them by the time they opened the page.

### `IsUserOwned` on `Items`

A bool column on the item core row, false by default. Set it on add, on edit, and on **Keep**.
`CatalogSyncService` excludes user-owned rows from updates, adoption candidates, and pending
removals, and never changes their active flag. Untouched ProtoTrack rows keep normal sync semantics.
New user items get a unique `SourceId` of the form `local:<guid>` so the unique index holds without
colliding with an atlas slug.

Alternative rejected: a separate table of overrides. It would double the number of rows to join
for every read and complicate adoption and deactivation rules.

### One modal component for add and edit

`Pages/ItemEditor.razor` holds the form fields and validation, called from the top **Add item** button
and the per-row edit button. The modal includes name, rarity, category, raw slot, gear slot/weapon
type, brand or variant, talent name and description, attributes, acquisition, and source URL. Saving
calls `ItemAuthoringService`, which assigns the GUID, sets `IsUserOwned`, and never writes
`ItemCollections` or `ItemSyncStates`. The row's collection record is loaded with the item and
preserved when EF saves the modified aggregate.

### Acquisition sources from distinct split titles

`AcquisitionSources.Split(string acquisition)` splits on `" · "` (the parser's join), trims, drops
empties, and deduplicates case-insensitively. Settings lists the union of those titles from all
stored active items in the left listbox and the hidden subset in the right. A hidden source set is
stored as a comma-separated key set in a preference cookie (`d2it.hiddenAcquisitionSources`), using
the same helpers as the view preferences. The checklist filters out an item only if it has at least
one source title and every one is hidden; items without acquisition text stay visible so a custom
item is never accidentally hidden.

### Migration

One new migration after `20261206120000_NormalizeCatalogSchema` adds `Items.IsUserOwned` (INTEGER,
NOT NULL, default 0) and creates `PendingItemRemovals`, preserving all existing rows. `Down` drops
the new column and table; unlike the GUID normalization, this is data-safe for existing catalog and
collection state.

## Risks / Trade-offs

- **A source item disappears while the user has it collected** → pending removal keeps it visible
  and collected until the user decides; **Keep** protects it permanently.
- **Edited items no longer follow ProtoTrack** → that is the point of user ownership; a user can
  leave an item untouched to keep receiving source updates.
- **Acquisition titles change spelling in the source** → hidden titles are matched
  case-insensitively against the split titles; a renamed source title has to be re-hidden.
- **Two listboxes with many titles** → the catalog has a manageable set of source titles; plain
  `<select multiple>` controls with move buttons need no new dependency.
