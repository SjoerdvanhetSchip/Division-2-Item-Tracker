# Proposal

## Why

The app only runs from source with the .NET SDK, so handing it to someone else is not realistic. If it
were published today, it would also write `itemtracker.db` next to the executable: that breaks when
the folder is read-only (for example under `Program Files`) and loses collection state when the
folder is replaced by an update. A packaged build needs a predictable, writable, per-user data
location.

## What Changes

- Add a Release publish profile for a self-contained Windows build: `win-x64`, single file, no
  trimming or AOT, no installer. The publish folder (executable plus `wwwroot` and configuration) is
  the distributable.
- Change the default database location to the current user's local application-data folder
  (`%LOCALAPPDATA%\Division2ItemTracker\itemtracker.db`). An explicit
  `ConnectionStrings:ItemTracker` still wins, and a relative `Data Source` still resolves against the
  content root, so a future hosted deployment only changes configuration.
- Adopt an existing `itemtracker.db` from the application folder into the new location the first
  time the per-user database is missing, so collection state and gear-mod copies survive the move.
- Anchor the content root to the executable's folder when the published assets are beside it, so a
  shortcut or another working directory cannot redirect static files or the database.
- Listen on `http://localhost:5034` by default and open the default browser once the server is ready
  outside Development and in an interactive session. A port that cannot be bound fails loudly.
- Keep SQLite and EF Core server-side and per user. Browser storage is rejected in this change: the
  catalog is fetched server-side (no CORS headers) and collection state is the database's job. If a
  hosted website needs shared or per-account state later, that is its own change.
- Add a localized hint under the language selector on the settings page: a reader can deliver a full
  set of texts (for example as an Excel file) so another language can be added.
- Update `README.md` with the publish and hand-over steps, and `doc.md` / `AGENTS.md` with the data
  path, configuration keys, and packaged startup behavior.

Out of scope: an installer, code signing, auto-update, single-instance handling, accounts, and a
browser-storage rewrite.

## Capabilities

### New Capabilities

None. The published package is still the same application host.

### Modified Capabilities

- `app-host`: where the database is created and how an existing one is adopted, and how the packaged
  application anchors its content root, listens on a local address, and opens the browser.

## Impact

- `Division 2 Item Tracker/Program.cs`: bootstrap, content root, database path resolution, startup
  browser launch, and HTTPS handling when no HTTPS address is configured.
- New storage and browser-launch helpers under `Division 2 Item Tracker/Services/` or `Data/`.
- `Division 2 Item Tracker/appsettings.json`: default connection string removed, `Urls` and browser
  launch settings added.
- `Division 2 Item Tracker/Division 2 Item Tracker.csproj` and a new `Properties/PublishProfiles/`
  profile.
- `Division 2 Item Tracker/Pages/Settings.razor` and the settings resources for the language hint.
- Tests for path resolution, legacy adoption, and the browser-launch decision.
- `README.md`, `doc.md`, `AGENTS.md`, the `app-host` spec, and the `localization` spec.
