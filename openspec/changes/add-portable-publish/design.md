# Design

## Context

See `proposal.md` for the motivation. Relevant current behavior:

- `Program.cs` builds the connection string from `ConnectionStrings:ItemTracker`, anchoring a
  relative `Data Source` to `builder.Environment.ContentRootPath`. `appsettings.json` sets that
  connection string to `Data Source=itemtracker.db`.
- Content root defaults to the process working directory. `dotnet run` sets it to the project
  folder; a published app usually gets the executable's folder when double-clicked, but not when it
  is started from elsewhere.
- `DatabaseInitializer` runs migrations at startup and fails loudly if the database cannot be
  upgraded.
- The published output is not defined: no publish profile and no self-contained settings.
- There is no HTTPS certificate for a packaged app, and `launchSettings.json` only applies to
  `dotnet run`.

The app has no authentication and stores one user's collection state. The catalog is fetched
server-side because prototrack.gg sends no CORS headers.

## Goals / Non-Goals

**Goals:**

- A self-contained, no-installer Windows build that a non-developer can unzip and start.
- A database location that is writable without admin rights and survives replacing the app folder.
- No loss of existing collection state when the default location moves.
- Predictable startup: correct assets, local URL, browser opened once, clear failure on a taken port.
- A storage configuration a hosted website can reuse without code changes.

**Non-Goals:**

- Installer, MSIX, code signing, auto-update, or a tray icon.
- Single-instance handling; a second launch fails on the port.
- Accounts, shared state, or multi-user data separation.
- Browser storage (`localStorage`/IndexedDB); that would replace the SQLite/EF Core data layer.
- Changing the schema or the migration chain.

## Decisions

### Keep SQLite server-side, per user

The browser is only the UI in Blazor Server: checkmarks and gear-mod copies are written through EF
Core on the server, and the catalog is fetched there. Moving state into browser storage would replace
the data layer and still not give a hosted website shared state. It would also make two browsers on
the same machine disagree. The chosen direction also matches the eventual website: the same services
keep talking to SQLite, with only the connection string changing.

Alternative rejected: browser storage. It would remove the server database but require a rewrite of
the services and the tests, and it cannot represent the catalog fetch that must stay server-side.

### Default to `%LOCALAPPDATA%\Division2ItemTracker\itemtracker.db`

`Environment.SpecialFolder.LocalApplicationData` is writable per user, needs no elevation, and is not
roamed. The application creates the `Division2ItemTracker` folder on first use.

Configuration precedence:

1. An explicit `ConnectionStrings:ItemTracker` wins. An absolute `Data Source` is used as-is; a
   relative one still resolves against the content root, preserving the current developer workflow
   and tests.
2. With no connection string, the per-user default applies.

`Program Files` and the publish folder are deliberately not used: they can be read-only, and a
replaced folder would take the data with it. Roaming application data was rejected because a SQLite
file is large and machine-specific; `ProgramData` was rejected because it is shared and often needs
elevation.

If the local application-data folder is unavailable (empty), the content root is the fallback so the
app still starts.

### Adopt a legacy database once

When the resolved location is the per-user default, the target file does not exist, and the content
root contains `itemtracker.db`, the app copies the legacy database into the default location before
opening it. The copy uses SQLite's backup API rather than a raw file copy, so a database in WAL mode
is captured consistently. The legacy file is left in place as a backup.

This runs before the startup migration check and only when the target is missing, so it never
overwrites stored state. It preserves the developer's existing collection after the default moves and
also covers someone upgrading a portable folder. A target that already exists is never touched.

Alternative rejected: rename/move the legacy file. A copy is safer, keeps a backup, and works across
volumes.

### Detect a published content root, do not force one

`WebApplication.CreateBuilder` defaults the content root to the working directory. Pinning it to
`AppContext.BaseDirectory` unconditionally would break `dotnet run`, where static web assets are
served from the project folder while the binaries live under `bin/`.

The app uses `AppContext.BaseDirectory` only when `wwwroot` exists beside the executable, which is
true for a published app and false for a development build; otherwise it keeps the default. This
keeps `dotnet run` unchanged and makes a published app independent of the launching directory.

### Fixed local HTTP address

`appsettings.json` gains `"Urls": "http://localhost:5034"`, so a published app listens where the docs
say. A fixed port keeps the browser address stable and makes the auto-open URL trivial. Dynamic ports
were rejected because they break bookmarks and make the launch message unpredictable.

When the configured URLs contain no `https://` address, HTTPS redirection and HSTS are not applied.
A packaged local app has no certificate, and applying them only produces a redirect warning and a
useless upgrade attempt. A hosted deployment can supply an HTTPS URL and keep the existing behavior.

A taken port fails startup with the framework's address error before the browser opens; no silent
fallback to another port.

### Open the browser after the server listens

After `StartAsync` (not `RunAsync`), and only outside Development, with `Launch:OpenBrowser` enabled
(default), and when `Environment.UserInteractive` is true, the app opens the configured HTTP URL with
`Process.Start(UseShellExecute = true)`. Development keeps using `launchSettings.json`, so a
developer does not get two tabs; a service or CI run has no interactive session and stays silent.

The decision (should open, which URL) is a pure helper with tests; the actual process launch is
guarded and logs a warning instead of failing startup if the shell rejects it.

### Language hand-over hint

The settings page shows a short line under the language selector: a full set of texts, for example as
an Excel file, can be delivered so another language can be added. It is a static localized string,
not an upload or a workflow: the app accepts no files, and a translation is still added as a resource
file plus a `SupportedCulture` entry. The hint lives in the settings resources like every other chrome
string, so it is translated with the rest of the page.

### Publish profile

`Properties/PublishProfiles/win-x64.pubxml` selects Release, `win-x64`, self-contained, single file,
and `IncludeNativeLibrariesForSelfExtract` so the SQLite native library is carried in the executable.
Trimming and AOT stay off: Razor components, EF Core, and resource lookup rely on reflection.

The publish folder is the distributable: executable, `wwwroot`, `appsettings.json`, and the runtime
files that single-file publishing leaves outside the bundle. A framework-dependent build was
rejected because the recipient would need the ASP.NET Core runtime installed.

## Risks / Trade-offs

- **Antivirus and SmartScreen warn about an unsigned single-file executable** → document it; code
  signing is a later decision, not part of this change.
- **The package is large (~100 MB)** → accepted for a runtime-free hand-over; a framework-dependent
  zip remains possible by publishing without the profile.
- **First run needs internet** → document that the catalog syncs from prototrack.gg; offline first
  run leaves an empty checklist, as today.
- **Legacy adoption can copy a corrupt or unrelated `itemtracker.db`** → only runs when the target is
  missing, leaves the source untouched, and the startup migration check still fails loudly on an
  incompatible schema.
- **A stale per-user database outlives a deleted app folder** → document the data path and that
  deleting it resets collection state; this is also what makes updates safe.
- **Port 5034 is taken** → startup fails with the address in the error; changing `Urls` is the
  documented escape hatch.
- **`Environment.UserInteractive` is false in some shells** → the app still starts; only the
  automatic tab is skipped, so document the URL.

## Migration Plan

1. Deploy the new build next to the old app (or run from source). On first start the per-user
   database is created and, when a legacy `itemtracker.db` sits in the app folder, its contents are
   copied before migrations run.
2. Rollback: the legacy file is untouched and the old version still uses it. The newer state lives in
   `%LOCALAPPDATA%`; copying that file back into the app folder restores it for the old version.

No schema migration is added, so the database version stays compatible in both directions.
