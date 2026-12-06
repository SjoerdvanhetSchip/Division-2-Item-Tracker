# Tasks

## 1. Database location

- [x] 1.1 Add a plain location helper that turns `ConnectionStrings:ItemTracker` and the current
      user's local application-data folder into a connection string, data-source path, and a flag
      that says whether the per-user default applies. Cover an explicit absolute path, an explicit
      relative path resolved against the content root, no configured value, and an unavailable
      local application-data folder in xUnit tests, and verify `dotnet test "Division 2 Item
      Tracker.slnx" --filter "FullyQualifiedName~DatabaseLocation"` passes.
- [x] 1.2 Add a one-time adoption step that copies a legacy `itemtracker.db` from the content root
      into the per-user location with SQLite's backup API when the default applies and the target is
      missing, and add tests that the copy keeps the data, that an existing target is untouched, and
      that an explicit path never triggers a copy; verify the filtered tests pass.
- [x] 1.3 Wire `Program.cs` to the helper, remove the default connection string from
      `appsettings.json`, and verify from source that the app creates
      `%LOCALAPPDATA%\Division2ItemTracker\itemtracker.db`, adopts an existing folder database, and
      serves the same collection state as before.
- [x] 1.4 Update the `doc.md` configuration table and storage notes and the `README.md` run section
      with the new default, the override, and the adoption behavior; verify every documented key and
      path matches the code.

## 2. Packaged startup

- [x] 2.1 Add a content-root decision that uses the executable's folder when `wwwroot` sits beside
      it and the default working directory otherwise, cover both branches with xUnit tests, wire it
      into `Program.cs`, and verify `dotnet run` still serves the project's static assets.
- [x] 2.2 Add `"Urls": "http://localhost:5034"` and the browser-launch setting to
      `appsettings.json`, apply HTTPS redirection and HSTS only when a configured address uses
      HTTPS, and verify a Development run serves over HTTP without the HTTPS-port warning.
- [x] 2.3 Add a browser-launch decision that opens the configured HTTP address only outside
      Development, when enabled, and in an interactive session; launch it after the server starts,
      log a warning instead of failing when the shell rejects it, and cover the decision with xUnit
      tests.
- [x] 2.4 Document the startup behavior, the new configuration keys, and the data and browser
      locations in `doc.md` and `AGENTS.md`; verify the documented values match `appsettings.json`
      and the code.

## 3. Publish package

- [x] 3.1 Add `Properties/PublishProfiles/win-x64.pubxml` (Release, `win-x64`, self-contained,
      single file, native libraries for self-extract, no trimming or AOT) and verify
      `dotnet publish "Division 2 Item Tracker" -c Release -p:PublishProfile=win-x64` produces the
      executable, `wwwroot`, and `appsettings.json` in the publish folder.
- [x] 3.2 Add the publish and hand-over steps to `README.md` (unzip, run the executable, where the
      data lives, how to back it up or reset it), update the layout notes in `doc.md`, and verify
      the documented command and paths against a real publish.
- [x] 3.3 Start the published executable from a different working directory and verify the browser
      opens `http://localhost:5034`, the pages and scoped CSS load, the catalog syncs, and the
      database is created under `%LOCALAPPDATA%` rather than beside the executable.
- [x] 3.4 Move the published folder to a second location and verify it still starts and keeps the
      same collection state.

## 4. Language hand-over hint

- [x] 4.1 Add the localized hint under the language selector on the settings page explaining that a
      full set of texts, for example as an Excel file, can be delivered so another language can be
      added, with its resource entry; verify the settings page renders the hint and that no file
      upload or intake is introduced.

## 5. Integration check

- [x] 5.1 Run `dotnet build "Division 2 Item Tracker.slnx"` (0 warnings) and
      `dotnet test "Division 2 Item Tracker.slnx"` (all tests passing), then walk the Home, Items,
      Mods, and Settings pages from source and confirm collection state, gear-mod copies, the theme,
      and the language choice are unchanged.
- [x] 5.2 With a legacy database in the app folder and no per-user database, start once and confirm
      the collection state appears and the legacy file is still present as a backup.
- [x] 5.3 Run `openspec validate --all` and confirm this change and every spec pass.

## Workflow follow-up

- Stage the change and leave the commit to the user as a `spec:` commit.
- Implement only after the review and the explicit start signal, then archive after the project's
  review requirements are satisfied.
