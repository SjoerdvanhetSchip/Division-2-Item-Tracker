# Proposal

## Why

On the settings page the update status runs into the version text ("1.0.0Up to date"), and it has no
color at all, so the state is easy to miss. The status should read as a separate, recognizable note
while the text stays the primary cue.

## What Changes

- Separate the update status from the version visually, with a space and a distinct inline style.
- Color the status with the palette's success token when the app is up to date and its attention
  (danger) token when an update is available, readable in the light and the dark theme.
- Keep the text itself ("Up to date", "Update available: 1.1.0") as the primary cue; color only
  reinforces it.
- No change to the check itself, its caching, or its failure behavior.

Out of scope: a global banner or notification, a badge on the navigation menu, and any auto-update.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `settings`: the application-information section styles the update status and separates it from the
  version.

## Impact

- `Division 2 Item Tracker/Pages/Settings.razor` and `wwwroot/css/app.css` (or the page's scoped CSS).
- No service, model, or database changes; the existing theme tokens are reused.
