# Design

## Context

See `proposal.md` — Why. Items are mirrored from ProtoTrack and stored as catalog rows with a
`CollectedUtc` checkbox. Gear mods are different in two ways:

- ProtoTrack has no mod catalog page, so there is nothing to fetch, parse, or sync.
- A mod is collected more than once, and each copy has a roll. A single timestamp on a single row
  cannot express a wanted count of 1-3 or the roll of each copy.
- The final mod list and its min/max values are pending from the user's Google Docs **mods** tab.
  The table in this design is provisional and must be replaced before implementation.

The existing app has a single SQLite database upgraded by EF Core migrations. `DatabaseInitializer`
baselines a database created before migrations existed; that path only looks at `Items` and
`SyncStates`, so new tables are added by the migration alone. `TimeProvider` is the only clock used by
services, and tests use `SqliteTestDatabase` and `TestTimeProvider`.

## Goals / Non-Goals

**Goals:**

- A fixed mod catalog in code that needs no source access or startup sync.
- Persisted wanted counts and up to three collected rolls per mod.
- A `/mods` page that makes the wanted count and every roll editable, with immediate saves.
- A home card and a navigation entry, so the feature is discoverable.
- A schema change that preserves every item and collection timestamp.

**Non-Goals:**

- Fetching mods from ProtoTrack or the Fandom wiki.
- Letting the user add, rename, or delete mod definitions in the UI. The list is a code change.
- Per-character, per-agent, or per-build mod loadouts.
- Attributes beyond a single roll value per copy.
- Changing the item checklist, its filters, or its hover panels.

## Decisions

### The catalog is code, not a stored table

Define the mods in a static `GearModCatalog` and read them directly. Only the user's targets and
copies live in SQLite. This avoids a second sync path, avoids deleting or deactivating catalog rows,
and keeps the fixed list reviewable in one file. `GearModTarget` and `GearModCopy` reference the mod
by its stable string key instead of a foreign key; a definition removed from code is ignored by the
read, so its stored targets and copies survive but stay hidden.

Alternative considered: store the definitions in a `GearMods` table seeded with `HasData` and
upserted at startup. It adds a table, a seeder, and migration churn for values that never change at
runtime, without giving the user an edit UI. Rejected.

### Data model

```text
GearModGroup        Offensive, Defensive, Utility
GearModDefinition   Key, Name, Group, Unit, Minimum, Maximum
GearModTarget       ModKey (PK), WantedCount (1-3)
GearModCopy         Id (PK), ModKey, Value, CollectedUtc
```

`GearModDefinition` is an immutable record; `GearModCatalog.All` is the ordered catalog and
`GearModCatalog.Find(key)` is the lookup used to validate stored keys. `GearModGroupVocabulary`
provides the canonical group order and labels, following the existing slot and type vocabularies.

`GearModTarget` keeps the wanted count as an `int`; a missing row means 1. `GearModCopy.Value` is a
`double` percentage stored as SQLite `REAL`; the service clamps it to the definition's range and
rounds it to one decimal before saving. `CollectedUtc` is set from `TimeProvider` when the copy is
added. `ModKey` is capped at 64 characters and indexed on the copy table.

No foreign key is declared because the definitions are not rows. The cost is that the database cannot
enforce a valid key; the service is the boundary and throws on an unknown key.

### Completion combines the wanted count and power

A mod can hold up to three copies regardless of its wanted count, because the wanted count may be
lowered after copies are collected. Completing the count alone is not enough: the copies must also
reach the top of the mod's roll range.

For a copy, power is its roll divided by the mod's maximum, so a minimum roll still earns partial
credit (for example, 1.5% out of 6.0% is 25% power). For a mod:

```text
power(copy)   = clamp(copy.Value / definition.Maximum, 0, 1)
selected      = the WantedCount highest-power copies, missing slots count as 0
completion    = sum(power(selected)) / WantedCount
percentage    = round(100 * completion)
complete      = Copies.Count >= WantedCount
                and every selected copy is at definition.Maximum
```

Using the best copies means an extra low roll cannot lower the percentage, and extra copies cannot
push it above 100%. A mod is 100% only when the wanted count is present and every selected copy is at
maximum. Lowering the wanted count never deletes a copy; the best remaining copy or copies then
count, and raising the target again brings the extras back into the calculation.

The overall mod counter is the average of the mods' `completion` fractions, rounded once to a whole
percentage. Its count is the number of mods whose `complete` flag is true. So the count can be short
of the percentage, and 100% is reached only when every mod has its wanted count at maximum power.

### Service boundary

`GearModService` owns the reads and writes:

- `GetModsAsync` reads the target and copy rows, joins them onto the code catalog in catalog order,
  and ignores keys that are no longer defined.
- `SetWantedCountAsync` validates 1-3 and upserts the target row.
- `AddCopyAsync` validates the key, rejects a fourth copy, clamps and rounds the roll, and stores the
  current UTC time.
- `SetCopyValueAsync` clamps and rounds against the copy's mod definition.
- `RemoveCopyAsync` deletes the row and is a no-op when the copy is already gone.

`GearModState` exposes the selected copies (the best `WantedCount` by value), the completion
fraction, the rounded percentage, and `IsComplete`. The page and the home card read those properties
instead of recalculating them.

An unknown mod key or copy id throws `InvalidOperationException` with the key or id, matching
`ItemCatalogService.SetCollectedAsync`. The service is registered scoped, next to
`ItemCatalogService`.

### Page behavior

`Pages/GearMods.razor` (`/mods`) renders one section per group in canonical order. Each mod row has:

- a **Want** select with 1, 2, and 3, saved on change;
- the collected count over the wanted count, the power-weighted percentage, and a **Complete** marker
  only at 100%;
- one slider per collected copy, from the mod's minimum to maximum with a 0.1 step, plus a value
  label and a **Remove** button;
- an **Add collected copy** button while the mod has fewer than three copies.

Sliders and selects save on change, matching the checklist's immediate-save behavior. A failed save
shows an error naming the mod and reloads the mods from the service, so the page shows the stored
state rather than the rejected edit. The page shows a loading state first. If the code catalog is
empty, it shows an empty message instead of blank content.

The slider is a native range input with `aria-label` naming the mod and copy, so keyboard and screen
reader users can adjust it without extra JavaScript. No hover JS is needed.

### Home and navigation

`DashboardSummary.BuildGearModCard` turns the mod states into an existing `SummaryCard` labeled
**Gear mods**: fully complete mods over total mods, the average power percentage, and no type
breakdown. `SummaryCard` gains a detail label so this card reads **average power** where the item
cards read **collected**. `Pages/Home.razor` appends that card to the item cards and adds an **Open
gear mods** link beside the checklist link. The nav menu gains a **Mods** entry.

### Seed catalog — pending the user's sheet

**Do not implement from this table.** It is a provisional starting point so the shape of the catalog
is visible: the group names and the feature are a useful start, but the mod list and its values are
not final. The authoritative list is the Google Docs **mods** tab the user shared, recorded in
`tasks.md` task 0.1. Before implementation, ask the user for every mod's name, group, minimum, and
maximum, and replace this table and the `GearModCatalog` rows with that data.

The provisional values are percentages. The maximum is the level-40 high-end attribute maximum and
the minimum is 25% of it, rounded to one decimal. Treat them as placeholders, not game data.

| Key | Mod | Group | Min | Max |
|-----|-----|-------|-----|-----|
| `critical-hit-chance` | Critical Hit Chance | Offensive | 1.5% | 6.0% |
| `critical-hit-damage` | Critical Hit Damage | Offensive | 3.0% | 12.0% |
| `headshot-damage` | Headshot Damage | Offensive | 2.5% | 10.0% |
| `weapon-handling` | Weapon Handling | Offensive | 2.0% | 8.0% |
| `damage-to-armor` | Damage to Armor | Offensive | 1.5% | 6.0% |
| `hazard-protection` | Hazard Protection | Defensive | 2.5% | 10.0% |
| `explosive-resistance` | Explosive Resistance | Defensive | 2.5% | 10.0% |
| `protection-from-elites` | Protection from Elites | Defensive | 1.0% | 4.0% |
| `skill-damage` | Skill Damage | Utility | 2.5% | 10.0% |
| `skill-haste` | Skill Haste | Utility | 3.0% | 12.0% |
| `repair-skills` | Repair Skills | Utility | 5.0% | 20.0% |
| `status-effects` | Status Effects | Utility | 2.5% | 10.0% |

Every final definition must have a one-decimal minimum and maximum on the slider's 0.1 grid, so a
stored roll can always be represented exactly by the range input.

### Migration

Add one migration, `AddGearModTracking`, that creates `GearModTargets` and `GearModCopies` with the
primary keys and the `ModKey` index. It does not touch `Items`, `SyncStates`, or the baseline logic.
A fresh database gets the tables from the migration chain; an existing database keeps every item and
collection timestamp.

## Risks / Trade-offs

- **The seed list is not available yet.** The user will provide it from the Google Docs **mods** tab.
  Task 0.1 blocks implementation until then. The table in this design must not be shipped as the
  final catalog.
- **Fixed list means code changes to add a mod.** That is the chosen trade-off. A future manual
  editor or a real source is a separate change.
- **`double` rolls.** Values are rounded to one decimal at the boundary and formatted to one decimal,
  so binary representation does not reach the UI. No query orders or compares the column.
- **Power is share of maximum, so a minimum roll still earns partial credit.** The count reaching the
  wanted number is not enough for 100%; every selected copy must be at the maximum. The page must show
  both the count and the percentage so the two signals cannot be mistaken for each other.
- **No database-level key validation.** Orphan targets and copies can exist after a catalog change.
  They are preserved and hidden, not deleted. A cleanup command is out of scope.
- **Immediate saves on a slider** can write several times while the user fine-tunes. Native range
  inputs fire `change` on release, not on every pixel, so the write volume stays low.
- **The mods page is another writable endpoint** on an unauthenticated local app, like the checklist.
  No new secrets or destructive operations are introduced.

## Migration Plan

1. Add the entities and context configuration.
2. Generate the migration with `dotnet ef migrations add AddGearModTracking` from the web project.
3. Verify a fresh database and a copy of an existing database: the new tables exist, old items keep
   their `CollectedUtc`, and a target/copy round-trips after a restart.
4. No backfill is needed; existing databases simply have no mod state and default to a wanted count
   of 1 with zero copies.
