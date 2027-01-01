# Developing

How to run, build, test, and publish Division 2 Item Tracker from source. For using the app, see the
[hand-over guide](<Division 2 Item Tracker/HANDOVER.txt>); the [README](README.md) is the visitor
entry point.

## Run

```powershell
dotnet run --project "Division 2 Item Tracker"
```

Open the printed URL (by default `http://localhost:5034`). The first start creates the database in
your per-user data folder (`%LOCALAPPDATA%\Division2ItemTracker\itemtracker.db`), applies the EF Core
migrations, and reads 264 items: 83 exotics and 181 named items. An existing `itemtracker.db` in the
application folder is copied there once, and the old file is kept as a backup. Set a
`ConnectionStrings:ItemTracker` value to use another location. An existing database is upgraded in
place, keeping your collection state. The upgrade to the normalized schema preserves every item,
collection timestamp, first-seen timestamp, and gear-mod copy, but it cannot be rolled back: keep a
copy of the database before starting a new version if you may want to return to an older one.

The catalog refreshes automatically when it is older than 24 hours, and on demand with the
**Refresh catalog** button on the Items page. Items that disappear from ProtoTrack are listed as
pending removals with **Deactivate** and **Keep** buttons (keeping one marks it user-owned so a later
refresh leaves it alone). **Add item** next to **Refresh catalog**, and the edit button beside a
row's external link, open a modal for changing every item field; saved items are user-owned and
survive refreshes. Brands and acquisition sources live in GUID-keyed lookup tables linked to items.
The editor's **Brand / variant** select is filtered by the chosen category (Gear brands, Weapon
variants, no select for **Other**; changing the category clears it). **Acquisition sources (N)**
shows the current selection count and opens a dedicated picker modal with a multi-select of catalog
sources and a **New source** input that stages names without writing them; confirming the picker
updates the editor, and only item **Save** creates staged lookup rows and saves the item atomically,
so **Cancel** writes nothing. In **Settings**,
**Manage acquisition sources** opens a wide popup with horizontally scrollable, full-title listboxes
and three lists (always available, possible hidden, hidden) to hide items by how they are acquired,
per browser.
The 17 gear mods are fixed in code and need no refresh; open **Mods** to set a wanted count and add
copies. **Settings** shows the app version, the catalog state, the source address, and the
per-browser preferences, including the **Light**, **Dark**, and **Follow system** theme choice and
the language selector (English today). The interface text comes from English resource files, so
another language is a translation file plus one supported-culture entry.

## Build and test

```powershell
dotnet build "Division 2 Item Tracker.slnx"
dotnet test "Division 2 Item Tracker.slnx"
```

## Publish

```powershell
dotnet publish "Division 2 Item Tracker" -c Release -p:PublishProfile=win-x64
```

The output is in `Division 2 Item Tracker/bin/Release/net10.0/publish/win-x64/`: the executable,
`wwwroot`, `appsettings.json`, and `README.txt`. Zip that folder to hand it over. The recipient
unzips it and runs `Division 2 Item Tracker.exe`; no .NET installation is needed, and the app opens
`http://localhost:5034` in the browser.

The data lives at `%LOCALAPPDATA%\Division2ItemTracker\itemtracker.db`, not beside the executable, so
replacing the app folder keeps it. Back it up by copying that file, or delete it to reset. Keep a copy
before upgrading if you may want to return to an older version, because the schema upgrade cannot be
rolled back.

To publish a release, bump `<Version>` in the csproj, commit, and push the matching `v<version>` tag
(for example `v1.0.0`). The release workflow builds and tests the solution, publishes the win-x64
package, and attaches the zip to the GitHub release for that tag; the app's update check reads the
latest release's tag and compares it with the running version.

## Layout

- `Division 2 Item Tracker/` - the web application: the checklist at `/items`, the gear-mod tracker
  at `/mods`, the summary at `/`, and settings at `/settings`, with the English resources under
  `Resources/`.
- `Division 2 Item Tracker/Tests/` - xUnit tests for the atlas locator, parser, storage, gear-mod
  logic, preferences, and localization.
- `openspec/` - specs and in-flight changes.
- `.opencode/` - generated OpenSpec workflows for OpenCode.
- `AGENTS.md`, `doc.md`, `styleguide.md` - working rules, documentation, and conventions.

## Planning

Non-trivial changes start as an [OpenSpec](https://openspec.dev) change in `openspec/changes/`.
Plan with `/opsx-propose`, implement with `/opsx-apply`, and archive with `/opsx-archive`. The
generated workflows in `.opencode/` are refreshed by `openspec update`.
