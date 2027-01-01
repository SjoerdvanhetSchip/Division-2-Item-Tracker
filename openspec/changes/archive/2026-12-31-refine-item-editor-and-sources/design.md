# Design

## Context

See `proposal.md` - Why. `Pages/ItemEditor.razor` currently renders every classification control
regardless of category and includes a free-text `SourceUrl` field; `ItemAuthoringService` validates
blank names and category contradictions. `Pages/Settings.razor` currently has two inline listboxes
where an item appears in both lists at once and there is no way to exclude a source from the
candidate list. `ProtoTrackItemParser` builds source URLs as
`{pageUrl.GetLeftPart(UriPartial.Path)}#item={sourceId}`, where `sourceId` is a hyphenated lowercase
slug of the item name.

## Goals / Non-Goals

**Goals:**

- One classification control set per category, with Raw slot filled from the canonical label.
- No manual URL entry; derive the same URL shape ProtoTrack uses.
- A three-state acquisition-source model (Always available / Possible hidden / Hidden) with each
  source in exactly one list.
- Staged edits in a popup: Cancel changes nothing, Save writes once.

**Non-Goals:**

- Changing `ProtoTrackItemParser` or stored `SourceId` values.
- A database table or shared preferences for acquisition sources.
- Removing the checklist's existing hidden-source filter rule (an item is hidden only when all its
  source titles are hidden).

## Decisions

### Source URL derivation

`ItemUrlBuilder` turns `(ItemRarity, ItemCategory, string name)` into a URL:

- page: `Exotic` -> `exotic-gear.php`; `Named` + `Gear` -> `named-gear.php`; otherwise
  `named-weapons.php`;
- slug: lowercase ASCII letters and digits grouped on any separator and joined with `-`
  (`St. Elmo's Engine` -> `st-elmo-s-engine`, matching the existing atlas slug);
- URL: `https://prototrack.gg/{page}#item={slug}`.

`ItemAuthoringService` calls it on add and edit and stores the result in `ItemDetails.SourceUrl`. The
modal no longer has a SourceUrl input. Alternative rejected: keeping a manual URL field - it lets
the user enter a URL that disagrees with the item's identity and can break on later edits.

### Conditional classification and auto Raw slot

The modal shows Gear slot + Raw slot for Gear, Weapon type + Raw slot for Weapons, and neither for
Other. Choosing a canonical slot/type sets Raw slot to `GearSlotVocabulary.Label` or
`WeaponTypeVocabulary.Label`; the user can still edit Raw slot afterwards. Switching category clears
the unused classification. `ItemAuthoringService` enforces the same rules so service callers cannot
bypass the UI (required slot/type for Gear/Weapons, none for Other).

### Three-state source popup

Three options were weighed:

1. Three listboxes inline on Settings: simple, but a long catalog of source titles would dominate the
   settings page.
2. Two listboxes plus a collapsible "ignored" drawer: fewer controls, but the three-state model is
   split across two interactions and easy to misunderstand.
3. **Chosen**: a **Manage acquisition sources** button on Settings opening
   `AcquisitionSourcesDialog.razor` with three listboxes - **Always available** (excluded from
   candidates), **Possible hidden** (candidates), **Hidden** (filtered out of the checklist) - and
   move buttons between adjacent lists. Changes are staged in three local sets until **Save**, so
   **Cancel** is clean and a cookie is written once. The modal follows the same conventions as
   `ItemEditor` (`role="dialog"`, `aria-modal`, Escape dismissal, initial focus).

### Two per-browser cookies, disjoint states

`HiddenAcquisitionSources` keeps its `d2it.hiddenAcquisitionSources` cookie; a sibling
`AvailableAcquisitionSources` stores always-available titles in `d2it.availableAcquisitionSources`,
using the same comma/tilde escaping and `Preferences` snapshot. On read, if a title ever appears in
both cookies, Hidden wins and the duplicate is removed from the available set. Moving a title between
lists always clears the other set. Source titles no longer in the catalog are kept in both cookies
but not shown in the popup, so a returning source restores its previous state. No schema change.

## Risks / Trade-offs

- **A source title contains a comma or tilde** -> the existing escaping in
  `HiddenAcquisitionSources.Format`/`Parse` is reused for both cookies.
- **ProtoTrack changes its URL page mapping** -> `ItemUrlBuilder` is the single place to update;
  existing rows keep their stored URL until edited.
- **The popup has many titles** -> each listbox has a fixed visible height and scrolls; all three
  states stay in one view without paging.
- **Two cookies' worth of preference keys** -> two small cookies, no server state.
- **Saving writes two cookies sequentially** -> browser cookies have no transaction; if writing the
  available cookie fails after the hidden cookie succeeded, the dialog restores the previous hidden
  value and shows the error. A failure of that restore cannot be surfaced without masking the
  original error.
