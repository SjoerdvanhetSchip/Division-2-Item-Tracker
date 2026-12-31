# Proposal

## Why

The item editor shows every classification control for every category and asks for a source URL even
though that URL is determined by the other fields. On the acquisition-sources side, hiding a source
does not remove it from the candidate list, and sources the user knows are always available still
clutter that list.

## What Changes

- **Item editor**: show and require classification fields only for the selected category - Gear slot
  and Raw slot for Gear, Weapon type and Raw slot for Weapons, neither for Other. Auto-fill Raw slot
  from the chosen canonical GearSlot or WeaponType (still editable as an override).
- **Item editor**: remove the editable source URL field and build `SourceUrl` from rarity, category,
  and the item name (same ProtoTrack page and `#item=` slug shape the parser produces).
- **Acquisition sources**: replace the two inline listboxes on Settings with a **Manage acquisition
  sources** button opening a popup with three listboxes: **Always available** (excluded from the
  candidate list), **Possible hidden** (candidates), and **Hidden** (filtered out of the checklist).
  Moving a source between lists removes it from the list it left, and each state is stored per browser.

Out of scope: changing the ProtoTrack parser, server-side shared source preferences, deleting items,
and changing the checklist's hidden-source filter rule.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `item-authoring`: conditional classification fields, auto-filled raw slot, and derived source URL.
- `settings`: the popup with three acquisition-source lists.
- `persistence`: the always-available acquisition-source preference.

## Impact

- `Division 2 Item Tracker/Pages/ItemEditor.razor`, its resources and styles.
- `Division 2 Item Tracker/Services/ItemAuthoringService.cs` and `Models/ItemFields.cs`: derived URL
  and slot validation.
- New `Division 2 Item Tracker/Pages/AcquisitionSourcesDialog.razor` and resources.
- `Division 2 Item Tracker/Pages/Settings.razor`, `Services/HiddenAcquisitionSources.cs`, and tests.
- `doc.md`, `DEVELOPING.md`, and the specs. No database migration.
