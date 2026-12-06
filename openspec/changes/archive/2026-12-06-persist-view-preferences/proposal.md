# Proposal

## Why

The mods page's collapsed groups and mods and the checklist's **Hide collected** checkbox reset on
every reload, so the user repeats the same choices each visit. The app already keeps the theme and
language per browser, so these view choices can be remembered the same way.

## What Changes

- Remember the checklist's **Hide collected** choice per browser and restore it on load. A manual
  checkbox change is saved immediately; the automatic reveal for a long search still applies for
  that search but does not overwrite the remembered choice.
- Remember which mod groups and which mods are collapsed on the mods page per browser and restore
  them on load. Everything starts expanded when nothing is stored.
- Add a small preference helper that reads and writes a set of keys, with unit tests. No database,
  schema, API, or new resource text.
- Keep the existing per-browser preference mechanism (cookies) and its defaults; no server-side or
  cross-browser state.
- Update `doc.md` and the affected specs.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `checklist`: **Hide collected** is remembered per browser.
- `gear-mods`: collapsed groups and mods are remembered per browser.

## Impact

- `Division 2 Item Tracker/Pages/Items.razor`: load and save the hide-collected preference.
- `Division 2 Item Tracker/Pages/GearMods.razor`: load and save the collapsed group and mod sets.
- `Division 2 Item Tracker/Services/`: a preference helper for the cookie names and key-set parsing.
- `Division 2 Item Tracker/Tests/`: unit tests for the helper.
- `doc.md` and the `checklist` and `gear-mods` specs.
