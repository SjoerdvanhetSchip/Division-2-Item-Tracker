# Proposal

## Why

The app is handed over as an executable, but that file shows the generic .NET icon in Explorer, the
taskbar, and shortcuts. The application already has its own icon artwork for the browser, so the
executable should carry the same identity.

## What Changes

- Build a Windows icon file from the existing application artwork and keep it in the repository.
- Reference it from the project so the compiler embeds it in the executable, covering Explorer, the
  taskbar, the window, and shortcuts.
- Keep the browser favicon as it is.

Out of scope: new artwork, a different icon per page, and installer or shortcut icons.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `app-host`: the executable itself carries the application icon, not only the web document.

## Impact

- New icon file under `Division 2 Item Tracker/`.
- `Division 2 Item Tracker/Division 2 Item Tracker.csproj`: the `ApplicationIcon` property.
- `doc.md`: the icon asset is listed.
- `openspec/specs/app-host/spec.md` through the delta.
