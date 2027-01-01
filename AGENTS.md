# AGENTS.md — Division 2 Item Tracker

Guidance for AI agents (and humans) working in the **Division 2 Item Tracker** project.

This file **extends** [../AGENTS.md](../AGENTS.md) with what is specific to this project. Where the
two disagree, the repository-level rules lead.

## What this project is

A small **Blazor Web App** (Interactive Server) that keeps a checklist of the **exotic and named
items** in The Division 2. It mirrors the catalog from [prototrack.gg](https://prototrack.gg/exotic-gear.php)
into a local **SQLite** database through EF Core, shows one checkbox per item, and stores what the
user has collected. A second page tracks **gear mods**: a wanted count per mod and the roll of every
collected copy.

The app runs on the local machine with `dotnet run`. It is **not** a static site: the catalog fetch
happens server-side because the source sends no CORS headers, and SQLite needs a real file.

It targets **.NET 10** (`net10.0`), with nullable reference types and implicit usings enabled.

## Current state

- `Pages/Home.razor` shows collected/total per rarity and category, the gear-mod card, and the last
  sync.
- `Pages/Items.razor` is the checklist: search, filters, grouped rows, checkboxes, refresh button.
- `Pages/GearMods.razor` is the compact gear-mod tracker: a header line with the wanted count at the
  right, a sort button that shows copies highest first, collapsible groups and mods, and up to three
  side-by-side copy editors with a slider and an editable value box each.
- `Pages/Settings.razor` shows the app version, catalog state, and source address, and hosts the
  per-browser preference sections, including the theme and language choices.
- `Pages/Error.razor` and `Pages/NotFound.razor` are the failure and 404 pages.
- `Layout/MainLayout.razor` and `Layout/NavMenu.razor` are the shell.
- `Models/`, `Data/`, and `Services/` hold the item catalog model, the fixed gear-mod catalog, the EF
  Core context, the ProtoTrack atlas locator, source and parser, the item/gear-mod services, the
  localization support, and the per-browser preference store, theme applier, and language choice.
- `Resources/` holds the English resource files for the shell, the pages, and display-only labels.
- `Tests/` holds the xUnit tests (401 at the time of writing).

There is no authentication and no per-user server state; the only per-browser state is the
preference cookies. The schema is upgraded with EF Core migrations, including a baseline for
databases created before them.

## How the solution is laid out

| Path | What it is |
|------|------------|
| `AGENTS.md`, `doc.md`, `styleguide.md`, `README.md` | The solution docs and the public entry point, at the git repository root. |
| `Division 2 Item Tracker.slnx` | The solution (XML format), at the git repository root. |
| `.gitignore` | Ignores build output, the SQLite files, and `.idea/`. |
| `openspec/` | OpenSpec project: `config.yaml`, `specs/`, `changes/`, and `changes/archive/`. |
| `.opencode/` | Generated OpenSpec skills and commands. |
| `opencode.json` | OpenCode config for this solution: loads the skills in `.opencode/skills` and pulls in `../AGENTS.md`. The repository-level config one folder up still applies. |
| `Division 2 Item Tracker/` | The web application. |
| `Division 2 Item Tracker/Program.cs` | Host bootstrap: database factory, services, hosted startup sync. |
| `Division 2 Item Tracker/App.razor`, `Routes.razor` | HTML document and router. |
| `Division 2 Item Tracker/SharedResource.cs` | Marker type for the shell resource file. |
| `Division 2 Item Tracker/Pages/` | Routable pages (components with `@page`). |
| `Division 2 Item Tracker/Layout/` | Layout components and their scoped CSS. |
| `Division 2 Item Tracker/Models/` | `Item`, `CatalogEntry`, `ItemRarity`, `ItemCategory`, sync state/result, and the gear-mod definitions, targets, copies, and state. |
| `Division 2 Item Tracker/Data/` | `ItemTrackerDbContext` and the migrations. |
| `Division 2 Item Tracker/Resources/` | English resource files: shell text, per-page text, and display-only labels. |
| `Division 2 Item Tracker/Services/` | Sync, refresh runner, startup sync, catalog reads/writes, the gear-mod service, and localization support (`SupportedCulture`, `CulturePreference`, `DisplayText`). |
| `Division 2 Item Tracker/Services/ProtoTrack/` | Catalog options, atlas locator, HTTP source, JSON parser. |
| `Division 2 Item Tracker/Tests/` | The xUnit test project, inside the web project folder. |
| `Division 2 Item Tracker/wwwroot/` | Static assets: CSS, Bootstrap, the application icon (`favicon.svg`, `favicon.png`, `apple-touch-icon.png`), and the hover placement script. |
| `.idea/`, `bin/`, `obj/` (project and tests) | Local IDE settings and build output — not source. `.idea/` is gitignored. |

The project name contains spaces, so the root namespace is `Division_2_Item_Tracker`;
`Properties/AssemblyInfo.cs` adds the `RootNamespace` assembly attribute so `IStringLocalizer<T>`
finds the resource base names. Do not rename the assembly to that underscore form: it also renames
the scoped CSS bundle and can leave incremental builds with mismatched CSS scope IDs. The web
project excludes `Tests/**` from its default compile and content items; keep that exclusion when
adding test folders.

## How to make changes

1. Read [`doc.md`](doc.md) first — especially the open questions. If your change depends on one of
   them, ask rather than picking an answer.
2. Plan non-trivial work as an OpenSpec change in the git repository root: `/opsx-propose` writes the
   proposal, specs, design, and tasks; review them, implement with `/opsx-apply`, then archive with
   `/opsx-archive`. Small fixes can go straight in.
3. Follow [`styleguide.md`](styleguide.md) for C# and Razor.
4. Keep the item and gear-mod model, source access, parsing, and EF Core out of `.razor` files.
   Components render and raise events; services gather and store. That is what keeps the logic
   testable.
5. Add or update tests with the logic, then run them.
6. Update [`doc.md`](doc.md) when the behavior, the entry point, the source boundary, the pages, the
   configuration keys, or the project layout changes. Update the `NavMenu` when a page is added or
   removed.

## Verification

- `dotnet build "Division 2 Item Tracker.slnx"` from the repository root succeeds on this machine
  (.NET SDK 10.0.404, 0 warnings, 0 errors as of the last check).
- `dotnet test "Division 2 Item Tracker.slnx"` runs the xUnit suite (401 tests passing at the time of
  writing). Never present a build as test evidence.
- Manual check: `dotnet run --project "Division 2 Item Tracker"` and open the printed URL (launch
  settings use `http://localhost:5034` and `https://localhost:7047`). The database lives at
  `%LOCALAPPDATA%\Division2ItemTracker\itemtracker.db` (a `ConnectionStrings:ItemTracker` value
  overrides it, and an existing database in the app folder is adopted once); the first start syncs
  264 items, and `/mods` shows the 17 gear mods.
- `dotnet build`, `dotnet test`, and the read-only `openspec` commands (`validate`, `list`, `show`,
  `status`, `instructions`, `context`, `schemas`, `view`, `doctor`, `store list`) are allow-listed in
  [../opencode.json](../opencode.json); `openspec` write commands (`new`, `sync`, `archive`, `update`)
  still prompt.
- `openspec` is on the user PATH (`C:\Users\Sjoerd\AppData\Local\Programs\openspec`); call it as
  `openspec ...`. If a session reports it is not recognized, that session started before the PATH
  entry was added — restart OpenCode instead of prefixing `$env:PATH = ...`.
- `openspec validate --all` from the git repository root checks the specs and changes.
- **Release-only CI.** A pushed `v*` tag runs `.github/workflows/release.yml`, which checks the tag
  against the project version, builds and tests, publishes the win-x64 package, and attaches it to
  the GitHub release. A branch push still builds and tests nothing, so run the commands locally.

## Git

The repository is published at
[`SjoerdvanhetSchip/Division-2-Item-Tracker`](https://github.com/SjoerdvanhetSchip/Division-2-Item-Tracker)
(remote `origin`, branch `main`). The repository root is this folder — the solution folder, not the
web project. Everything here is versioned: the docs, the `.slnx`, `.gitignore`, `openspec/`,
`.opencode/`, and the web and test projects. Only build output, `*.db`, and `.idea/` are ignored.
Follow the repository-level Git and OpenSpec change-branch workflow: work on
`change/<change-name>`, commit each phase there with a Conventional Commit subject of 50 characters
or fewer, merge through a reviewed Pull Request, and keep `main` runnable. The README is the public
entry point, so keep it consistent with [`doc.md`](doc.md).

## Project gotchas

- **Server-side, single-user.** The app has no authentication; anyone who can reach it can change
  checkboxes. Do not add secrets to the client, and do not assume per-user state.
- **The source has no CORS headers.** prototrack.gg cannot be fetched from browser code. Any refresh
  must stay server-side; do not move the fetch into a WASM component.
- **The source depends on ProtoTrack's page and atlas shape.** Each page must carry a
  `#wa-app[data-catalog]` link, and the JSON atlas it points at must list items.
  `AtlasLocator` reads the link and `ProtoTrackItemParser` maps the atlas. If a page or atlas stops
  yielding items, the refresh fails loudly with the page URL rather than storing an empty catalog.
  Update the locator, parser, and fixtures together.
- **Refreshes must not touch collection state.** `CatalogSyncService` overwrites catalog columns only
  for untouched ProtoTrack rows; `CollectedUtc` and `FirstSeenUtc` are preserved. Brand and
  acquisition values are GUID-keyed lookup tables linked to items; `HasPerfectVariant` is initialized
  from the talent name on insert and then left to the user. A new atlas id
  adopts a single stored non-user-owned row with the same normalized name, category, and rarity, so a
  source rename does not orphan a checkmark. Rows added, edited, or kept by the user are
  `IsUserOwned` and skipped by a refresh. Items that disappear from the source are recorded in
  `PendingItemRemovals` for the user to **Deactivate** or **Keep**, never deactivated automatically.
- **One refresh at a time.** Startup and the Items page share `CatalogSyncRunner`'s semaphore. Keep
  it a singleton; do not register a second runner or call the source directly from a page.
- **Gear mods are a code catalog.** `GearModCatalog` holds the 17 definitions; nothing fetches or
  syncs them, and `ModKey` has no foreign key. `GearModService` is the boundary that validates keys,
  clamps rolls, and rejects a fourth copy. Targets and copies with a retired key stay in the database
  and are simply hidden.
- **Text is localized; vocabulary is not.** Every visible chrome string comes from `Resources/`
  through `IStringLocalizer<T>`, with display-only labels resolved by `DisplayText`. Keep gear-slot,
  weapon-type, gear-mod-key, and stored-value spellings invariant; localize only the displayed label.
  The `RootNamespace` assembly attribute in `Properties/AssemblyInfo.cs` keeps resource base names
  aligned with the localizer without renaming the assembly.
- **SQLite is upgraded with EF Core migrations.** `DatabaseInitializer` baselines a database created
  before migrations existed, then applies pending migrations. Add a migration for every schema
  change; never delete the database to change the schema, because that loses collection state. Every
  key is a GUID and the item catalog is normalized into identity, details, classification, sync
  timestamps, and an optional collection row; a refresh never writes the collection row. The
  normalization migration preserves every stored value, and its `Down` fails on purpose - returning
  to an older version means restoring a pre-upgrade backup. The database file is gitignored.
- **Test project location.** The test project lives in `Division 2 Item Tracker/Tests/`, inside the
  web project folder, and the web project excludes `Tests/**`. The git root is the solution folder
  one level above, so the tests are versioned too. Keep them next to the code they test.
- **`.idea/` is local only.** The Rider/IntelliJ settings folder is ignored by `.gitignore`; do not
  force-add it.
- **Template pages are gone.** Do not reintroduce `Counter` or `Weather`; they were scaffolding.
- **OpenSpec output is generated.** `.opencode/skills/` and `.opencode/commands/` come from the
  OpenSpec CLI. Refresh them with `openspec update`; do not hand-edit them. `openspec/config.yaml`
  is meant to be edited.
- **Target framework is .NET 10.** Keep `net10.0`; do not downgrade because another runtime happens
  to be installed.

## Documentation

- **Start here**: [`doc.md`](doc.md) — what the project does, its shape, and the open decisions.
- **Style**: [`styleguide.md`](styleguide.md) — the C# and Razor conventions for this project.
- **Specs**: `openspec/` — required behavior per capability and in-flight changes.
- **Always update [`doc.md`](doc.md)** when you add, remove, or change something it describes.
- If a referenced file is not present, ask the user for it (or where to find it) rather than
  assuming its contents.
