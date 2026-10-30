# Design

## Context

See `proposal.md` — Why. Items are mirrored from ProtoTrack and stored as catalog rows with a
`CollectedUtc` checkbox. Gear mods are different in two ways:

- ProtoTrack has no mod catalog page, so there is nothing to fetch, parse, or sync.
- A mod is collected more than once, and each copy has a roll. A single timestamp on a single row
  cannot express a wanted count of 1-3 or the roll of each copy.
- The mod list and its ranges come from the user's Google Docs **mods** tab and are recorded in the
  catalog table below.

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
GearModUnit         Percent, Armor
GearModDefinition   Key, Name, Group, Unit, Minimum, Maximum
GearModTarget       ModKey (PK), WantedCount (1-3)
GearModCopy         Id (PK), ModKey, Value, CollectedUtc
```

`GearModDefinition` is an immutable record; `GearModCatalog.All` is the ordered catalog and
`GearModCatalog.Find(key)` is the lookup used to validate stored keys. `GearModGroupVocabulary`
provides the canonical group order and labels, following the existing slot and type vocabularies.
`GearModUnitVocabulary` supplies the step and the number of decimals per unit: percent mods step by
0.1 and show one decimal, armor mods step by 1 and show none.

`GearModTarget` keeps the wanted count as an `int`; a missing row means 1. `GearModCopy.Value` is a
`double` stored as SQLite `REAL`; the service clamps it to the definition's range and rounds it to
the definition's precision before saving. `CollectedUtc` is set from `TimeProvider` when the copy is
added. `ModKey` is capped at 64 characters and indexed on the copy table.

No foreign key is declared because the definitions are not rows. The cost is that the database cannot
enforce a valid key; the service is the boundary and throws on an unknown key.

### Completion combines the wanted count and power

A mod can hold up to three copies regardless of its wanted count, because the wanted count may be
lowered after copies are collected. Completing the count alone is not enough: the copies must also
reach the top of the mod's roll range.

For a copy, power is its roll divided by the mod's maximum, so a minimum roll still earns partial
credit (for example, 0.5% out of 6.0% is 8% power, and 1,500 armor out of 19,000 is 8% power). For a
mod:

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
- `AddCopyAsync` validates the key, rejects a fourth copy, clamps and rounds the roll to the
  definition's precision, and stores the current UTC time.
- `SetCopyValueAsync` clamps and rounds against the copy's mod definition and unit.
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
- one slider per collected copy, from the mod's minimum to maximum with the unit's step, plus a value
  label at the unit's precision and a **Remove** button;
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

### Catalog

The final catalog comes from the user's Google Docs **mods** tab. It holds 17 mods: 3 Offensive,
11 Defensive, and 3 Utility. The three numbered roll columns in that tab are the user's current
copies, not definition data, so they are not seeded into the database; the user enters them on
`/mods`.

| Key | Mod | Group | Unit | Min | Max |
|-----|-----|-------|------|-----|-----|
| `critical-hit-chance` | Critical Hit Chance | Offensive | Percent | 0.5 | 6.0 |
| `critical-hit-damage` | Critical Hit Damage | Offensive | Percent | 1.5 | 12.0 |
| `headshot-damage` | Headshot Damage | Offensive | Percent | 1.5 | 10.0 |
| `armor-on-kill` | Armor On Kill | Defensive | Armor | 1500 | 19000 |
| `bleed-resistance` | Bleed Resistance | Defensive | Percent | 1.0 | 10.0 |
| `blind-deaf-resistance` | Blind/Deaf Resistance | Defensive | Percent | 1.0 | 10.0 |
| `burn-resistance` | Burn Resistance | Defensive | Percent | 1.0 | 10.0 |
| `disorient-resistance` | Disorient Resistance | Defensive | Percent | 1.0 | 10.0 |
| `disrupt-resistance` | Disrupt Resistance | Defensive | Percent | 1.0 | 10.0 |
| `ensnare-resistance` | Ensnare Resistance | Defensive | Percent | 1.0 | 10.0 |
| `incoming-repairs` | Incoming Repairs | Defensive | Percent | 1.0 | 20.0 |
| `protection-from-elites` | Protection from Elites | Defensive | Percent | 1.0 | 13.0 |
| `pulse-resistance` | Pulse Resistance | Defensive | Percent | 1.0 | 10.0 |
| `shock-resistance` | Shock Resistance | Defensive | Percent | 1.0 | 10.0 |
| `repair-skills` | Repair Skills | Utility | Percent | 2.0 | 20.0 |
| `skill-duration` | Skill Duration | Utility | Percent | 1.0 | 10.0 |
| `skill-haste` | Skill Haste | Utility | Percent | 1.0 | 12.0 |

Percent definitions keep both bounds on the 0.1 grid and show one decimal. Armor On Kill uses whole
armor points and shows no decimal. Each bound therefore sits exactly on its unit's slider step, and
a stored roll is always represented exactly by the range input.

### Migration

Add one migration, `AddGearModTracking`, that creates `GearModTargets` and `GearModCopies` with the
primary keys and the `ModKey` index. It does not touch `Items`, `SyncStates`, or the baseline logic.
A fresh database gets the tables from the migration chain; an existing database keeps every item and
collection timestamp.

## Risks / Trade-offs

- **One mod is not a percentage.** Armor On Kill rolls 1,500-19,000 armor, so the page must not
  append `%` to it or round it to a tenth. The unit, step, and format stay together in
  `GearModUnitVocabulary`.
- **Fixed list means code changes to add a mod.** That is the chosen trade-off. A future manual
  editor or a real source is a separate change.
- **`double` rolls.** Values are rounded to the definition's precision at the boundary and formatted
  the same way, so binary representation does not reach the UI. No query orders or compares the
  column.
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
