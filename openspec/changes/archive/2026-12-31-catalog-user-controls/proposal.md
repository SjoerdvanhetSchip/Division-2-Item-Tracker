# Proposal

## Why

ProtoTrack occasionally drops items that are still in the game, and the current sync silently
deactivates them, so they vanish from the checklist. The user also has no way to correct or add an
item when the catalog is wrong or incomplete, and no way to hide items by how they are acquired.

## What Changes

- **BREAKING** (sync behavior): a refresh no longer deactivates items that disappear from ProtoTrack.
  It records them as pending removals and leaves them active. The Items page lists them and asks the
  user to **Deactivate** or **Keep** each one; **Keep** marks the item user-owned so it is never
  proposed for removal again. Pending removals survive restarts.
- Add an `IsUserOwned` flag to items. Items added or edited in the app are user-owned: a refresh
  never overwrites their catalog fields, never adopts them for another `SourceId`, and never
  deactivates them. Untouched ProtoTrack rows keep syncing as before.
- Add **Add item** next to **Refresh catalog** and a small edit button next to each row's ProtoTrack
  link. Both open a modal with all item fields (name, rarity, category, slot, classification,
  brand/variant, talent name and description, attributes, acquisition, source URL). Saving sets
  `IsUserOwned` and leaves collection state intact.
- Add a per-browser **Hidden acquisition sources** setting with two listboxes: all distinct
  acquisition source titles on the left, hidden ones on the right, with move buttons. The checklist
  hides an item when every one of its acquisition source titles is hidden.
- Add the migration for the `IsUserOwned` column and the pending-removals table, plus tests.

Out of scope: deleting items, editing gear mods, a shared or account-based hidden list, and fetching
new source types from a separate API.

## Capabilities

### New Capabilities

- `item-authoring`: adding, editing, and confirming the removal of catalog items.

### Modified Capabilities

- `catalog-sync`: pending removals instead of automatic deactivation, and protection of user-owned items.
- `checklist`: the add and edit buttons, the item modal, the pending-removals panel, and the hidden
  acquisition filter.
- `settings`: the two-listbox hidden acquisition sources preference.
- `persistence`: the `IsUserOwned` column, the pending-removals table, and their migration.

## Impact

- `Division 2 Item Tracker/Models/`: `IsUserOwned` on `Item`, a `PendingItemRemoval` entity, and a
  `SyncResult` pending-removal count.
- `Division 2 Item Tracker/Data/`: the `DbContext`, a new migration, and its snapshot/Designer.
- `Division 2 Item Tracker/Services/`: `CatalogSyncService`, `ItemAuthoringService`, `AcquisitionSources`,
  and the hidden-source preference helper.
- `Division 2 Item Tracker/Pages/Items.razor`, a new modal component, `Pages/Settings.razor`,
  resources, and styles.
- `Division 2 Item Tracker/Tests/`, `doc.md`, `DEVELOPING.md`, and `AGENTS.md`.
