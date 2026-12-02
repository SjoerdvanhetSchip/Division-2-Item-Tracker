# Tasks

## 1. Localization infrastructure

- [ ] 1.1 Add a plain supported-culture list (English as the default, with a display name per
      culture) and a helper that maps a stored culture name to a supported culture, falling back to
      English for an unknown or missing value; add xUnit tests for the supported entry, an unknown
      name, and an empty name, and verify `dotnet test "Division 2 Item Tracker.slnx" --filter
      "FullyQualifiedName~SupportedCulture"` passes.
- [ ] 1.2 Register `AddLocalization` with `ResourcesPath = "Resources"`, configure
      `RequestLocalizationOptions` from the supported-culture list with the cookie provider first,
      add `UseRequestLocalization` before routing in `Program.cs`, and verify an English request
      renders and the app starts with no missing-resource warnings.
- [ ] 1.3 Add a `SharedResource` marker class and its English resource file for text shared by the
      shell, and verify a unit test can resolve a localized name through
      `IStringLocalizer<SharedResource>` from a built service collection.

## 2. Shell text and document language

- [ ] 2.1 Replace the hard-coded navigation labels in `Layout/NavMenu.razor` and any layout text in
      `Layout/MainLayout.razor` with `SharedResource` lookups; verify every link still reads the
      same English text and navigates.
- [ ] 2.2 Move the `App.razor` error-banner text and the page title into resources, and set the
      document's `lang` attribute from the active culture instead of the literal `en`; verify the
      rendered document carries the active culture code.
- [ ] 2.3 Resource-enable `Pages/Error.razor` and `Pages/NotFound.razor`; verify both pages render
      their unchanged English text and that a request for a missing route still shows the not-found
      page.

## 3. Screen text

- [ ] 3.1 Add `Resources/Pages/Home.resx`, replace every visible literal in `Pages/Home.razor`
      (headings, category and rarity labels, card labels, sync sentence) with lookups, and verify
      the page renders unchanged English text with the same counts.
- [ ] 3.2 Add `Resources/Pages/Items.resx`, replace every visible literal in `Pages/Items.razor`
      (search placeholder, filter and sort labels, group headings, action buttons, status and empty
      text), and verify search, filters, grouping, and the refresh button behave as before.
- [ ] 3.3 Add `Resources/Pages/GearMods.resx`, replace every visible literal in
      `Pages/GearMods.razor` (header, sort button, group and mod labels, copy editor labels, slider
      and value-box text), and verify grouping, sorting, and all three copy editors still work.
- [ ] 3.4 Add `Resources/Pages/Settings.resx` for the settings page created by the settings change,
      including the application-information labels and the preferences heading, and verify the page
      renders unchanged English text.
- [ ] 3.5 Localize the display labels that come from code rather than components: category, gear
      slot, rarity, and gear-mod group labels, the dashboard card titles, and the gear-mod names,
      while keeping the slot spellings and mod keys that parsing and storage rely on invariant; add
      a test that the parse vocabulary still matches the English source spellings, and verify the
      Home and Items pages show the localized labels.
- [ ] 3.6 Document in `doc.md` and `styleguide.md` which text is localized chrome, which is
      display-only domain vocabulary, and which stays invariant because parsing or storage depends
      on it; verify the note matches the code.

## 4. Language setting

- [ ] 4.1 Add the language select to `Pages/Settings.razor`, listing the supported cultures with
      their display names and showing the active one, and write the selection through the
      preference helper using the cookie value format that `RequestLocalization` reads; verify the
      stored cookie is present after a change.
- [ ] 4.2 Reload the page after a language change so request, circuit, document language, and
      resources agree, and confirm an unsupported stored culture falls back to English; verify by
      setting a bogus culture cookie and reloading.
- [ ] 4.3 Document the localization behavior, the `Resources/` convention, and the supported-culture
      list in `doc.md`, and update the settings entry in the pages table; verify the documented
      file paths exist.

## 5. Culture-aware formatting

- [ ] 5.1 Replace the fixed date pattern in the Home and Items sync sentences with the active
      culture's date and time formatting and a localized "item(s)" count, add tests with two
      cultures that differ in date order or separators, and verify the filtered tests pass.
- [ ] 5.2 Format displayed counts and gear-mod roll values with `CurrentCulture` while keeping
      stored values and gear-mod input parsing on `InvariantCulture`; add a test that a
      comma-decimal input still parses to the same stored value, and verify the gear-mod tests pass.
- [ ] 5.3 Document in `doc.md` which values are culture-formatted for display and which stay
      culture-invariant for storage and parsing; verify the note matches the code.

## 6. Integration check

- [ ] 6.1 Run `dotnet build "Division 2 Item Tracker.slnx"` (0 warnings) and `dotnet test "Division
      2 Item Tracker.slnx"` (all tests passing), then walk every page with only English available
      and confirm: no visible string regressed, the selector shows English, timestamps render with
      the active culture, and catalog, collection, and gear-mod data are unchanged.

## Workflow follow-up

- Archive the change after the project's review requirements are satisfied.
