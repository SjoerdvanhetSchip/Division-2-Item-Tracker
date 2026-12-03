# Tasks

## 1. Preference store

- [x] 1.1 Add a plain `PreferenceCookies` helper that reads a named preference from request cookies
      and builds the URL-encoded cookie text for a value, treating missing and unreadable values as
      absent; add xUnit tests for a present value with encoded characters, a missing cookie, and an
      empty value, and verify `dotnet test "Division 2 Item Tracker.slnx" --filter
      "FullyQualifiedName~PreferenceCookies"` passes.
- [x] 1.2 Add a scoped `Preferences` service that reads and parses request cookies during static
      rendering, registers the snapshot with `PersistentComponentState`, restores it at circuit start,
      exposes `Get`/`SetAsync` and a change event, and falls back to the supplied default when a value
      is absent; register it in `Program.cs`, and add tests with a fake cookie source, state
      transport, and writer for parsing, transfer, defaults, and a change raised on write.
- [x] 1.3 Add `wwwroot/js/preferences.js` exporting a cookie-writing function, import it through JS
      interop where a preference is written (the module pattern already used for
      `wwwroot/js/item-hover.js`), and verify in the running app that the module writes a preference
      cookie that appears in `document.cookie` and survives a reload.

## 2. Settings page

- [x] 2.1 Add `Pages/Settings.razor` at `/settings` with an application-information section (app
      version from the executing assembly, catalog item count, last successful sync, and the
      configured source address) and an empty preferences section; verify the page renders the
      values shown on the dashboard for the same database.
- [x] 2.2 Add a settings link to `Layout/NavMenu.razor` and a `Pages/Settings.razor.css` using the
      existing card conventions; verify the link navigates and the page matches the shell at narrow
      and wide widths.
- [x] 2.3 Update `doc.md` (pages table, file structure, and the preference behavior) and
      `README.md`; verify the documented route and behavior match the running app.

## 3. Integration check

- [x] 3.1 Run `dotnet build "Division 2 Item Tracker.slnx"` (0 warnings) and `dotnet test "Division
      2 Item Tracker.slnx"` (all tests passing), then open `/settings` and confirm the version, item
      count, sync time, and source match the dashboard while the item, collection, and gear-mod data
      are unchanged. The store and cookie helper are exercised by their tests and the browser check
      because this change adds no preference control yet.

## Workflow follow-up

- Archive the change after the project's review requirements are satisfied.
