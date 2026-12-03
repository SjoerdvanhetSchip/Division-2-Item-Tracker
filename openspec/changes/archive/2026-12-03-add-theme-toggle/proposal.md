# Proposal

## Why

The application ships a single hard-coded light palette: colors are written directly into the page,
layout, and component styles. The repository rules require both themes with a user choice, and a
player checking the catalog in a dark room should not be forced into a bright page.

## What Changes

- Replace hard-coded colors with a small set of semantic theme tokens (surfaces, text, borders,
  accents, rarity colors) defined once, so every page and component reads the same tokens.
- Offer **Light**, **Dark**, and **Follow system** on the settings page, defaulting to the operating
  system preference when the user has not chosen.
- Apply the chosen theme to the document before the first paint and switch immediately on change,
  with no flash of the wrong theme.
- Persist the choice per browser, using the preference store introduced by the settings change.
- Keep the existing rarity accents readable in both themes and keep color from being the only cue.

## Capabilities

### New Capabilities

- `theming`: theme tokens, the light and dark palettes, the system-preference default, and applying
  a persisted theme without a flash.

### Modified Capabilities

None. The theme control lives on the settings page, but the settings capability's requirements do
not change; the theming capability owns the preference's behavior.

## Impact

- `Division 2 Item Tracker/wwwroot/css/app.css` and every `*.razor.css` that contains a color
  literal, including `Pages/Items.razor.css` (rarity accents) and the layout shell.
- `App.razor` and a small `wwwroot/js/` script for the pre-paint theme class, if the design chooses
  browser storage.
- `Pages/Settings.razor` and the preference store from the settings change.
- Theme tests (palette/token mapping and persisted-value parsing) in
  `Division 2 Item Tracker/Tests/`.
- `doc.md` (appearance behavior and the color-token convention) and `README.md`.
