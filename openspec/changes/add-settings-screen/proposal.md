# Proposal

## Why

The repository rules now require every app to ship a settings screen from the start, and the
tracker has no settings surface at all. Without one, the theme and language preferences planned
next have nowhere to live, and users cannot see application-level choices or the catalog state the
app already tracks.

## What Changes

- Add a `/settings` page and link it from the navigation menu.
- Show application information the app already knows: item count, last successful sync, source
  address, and the running app version.
- Introduce a per-browser preference store that the settings page and the shell read. A change
  saves immediately and takes effect without a reload.
- Establish the page as the home for the preferences the `theming` and `localization` changes
  introduce. Until those land, the page shows the application-information section.
- Leave the item catalog, collection state, and gear-mod data untouched.

## Capabilities

### New Capabilities

- `settings`: the settings route, its navigation entry, per-browser preference persistence and
  application, and the application-information section.

### Modified Capabilities

- `app-host`: the navigation menu additionally links to the settings page.

## Impact

- `Division 2 Item Tracker/Pages/Settings.razor` (new) and `Layout/NavMenu.razor`.
- A preference store under `Services/` and its registration in `Program.cs`; `App.razor` and
  `wwwroot/js/` only where the chosen storage needs the initial document.
- Settings and preference tests in `Division 2 Item Tracker/Tests/`.
- `doc.md` (pages, data flow, file structure) and `README.md`.

## Dependencies

- The `theming` and `localization` changes extend this page; implement and archive this change
  first so their settings controls have a surface.
