# Tasks

## 1. Palette and tokens

- [x] 1.1 Inventory every color literal in `wwwroot/css/app.css` and the scoped styles, then define
      the light and dark token sets and `color-scheme` in `app.css`, mapping to Bootstrap variables
      where one exists, and replace the error UI's `color-scheme: light only` override so it follows
      the active theme; verify no literal color remains in a component style and both palettes
      render, including the error banner.
- [x] 1.2 Replace the literals in `Layout/MainLayout.razor.css`, `Layout/NavMenu.razor.css`,
      `Pages/Home.razor.css`, `Pages/GearMods.razor.css`, and `Pages/Items.razor.css` with the
      tokens, and review the `navbar-dark` class in `Layout/NavMenu.razor` so the navigation stays
      readable in both themes while the rarity accents and the collected state do too; verify each
      page in light and dark.

## 2. Theme resolution and switching

- [x] 2.1 Add a plain theme-preference helper that parses a stored value into light, dark, or
      system, treats an unknown value as system, and resolves the effective theme for a system
      preference; add xUnit tests for every value and verify the filtered test passes.
- [x] 2.2 Render the stored theme on the document element from the cookie in `App.razor` and add
      the inline pre-paint script that applies the operating system preference when no choice is
      stored; verify a stored dark theme paints dark on first load and a new browser on a dark
      system paints dark.
- [x] 2.3 Add the theme select to `Pages/Settings.razor`, wire it to the preference store, and
      extend `wwwroot/js/preferences.js` to apply the change to the document and to follow
      `prefers-color-scheme` changes while **Follow system** is active; verify a switch updates the
      page without a reload and survives a reload.
- [x] 2.4 Update `doc.md` with the appearance behavior, the theme tokens, and the settings entry,
      and adjust the pages table; verify the documented values match the implemented palettes.

## 3. Integration check

- [x] 3.1 Run `dotnet build "Division 2 Item Tracker.slnx"` (0 warnings) and `dotnet test "Division
      2 Item Tracker.slnx"` (all tests passing), then check every page in both themes at wide and
      narrow widths, including the checklist hover panels, rarity badges, collected rows, and the
      gear-mod sliders.

## Workflow follow-up

- Archive the change after the project's review requirements are satisfied.
