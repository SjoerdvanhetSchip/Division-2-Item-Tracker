# Proposal

## Why

The application currently serves the framework template's favicon and an unreferenced stock touch
icon, so the browser tab says nothing about what the app does. The repository rules require an icon
that clearly communicates the app's purpose.

## What Changes

- Replace the template favicon with a purpose-made mark — a checklist/shield motif that reads as
  "collect the Division 2 items" at tab size.
- Ship the mark as a scalable icon with a PNG fallback for browsers that reject SVG favicons, and
  reference it from the document head.
- Provide a touch icon for home-screen shortcuts, replacing the unreferenced template image.
- Remove the template icon files that the new set replaces, so no stale branding remains.
- Keep the navigation and page layout unchanged; this is a document-level identity change.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `app-host`: the document additionally serves and references an application icon that reflects
  the app's purpose.

## Impact

- `Division 2 Item Tracker/wwwroot/` icon assets and `App.razor` (`<link rel="icon">` and touch
  icon).
- The asset format and sizes are chosen in the design/tasks; no C# behavior changes.
- `doc.md` (file structure and shell description) and `README.md` if they mention the icon.
