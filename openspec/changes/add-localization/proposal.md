# Proposal

## Why

Every user-facing string is hard-coded English inside components, so a second language would mean
editing every page and no screen is localizable today. The repository rules require a language
setting and screens prepared for localization from the start.

## What Changes

- Move user-facing text out of the components into English resource files and resolve it through
  the framework's localization mechanism.
- Add a language selector to the settings page that lists the cultures the application declares as
  supported. Only English ships in this change; adding a translation becomes adding a resource file
  for that culture plus one supported-culture entry, with no component edits.
- Persist the selected culture, apply it to the request and the interactive circuit, and reflect it
  in the document's `lang` attribute.
- Format dates and numbers with the current culture instead of relying on the invariant style.
- Keep the English wording unchanged, so the visible app reads exactly as it does today.

## Capabilities

### New Capabilities

- `localization`: resource-based user-facing text, the supported-culture list, the language
  preference, applying a culture to requests and circuits, and culture-aware formatting.

### Modified Capabilities

None. The language control lives on the settings page, but the settings capability's requirements
do not change; the localization capability owns the preference's behavior.

## Impact

- `Program.cs` (localization and request-culture services) and the web project file (resource
  configuration).
- A `Resources/` area with the English resource files, plus edits across `Pages/`, `Layout/`,
  `App.razor`, and the display labels in `Models/` to consume them.
- `App.razor` for the document language attribute, and `Pages/Settings.razor` for the selector.
- Resource and culture tests in `Division 2 Item Tracker/Tests/`.
- `doc.md` (localization behavior and the resource convention) and `README.md`.
