# Division 2 Item Tracker — Documentation

## In short

A small **Blazor Web App** (Interactive Server) that keeps a checklist of the **exotic and named
items** in The Division 2. It mirrors the item catalog from
[prototrack.gg](https://prototrack.gg/exotic-gear.php) into a local **SQLite** database, shows one
checkbox per item, and stores what you have collected.

It also tracks **gear mods**: how many copies of each mod you want and the roll of every copy you
own, scored as a share of the mod's maximum roll. The mod list is fixed in code, because ProtoTrack
has no mod page to mirror.

The item catalog is refreshed automatically when the app starts and the stored data is older than 24
hours, and on demand through a **Refresh catalog** button. The application runs on your machine with
`dotnet run`, or as the self-contained Windows package described in the README; it is not a static
site.

## Overview

- **Framework**: .NET 10 (`net10.0`), Blazor Web App with Interactive Server components.
- **Data**: EF Core 10 with the SQLite provider, one database file (`itemtracker.db`).
- **Solution**: `Division 2 Item Tracker.slnx` (the XML solution format) at the repository root.
- **Projects**:
  - `Division 2 Item Tracker/Division 2 Item Tracker.csproj` — the web application.
  - `Division 2 Item Tracker/Tests/Division 2 Item Tracker.Tests.csproj` — xUnit tests.
- **Repository**: [SjoerdvanhetSchip/Division-2-Item-Tracker](https://github.com/SjoerdvanhetSchip/Division-2-Item-Tracker)
  on GitHub, branch `main`, remote `origin` (SSH).
- **Bootstrap**: `Program.cs` registers the database factory, the ProtoTrack source, the sync
  services, the hosted startup sync, the item and gear-mod services, and request localization, then
  maps the interactive server render mode.
- **Localization**: English resource files resolved through `IStringLocalizer<T>`, with the culture
  chosen by a per-browser preference.
- **Nullable reference types and implicit usings** are enabled in both projects.

## Data flow

1. **Read** — `ProtoTrackCatalogSource` fetches each configured wiki page (`exotic-gear.php`,
   `named-weapons.php`, `named-gear.php`), finds its `#wa-app[data-catalog]` link with
   `AtlasLocator`, and fetches that JSON atlas.
2. **Map** — `ProtoTrackItemParser` turns each atlas into `CatalogEntry` records, classifies the
   slot text within the entry's category, and keeps an unrecognized category as **Other**. This is
   the only place that knows ProtoTrack's atlas shape. `CatalogPageValidator` rejects an atlas that
   yields no gear or weapon item.
3. **Store** — `CatalogSyncService` upserts the entries into SQLite, including the category, gear
   slot, weapon type, and raw slot text. When an atlas id is new, it adopts a stored row with the
   same normalized name, category, and rarity so collection state survives a source rename. Catalog
   columns are overwritten; `CollectedUtc` and `FirstSeenUtc` are never touched by a refresh.
4. **Present** — `ItemCatalogService` reads active items and writes collection state. `Pages/Items`
   renders the checklist and `Pages/Home` the totals.

The current source yields **264 items**: 83 exotics, 109 named weapons, and 72 named gear pieces. The
count follows the source, so it changes when ProtoTrack adds, renames, or removes items.

Gear mods bypass this flow entirely: there is no source, no parser, and no sync. `GearModCatalog`
is a fixed list in code and `GearModService` reads and writes only the user's targets and copies.

## Item taxonomy

Categories are the main slots: **Gear**, **Weapons**, and **Other**. Gear and Weapons carry one
specific sub-type; Other has none.

| Category | Specific types |
|----------|----------------|
| Gear | Mask, Backpack, Chest, Gloves, Holster, Kneepads |
| Weapons | LMG, Assault Rifle, SMG, Shotgun, Marksman Rifle, Rifle, Pistol |
| Other | — |

The order in this table is the canonical order. The slot/type filter lists gear slots before weapon
types, and the checklist groups appear as Gear, then Weapons, then Other, following the same slot and
type order. A group with an unrecognized slot text follows the recognized types in its category.

`Item.Slot` keeps the raw source text. A recognized text is normalized to its canonical label and
stored in `GearSlot` or `WeaponType`; an unknown text stays verbatim with no type. An item whose
category cannot be determined is Other rather than being dropped.

## Refresh behavior

- `CatalogStartupSync` runs in the background at startup and calls `CatalogSyncRunner.EnsureFreshAsync`.
- `EnsureFreshAsync` refreshes only when the last successful sync is older than
  `Catalog:RefreshIntervalHours` (default 24). It also skips automatic retries for 5 minutes after a
  failure, so a broken source is not hit on every page load.
- The **Refresh catalog** button calls `CatalogSyncRunner.RefreshAsync`, which ignores both checks.
- Only one refresh runs at a time; startup and the Items page share a semaphore.
- A failed refresh is logged, stored in `SyncStates.LastError`, and shown on the Items page. A
  failed refresh never empties the stored catalog.
- Items that disappear from the source are **not** deactivated automatically. The sync records them
  in `PendingItemRemovals` and keeps them active and visible; the checklist shows them with
  **Deactivate** and **Keep** actions. **Keep** marks the item user-owned so a later refresh never
  proposes removing it. **Deactivate** clears the active flag while keeping the item's details and
  collection record. This works the same for the unattended startup refresh and the manual button.
  A pending removal clears automatically if the item returns to the source.
- Items added or edited in the app are marked `IsUserOwned`. A refresh leaves those rows alone: their
  catalog fields, active flag, collection record, and first-seen timestamp are preserved, and a
  source rename does not adopt them as an existing row.
- When the source changes an item's id, the sync adopts a single stored non-user-owned row with the
  same normalized name, category, and rarity, so its collection state moves with it. An ambiguous or
  absent match inserts a new row; a row claimed by one entry cannot be adopted by another.

## Gear mods

ProtoTrack lists items, not mods, so the mod catalog lives in `Models/GearModCatalog.cs` and never
syncs. It holds 17 mods in three groups: 3 Offensive, 11 Defensive, and 3 Utility.

| Group | Mods |
|-------|------|
| Offensive | Critical Hit Chance, Critical Hit Damage, Headshot Damage |
| Defensive | Armor On Kill, Bleed Resistance, Blind/Deaf Resistance, Burn Resistance, Disorient Resistance, Disrupt Resistance, Ensnare Resistance, Incoming Repairs, Protection from Elites, Pulse Resistance, Shock Resistance |
| Utility | Repair Skills, Skill Duration, Skill Haste |

Every mod except **Armor On Kill** rolls a percentage on a 0.1 grid; Armor On Kill rolls whole armor
(1,500-19,000). Each definition carries its unit, minimum, and maximum, and its key is stable, so a
stored target or copy survives a display rename.

Each mod stores a **wanted count** of 1-3 and up to three **collected copies**, each with a roll and
the UTC time it was added. Completion combines the count with the roll quality:

```text
power(copy)  = copy roll / the mod's maximum          (0-1)
completion   = sum(power of the best wanted copies) / wanted count
percentage   = round(100 * completion)
complete     = wanted copies present and every counted copy at maximum
```

So a minimum roll still earns partial credit, an extra low roll never lowers the percentage, extra
copies never push it above 100%, and 100% is reached only when every counted copy is at maximum.
Lowering the wanted count keeps every copy; the best ones then count.

`Pages/GearMods.razor` (`/mods`) renders one section per group in canonical order. Each mod is a
compact card: a header line holds its name, the collected count over the wanted count, the power
percentage, the **Complete** marker at 100%, and the **Want** select at the right end. Below that, the
copy editors sit side by side in up to three equal columns, each with a slider, a number box showing
the roll at the unit's precision with its unit suffix, and a compact remove action; the **Add
collected copy** action sits at the end of the same row. A typed value is saved when the box loses
focus or Enter is pressed, clamped and rounded exactly like a slider drag, and an unreadable entry
restores the stored roll. Every edit saves immediately; a failed save shows an error naming the mod and
reloads the stored state. Group headings and mod headers collapse and expand through a toggle button;
everything starts expanded when nothing is stored, and the collapsed groups and mods are remembered
per browser across reloads. A **Sort copies by roll** button orders every
mod's copy editors by roll, highest on the left, without changing the stored order, rolls, or counts;
the page starts unsorted and a reload restores the collected order. The copy editors stack into one
column below 700px.

The home page appends a **Gear mods** card: fully complete mods over the total, and the average power
of every mod as its detail line.

## Data model

Every table has a GUID primary key, stored as canonical lowercase text, and every foreign key is a
GUID too. New rows use version 7 GUIDs (`Guid.CreateVersion7()`), while seeded lookups, the sync
singleton, and migrated rows use deterministic GUIDs so an upgrade and a restart are reproducible.
The old integer ids are gone.

| Table | Purpose |
|-------|---------|
| `ItemRarities`, `ItemCategories`, `GearSlots`, `WeaponTypes` | Seeded lookups: fixed GUID, the C# enum name as the unique stable `Key`, and a `SortOrder`. |
| `ItemBrands` | Category-keyed brand/variant lookup populated from ProtoTrack: GUID `Id`, `CategoryId` (Gear or Weapon), and a unique `(CategoryId, Key)` pair. |
| `AcquisitionSources` | Lookup table populated from ProtoTrack: GUID `Id` and unique `Key` for acquisition source titles. |
| `Items` | One row per exotic or named item: `Id` (GUID), the unique `SourceId`, `Name`, `IsActive`, and `IsUserOwned`. |
| `ItemDetails` | 1:1 with an item (`ItemId` is the primary key): nullable `BrandId` FK to `ItemBrands`, `HasPerfectVariant`, talent name and description, attributes, and source URL. |
| `ItemAcquisitionSources` | GUID `Id` with `ItemId` and `AcquisitionSourceId` FKs and a unique pair: links an item to each of its acquisition sources. |
| `ItemClassifications` | 1:1 with an item: `RarityId`, `CategoryId`, raw `Slot` text, optional `GearSlotId`, and optional `WeaponTypeId`, each referencing a lookup. |
| `ItemSyncStates` | 1:1 with an item: `FirstSeenUtc` and `LastSyncedUtc`. |
| `ItemCollections` | 0 or 1 per item: `ItemId` is the primary key and `CollectedUtc` is required. A row exists only while the item is collected. |
| `PendingItemRemovals` | 0 or 1 per item: `ItemId` (GUID PK/FK) and `DetectedUtc`. A row exists while the item is absent from the source and awaits a **Deactivate** / **Keep** decision. |
| `SyncStates` | One row with the fixed `CatalogSyncState.SingletonId`: last successful sync, last attempt, last error, item count. |
| `GearModTargets` | One row per mod the user set a wanted count for: GUID `Id`, unique `ModKey`, `WantedCount` (1-3). A missing row means 1. |
| `GearModCopies` | One row per collected copy: GUID `Id`, indexed `ModKey`, `Value`, and `CollectedUtc`. Copies are read in `Id` order. |

`Item.BrandOrVariant` and `Item.Acquisition` are read-only convenience members over those lookup
references (the latter joining source keys with `" · "`), so display, search, filtering, and hidden
sources keep working on the item aggregate.

`SourceId` is ProtoTrack's atlas slug (for example `st-elmo-s-engine`) and is unique. It is the key
a refresh matches on. User-added items get a `local:<guid>` id, and `IsUserOwned` marks any item added,
edited, or kept by the user. A refresh leaves user-owned rows untouched and never adopts them for
another source id. For untouched rows, a single stored row with the same normalized name, category,
and rarity adopts a changed source id instead of losing its collection state.

The C# enums remain the in-app vocabulary. A classification references the matching lookup rows, and
an unrecognized slot text leaves both slot references empty while the raw text stays in `Slot`. The
lookup keys are the enum names, so the stored vocabulary never changes when a label is localized.

`ItemCollections` carries the checkbox: checking an item inserts the row or updates its timestamp,
unchecking deletes it, and an uncollected item has no row. A refresh never writes this table or the
first-seen timestamp, so collection state survives a catalog update.

`GearModTargets.ModKey` and `GearModCopies.ModKey` hold the stable key of a definition in
`GearModCatalog`, capped at 64 characters. There is no foreign key, because the definitions are code
rather than rows; the database cannot validate the key, so `GearModService` is the boundary and throws
on an unknown key. Targets and copies whose key is no longer defined are ignored by the read and kept
in the database, so a catalog change does not lose data.

The database file lives in the current user's local application-data folder,
`%LOCALAPPDATA%\Division2ItemTracker\itemtracker.db`, and is ignored by git. `ConnectionStrings:ItemTracker`
overrides that location (a relative `Data Source` resolves against the content root), and when the
per-user folder is unavailable the app falls back to the content root. On the first start with no
per-user database, an existing `itemtracker.db` in the application folder is copied there with
SQLite's backup API, so collection state survives the move; the old file is left in place as a backup.
Deleting the per-user file resets collection state. `DatabaseInitializer` baselines a database created
before migrations existed, then applies the versioned EF Core migrations in `Data/Migrations/`. The
normalization migration that introduced the GUID schema copies every stored value with explicit SQL
and its `Down` deliberately fails: going back to an older application version means restoring a
pre-upgrade backup, not downgrading in place. A schema change is a new migration, not a deleted
database.

## Pages

| Route | Component | Role |
|-------|-----------|------|
| `/` | `Pages/Home.razor` | Collected/total per rarity and category, plus Other when it has items; hovering or focusing a card reveals its per-slot/type breakdown; a **Gear mods** card shows complete mods and average power; last sync, links to the checklist and to the mods page. |
| `/items` | `Pages/Items.razor` | The checklist: search across name, talent, brand, slot, and drop location; rarity, category, and cascading slot/type filters; hide-collected and hidden acquisition-source filters; pending-removal confirmation with **Deactivate** / **Keep**; **Add item** and a per-row edit button opening `ItemEditor.razor`; grouped rows ordered by category and canonical slot/type. Each row is a responsive column layout (checkbox, rarity, name, type, brand or variant, talent, drop location, ProtoTrack link, edit button): one line with a column header above 1100px, two lines with the header below that, and stacked fields with inline labels below 700px. Long values truncate with an ellipsis and keep the full text in a tooltip. Also shows sync status and the refresh button. |
| `/mods` | `Pages/GearMods.razor` | The gear-mod tracker: one section per group with collapsible headings, a compact header line per mod (wanted count at the right, collected/wanted counts, power percentage, complete marker), and up to three side-by-side copy editors, each with a slider and an editable value box, plus add and remove actions. Mods collapse too, and a **Sort copies by roll** button shows every mod's copies highest first. Every edit saves immediately. |
| `/settings` | `Pages/Settings.razor` | Application information (version with the update status, catalog item count, last successful sync, and source address) and the per-browser preferences, including the **Light**, **Dark**, and **Follow system** theme choice, the language selector, and a **Manage acquisition sources** button opening the three-list popup. |
| `/error` | `Pages/Error.razor` | Exception handler target: writes a crash report and offers a pre-filled GitHub issue link. |
| `/not-found` | `Pages/NotFound.razor` | Router fallback. |

Each row links to its ProtoTrack detail page.

Checklist rows are colour-coded by rarity: a 3px left edge and a filled badge carry the
`--app-rarity-exotic` token (`#FF6337`) for Exotic and `--app-rarity-named` (`#FFAF10`) for Named,
both with `--app-rarity-badge-text` on the fill. The rarity is still spelled out in the row, so
colour is never the only cue, and a collected row keeps its green name, check mark, and rarity
accent. The tokens live in `wwwroot/css/app.css`, and the rarity class on a row only sets the accent
and the badge — it does not touch the column layout.

**Hide collected** yields to a specific search. When the search holds at least four trimmed
characters and the current filters match nothing with the filter on but at least one item with it off,
the checklist unchecks the filter and shows the matches. When the search drops below four characters,
including when it is cleared, the checklist checks the filter again. It restores only its own
automatic change, so a filter the user unchecked stays off. The checkbox choice is remembered per
browser and restored on the next visit; the automatic search reveal changes only the current page
and never the remembered choice.

Hovering over or focusing a checklist row reveals a stats panel with the stored attributes, one
entry each, plus the talent name and description while the layout is wider than 700px. Below that
breakpoint the talent field opens its own panel on hover or focus and the stats panel hides for as
long as the talent field is active, so the two panels never appear together. The panels are
absolutely positioned, so the row height does not change. A panel that does not fit below its row
opens above it instead, so a row near the bottom of the window or the page never hides its detail or
grows the page; `wwwroot/js/item-hover.js` makes that measurement and `Pages/Items.razor` registers
it. An item without stored attributes says so and links to a Fandom wiki search for its name in a new
tab. That link is the whole fallback: the app does not fetch, parse, or store anything from the wiki.

## Settings and preferences

`/settings` shows application information - the running version, the catalog item count, the last
successful sync, and the source address - and the preferences that apply to the browser. The sync
fields come from the same `ItemCatalogService` the dashboard and checklist use, so the page cannot
disagree with them.

Next to the version, the page shows the update status. It comes from one cached check per process
against the configured GitHub repository's latest release: up to date, or the newer version with a
link to the release. The check starts after the page renders, never blocks it, and an offline or
unreadable answer simply shows nothing. The app never downloads or installs an update; a new release
is fetched from GitHub by hand.

Preferences are per browser and travel in cookies whose names start with `d2it.`. The server reads
them during the initial render and hands them to the interactive circuit through
`PersistentComponentState`; a change is written through `wwwroot/js/preferences.js`, because the
circuit cannot append response cookies once the response has started. A stored preference applies
to every page in that browser, and a missing or unreadable cookie falls back to the preference's
default. Preferences never touch catalog, collection, or gear-mod data. Besides the theme and
language, the checklist's **Hide collected** choice and the mods page's collapsed groups and mods are
remembered this way, in `d2it.items.hideCollected`, `d2it.mods.collapsedGroups`, and
`d2it.mods.collapsedMods`. The hidden acquisition sources are stored in
`d2it.hiddenAcquisitionSources`, and the always-available sources in
`d2it.availableAcquisitionSources`.

### Appearance

The theme is one preference with three values: **Light**, **Dark**, and **Follow system**. The
settings page offers them as a select; a change applies immediately and is stored in the `d2it.theme`
cookie. When no choice is stored, or the stored value is unknown, the app follows the operating
system's color-scheme preference.

A stored light or dark choice is rendered onto the `<html>` element during the server render, so the
first frame already has the right theme. For **Follow system**, an inline script in `App.razor` sets
the theme before the stylesheets paint, and `wwwroot/js/preferences.js` keeps it in step while the
operating system preference changes. Switching updates `data-bs-theme` on the document element,
which drives Bootstrap's palette, and never reloads the page.

Every color is a semantic token defined in `wwwroot/css/app.css`. The tokens that Bootstrap already
exposes map to its variables (`--bs-body-bg`, `--bs-border-color`, `--bs-tertiary-bg`, and so on), so
both palettes follow `data-bs-theme`; only colors Bootstrap does not cover - surfaces, muted text,
the sidebar, the rarity accents, and the collected state - are defined explicitly for each palette.
Bootstrap keeps its light-theme colors for outline buttons and the range track in dark mode, so those
are re-mapped to tokens as well: outline labels stay above the contrast floor and the gear-mod slider
track stays visible on the dark cards.
Component styles use `var(--app-*)` tokens and contain no literal colors, so a new page inherits both
themes without its own switch.

### Language

Every user-facing chrome string comes from an English resource file and is resolved through
`IStringLocalizer<T>`. Page text lives under `Resources/Pages/` (`Home.resx`, `Items.resx`, and so
on), shell text in `Resources/SharedResource.resx`, and display-only domain labels in
`Resources/Display.resx`. The vocabularies in `Models/` stay invariant: parsing, storage, gear-slot
keys, weapon types, and gear-mod keys keep their existing spellings, and only the label the user
sees changes. Dates and numbers that are displayed follow the active culture, while values that are
parsed or stored stay invariant.

The settings page lists the cultures declared in `SupportedCulture`, which is English only today.
The choice is stored in the `d2it.culture` cookie in the format
`CookieRequestCultureProvider` reads, and `Program.cs` registers `AddLocalization` with
`ResourcesPath = "Resources"` and `UseRequestLocalization` with that cookie as its provider. The
active UI culture sets the document's `lang` attribute and applies to the interactive circuit.
Changing the language forces a full reload, so the static render and the circuit agree. An unknown,
unsupported, or unreadable cookie falls back to English. Adding a translation is one
`SupportedCulture` entry plus a resource file for that culture; no component changes are needed.

### Hidden acquisition sources

The acquisition text on an item is a `" · "`-joined list of distinct source titles from ProtoTrack.
The settings page has a **Manage acquisition sources** button opening a popup with three listboxes:
**Always available** for sources excluded from the candidate list, **Possible hidden** for the
remaining catalog titles, and **Hidden** for sources filtered out of the checklist. The popup uses a
wide modal with wide, horizontally scrollable listboxes and full-title tooltips so long source names
stay readable. Moving a title removes it from the list it left; changes are staged until **Save**. Both sets are stored per browser
in `d2it.hiddenAcquisitionSources` and `d2it.availableAcquisitionSources`, with hidden taking
precedence if a title appears in both. Titles absent from the current catalog are kept so a returning
source restores its state without cluttering the lists. The checklist hides an item only when it has
source titles and every one of them is hidden, so an item obtainable from a visible source stays
listed, and an item with no acquisition text stays visible.

### Editing and adding items

The **Add item** button and each row's edit button open `Pages/ItemEditor.razor`. The modal shows
classification fields only for the chosen category: Gear slot and Raw slot for Gear, Weapon type and
Raw slot for Weapons, and neither for Other. Choosing a canonical slot or type fills Raw slot with
its display label, which can still be overridden. Brand or variant is a select filtered by the
chosen category (Gear brands, Weapon variants, none for Other; changing category clears it).
Acquisition is chosen in a dedicated **Acquisition sources** modal opened from the editor by a
button showing the current selection count: it offers a multi-select of catalog sources and a
**New source** button that stages a name until **Save** (so **Cancel** creates no lookup row).
A **Has perfect variant** checkbox records
whether the talent has a perfect variant (seeded from a talent name starting with `Perfect ` on
insert, then user-controlled). There is no source URL
field: `ItemUrlBuilder` derives it from rarity, category, and the item name in the same shape
ProtoTrack uses (`https://prototrack.gg/exotic-gear.php#item=st-elmo-s-engine`), and
`ItemAuthoringService` stores it on add and edit.

## Configuration

`appsettings.json`:

| Key | Default | Meaning |
|-----|---------|---------|
| `ConnectionStrings:ItemTracker` | unset (per-user default) | SQLite connection string. An absolute `Data Source` is used as is; a relative one resolves against the content root. |
| `Urls` | `http://localhost:5034` | Listening address. HTTPS redirection and HSTS apply only when an address uses HTTPS. |
| `Launch:OpenBrowser` | `true` | Open the local address in the default browser once the server starts, outside Development and in an interactive session. |
| `Catalog:BaseAddress` | `https://prototrack.gg/` | Source origin. |
| `Catalog:RefreshIntervalHours` | `24` | Age at which startup refreshes the catalog. |
| `Catalog:Sources` | the three wiki pages | Pages to read. Empty falls back to the built-in list. |
| `Updates:Repository` | `SjoerdvanhetSchip/Division-2-Item-Tracker` | GitHub repository checked for the latest release and used for crash report links. |
| `Updates:Enabled` | `true` | Whether the update check runs. Disabled makes no request. |
| `Updates:ApiBaseAddress` | `https://api.github.com/` | GitHub API origin. |

The listening addresses come from `Urls`; the launch profile can override them during development
(`dotnet run` uses `http://localhost:5034` or `https://localhost:7047;http://localhost:5034`). A
published app listens on `http://localhost:5034` by default, and once the server is ready it opens
that address in the default browser unless `Launch:OpenBrowser` is false, the environment is
Development, or the session is not interactive. A port that cannot be bound fails startup loudly.

## Source and runtime constraints

- **The app is server-hosted because the source has no CORS headers.** prototrack.gg does not send
  `Access-Control-Allow-Origin`, so a browser-only Blazor WebAssembly app cannot read it. Running
  the fetch on the server also keeps the source data out of the client bundle.
- **The source depends on ProtoTrack's page and atlas shape.** Each page must carry a
  `#wa-app[data-catalog]` link, and that JSON atlas must list items. The site is a third-party
  community tool and can change without notice. A missing link, an unreadable atlas, or an atlas
  with no recognizable items fails the refresh loudly with the page URL instead of storing an empty
  catalog.
- **Be polite to the source.** A refresh downloads roughly 1 MB. The daily interval and the 5-minute
  failure backoff keep automatic traffic low; the manual button is the escape hatch.
- **The database is local and single-user.** There is no authentication; anyone who can reach the
  app can change checkboxes.
- **Crash reports cover startup, request, and unhandled process failures, not individual circuits.**
  Startup and shutdown failures write a report and print its path to the console; request failures
  are reported on `/error`; `AppDomain.CurrentDomain.UnhandledException` and
  `TaskScheduler.UnobservedTaskException` capture unhandled failures with the `Unhandled` context.
  A failed interactive Blazor circuit is handled by the framework before it reaches those events,
  so it still shows the standard `blazor-error-ui` banner in `App.razor` without a crash report.

## Spec-driven changes (OpenSpec)

Non-trivial work starts as an OpenSpec change: a proposal, spec deltas, design, and tasks under
`openspec/changes/<change>/`. Review the plan, implement it, then archive it. Archiving moves the
change to `openspec/changes/archive/` and updates `openspec/specs/`.

- `openspec/specs/` is the current required behavior, one folder per capability. The baseline
  capabilities are `app-host`, `catalog-source`, `catalog-sync`, `checklist`, `collection`, and
  `dashboard`.
- `openspec/changes/` holds in-flight changes and `openspec/changes/archive/` the completed ones.
- `openspec/config.yaml` holds the project context and artifact rules for the workflow.
- `.opencode/` holds the generated OpenSpec skills and commands. It is generated output: refresh it
  with `openspec update` instead of editing it by hand.
- The CLI is the standalone Windows binary on `PATH`. `doc.md` still describes the system as a
  whole; the specs state the behavior a change must satisfy.

## File structure

| Path | Purpose |
|------|---------|
| `AGENTS.md` | Working rules for AI agents and humans. |
| `doc.md` | This file: what the project is, its shape, and the decisions. |
| `styleguide.md` | C# and Razor conventions for this project. |
| `README.md` | The public entry point: run, build, test, layout, planning. |
| `.gitignore` | Ignores build output, the SQLite files, and `.idea/`. |
| `openspec/` | OpenSpec project: `config.yaml`, `specs/`, `changes/`, and `changes/archive/`. |
| `.opencode/` | Generated OpenSpec skills and commands. |
| `opencode.json` | OpenCode config for this solution: loads the skills in `.opencode/skills` and the repository-level `../AGENTS.md`; inherits `../opencode.json`. |
| `Division 2 Item Tracker.slnx` | The solution (XML format). |
| `Division 2 Item Tracker/` | The web application. |
| `Division 2 Item Tracker/Program.cs` | Host bootstrap and service registration. |
| `Division 2 Item Tracker/app.ico` | The multi-resolution Windows icon embedded in the executable. |
| `.github/workflows/release.yml` | The tag-triggered release workflow: version check, build, tests, win-x64 package, GitHub release. |
| `Division 2 Item Tracker/Properties/PublishProfiles/win-x64.pubxml` | The self-contained, single-file Windows publish profile. |
| `Division 2 Item Tracker/App.razor`, `Routes.razor` | HTML document and router. |
| `Division 2 Item Tracker/SharedResource.cs` | Marker type for the shell text in `Resources/SharedResource.resx`. |
| `Division 2 Item Tracker/Pages/` | Routable components. |
| `Division 2 Item Tracker/Layout/` | Layout and navigation. |
| `Division 2 Item Tracker/Models/` | `Item`, `CatalogEntry`, enums and their vocabularies, sync state/result, and the gear-mod definitions, targets, copies, and state. |
| `Division 2 Item Tracker/Data/` | `ItemTrackerDbContext`, `DatabaseInitializer`, and EF Core migrations. |
| `Division 2 Item Tracker/Resources/` | English resource files: `SharedResource.resx`, `Display.resx`, and the per-page files under `Pages/`. |
| `Division 2 Item Tracker/Services/` | Sync, refresh runner, catalog reads/writes, the gear-mod service, localization support (`SupportedCulture`, `CulturePreference`, `DisplayText`), the per-browser preference store and theme applier (`Preferences`, `PreferenceCookies`, `ThemePreference`, `ThemeApplier`), the GitHub update check (`UpdateChecker`, `UpdateOptions`, `ApplicationVersion`), the crash reporting helpers (`CrashReporter`, `GitHubIssueLink`), and the hosting helpers (`ContentRootLocator`, `HostAddresses`, `BrowserLaunch`). |
| `Division 2 Item Tracker/Services/ProtoTrack/` | Options, atlas locator, HTTP source, JSON parser. |
| `Division 2 Item Tracker/wwwroot/` | Static assets: the theme tokens in `css/app.css`, Bootstrap, the application icon (`favicon.svg`, `favicon.png`, `apple-touch-icon.png`), and the scripts for hover placement and preference cookies. |
| `Division 2 Item Tracker/Tests/` | xUnit tests for the atlas locator, JSON parser, storage logic, the gear-mod catalog and service, preferences, and localization. |

The project name contains spaces, so the root namespace is `Division_2_Item_Tracker`. The assembly
keeps its default name, and `Properties/AssemblyInfo.cs` adds the `RootNamespace` assembly attribute
so `IStringLocalizer<T>` resolves the resources under that underscore namespace; without it the
localizer would look for names with spaces and miss the files. The test project sits inside the web
project folder, and the web project excludes `Tests/**` from its default items. The git repository
root is the solution folder, one level above the web project.

## Repository

The application is published on GitHub at
[SjoerdvanhetSchip/Division-2-Item-Tracker](https://github.com/SjoerdvanhetSchip/Division-2-Item-Tracker).

- **Repository root**: the solution folder — the one holding the `.slnx`, these docs, `openspec/`,
  `.opencode/`, and the `Division 2 Item Tracker/` web project. Everything in it is versioned and
  pushed, except build output, `*.db`, and `.idea/` (see `.gitignore`).
- **Remote**: `origin`, `git@github.com:SjoerdvanhetSchip/Division-2-Item-Tracker.git` (SSH).
- **Branch**: `main`.
- **Outside the repository**: only `../AGENTS.md` and `../opencode.json` — the multi-project rules for
  the folder above — sit outside. They are not tracked here.
- **Release pipeline**: pushing a `v*` tag runs the release workflow, which checks the tag against the csproj version, builds and tests, publishes the win-x64 package, and attaches the zip to the GitHub release. A branch push still builds and tests nothing, so run the commands locally.

Commits follow the repository-level Conventional Commits rules. Run git and `openspec` commands from
the repository root.

## Open questions

These are deliberate gaps, not accidents. Ask before settling one.

1. **Item detail** — the database stores talent, attributes, and acquisition text, but the UI only
   shows a one-line summary. Add a detail panel or item page?
2. **Collection history** — one timestamp per item is enough for a single user. Multiple agents or
   per-character tracking would need a separate table.
3. **Hosting** — the app is run locally. Publishing it for others needs a host and a decision about
   shared versus per-user collection state.
4. **Gear-mod catalog editing** — the 17 mods and their ranges are fixed in code. Adding, renaming,
   or retiring a mod is a code change; an editor or a real source would be a separate change.

## Design principles

- **One boundary for the source.** All ProtoTrack-specific code sits behind
  `ProtoTrackCatalogSource`, `AtlasLocator`, and `ProtoTrackItemParser`.
- **Components render; services gather.** Pages contain no HTTP, parsing, or EF Core queries.
- **Collection state survives refreshes.** A refresh updates catalog columns only, and a changed
  source id adopts the matching stored row.
- **Gear mods are code, not a source.** The definitions live in `GearModCatalog` and only the
  user's targets and copies are stored, so the mod tracker adds no second sync path.
- **User-facing text is data.** Chrome strings come from resource files, and stored vocabulary keeps
  its invariant spelling; only its display label follows the active culture.
- **The wiki is a link, not a source.** The stats fallback sends the browser to a Fandom search
  page; the app never fetches or scrapes it. Only ProtoTrack is a runtime source.
- **Failure is loud.** An unreachable source or an empty page produces a visible error, never a
  silently empty checklist.
- **Testable without the browser.** Parser and storage logic are plain classes covered by xUnit.

## Verification

- `dotnet build "Division 2 Item Tracker.slnx"` succeeds with .NET SDK 10.0.404, 0 warnings.
- `dotnet test "Division 2 Item Tracker.slnx"` runs 401 tests covering the atlas locator, JSON
  parser classification, the page guard, sync upsert/deactivation/classification and source-id
  adoption, the checklist filters (including the search-triggered reveal of collected items) and
  group ordering, the hover-detail attribute splitting and wiki URL encoding, the dashboard summary
  and breakdown, collection timestamps and the collection row, the lookup identity, the migration
  baseline, the populated upgrade with its preserved values and failing rollback, the gear-mod
  catalog, unit parse/suffix helpers, completion rule, service writes, and dashboard card, the
  preference cookie and store behavior (defaults, the request-to-circuit transfer, and saved
  values), the view preference key sets, the theme choice parsing and system resolution, the
  supported-culture fallback, resource resolution, the culture cookie format, culture-aware date and
  number formatting, the database location, legacy adoption, content-root choice, address handling,
  browser-launch decision, the GitHub update check (release comparison, caching, and quiet
  failure), and the crash report (content, unique files, fallback folder, and issue-link encoding).
- `openspec validate --all` from the git repository root validates the baseline specs and any
  in-flight changes.
- Manual check: `dotnet run --project "Division 2 Item Tracker"` and open the printed URL (launch
  settings use `http://localhost:5034` and `https://localhost:7047`). The first start creates
  `itemtracker.db`, reads 264 items, and the checklist shows 13 groups; `/mods` shows 17 mods in three
  groups, and edits there survive a restart.
