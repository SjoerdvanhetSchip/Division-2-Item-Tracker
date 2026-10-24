# Design

## Context

See `proposal.md` for the motivation and `specs/` for the required behavior. The current state that
shapes the approach:

- `Item.Slot` is free text read from the card's `reference-slot` line. The local catalog contains 13
  values: six gear slots and seven weapon types.
- `ItemCategory` already distinguishes Gear from Weapon. The checklist filters inline with no slot
  or type control.
- The schema is created with `Database.EnsureCreated()` and there are no migrations. The user's
  local `itemtracker.db` holds collection timestamps that must survive.
- `dotnet ef` is not installed and `Microsoft.EntityFrameworkCore.Design` is not in the local NuGet
  cache; the repository rules forbid fetching packages from the internet.

## Goals / Non-Goals

**Goals:**

- A two-level taxonomy: Category (Gear, Weapons, Other) over a specific gear slot or weapon type.
- A slot/type filter that follows the selected category and handles unknown values without losing
  the raw source text.
- A repeatable schema upgrade that keeps existing items and collection timestamps.
- Filter rules that are unit-testable without rendering Blazor components.

**Non-Goals:**

- A per-type breakdown on the home page; only the conditional Other card is added.
- An **Other** option inside the type list; Other exists only at the category level.
- Automatically switching the category when a specific type is selected.
- Component rendering tests; the extracted filter logic is tested instead.

## Decisions

### Two levels with separate enums

- `ItemCategory` (existing) becomes Gear, Weapon, Other. Adding a member needs no schema change
  because the column already stores the enum name.
- `GearSlot` is its own enum: Mask, Backpack, Chest, Gloves, Holster, Kneepads.
- `WeaponType` is its own enum: Pistol, SMG, Assault Rifle, LMG, Rifle, Shotgun, Marksman Rifle.
- `Models/GearSlotVocabulary.cs` and `Models/WeaponTypeVocabulary.cs` each own one ordered list of
  `(value, label)` entries and expose `All`, `TryParse`, and `Label`.
- `Item` and `CatalogEntry` gain nullable `GearSlot` and `WeaponType`. `Item.Slot` stays the raw
  source text.

Alternatives considered:

- **A flat 13-value `ItemSlot` enum.** It mixes the two levels, which is exactly the confusion this
  change removes, and it cannot express that a value belongs under Gear or Weapons.
- **One enum plus a category lookup.** Same flat-list problem with extra mapping code.
- **Two nullable properties versus one shared type column.** Two properties let the compiler and
  the filter distinguish a gear slot from a weapon type, so a gear item cannot hold a weapon type.

### Nullable columns and the invariant

`GearSlot` and `WeaponType` are nullable TEXT columns stored through `HasConversion<string>()`, like
`Rarity` and `Category`. At most one is set, it matches the category, and an Other item has neither.
The parser enforces that invariant; the database does not, because adding a check constraint to an
existing SQLite table requires rebuilding it. Vocabulary, parser, and sync tests cover it.

### Classification at the parser boundary

- `ReadCategory` returns **Other** when neither the `SourceId` nor the detail labels identify a gear
  or weapon item. A card is skipped only when it lacks a name, a rarity, or a detail block.
- Type classification uses the item's own category vocabulary. A recognized text becomes the
  matching value and the raw text is normalized to the canonical label. A text from the other
  category, or an unknown text, leaves the type empty and keeps the text verbatim.
- `ProtoTrackCatalogSource` now calls a small `CatalogPageValidator` that rejects a page with zero
  entries **or** with only Other entries. Keeping unknown-category items must not let a
  category-detection regression silently fill the Other bucket.

Alternatives considered:

- **Keep skipping unknown-category items.** Other would never fill, defeating the requested
  safety bucket.
- **Accept an all-Other page.** A markup or id change could quietly classify the whole catalog as
  Other instead of failing loudly.

### Filter model

`Services/ItemTypeOption.cs` holds `(ItemCategory Category, string Label, GearSlot? GearSlot,
WeaponType? WeaponType)` and a stable `Key`. `Services/ItemFilters.cs` carries rarity, category,
the selected type option, hide-collected, and search.

`Services/ChecklistFilter.cs` exposes:

- `GetTypeOptions(items, category)` — scope to the selected category, then emit the gear slots that
  occur in canonical order followed by the weapon types that occur; Other yields no options.
- `NormalizeType(type, items, category)` — clear a selection that no longer occurs in the category.
- `Apply(items, filters)` — combine every filter with AND; search matches name, talent, brand or
  variant, and the raw slot text.

`Pages/Items.razor` binds the type select to the option's `Key` string because Blazor's `@bind`
does not round-trip an arbitrary record. The category select uses `@bind:after` to normalize the
type, and a reload normalizes it again. Under Other the type select is hidden because there are no
specific types.

Alternatives considered:

- **Two selects, one for gear slots and one for weapon types.** Selecting both yields an impossible
  AND and doubles the UI.
- **Switching the category automatically when a type is picked.** The type filter already narrows
  the rows; changing another filter behind the user's back is surprising.

### Conditional Other summary

`Pages/Home.razor` adds the Other summary only when at least one active item is in Other. The four
fixed cards keep their current zero-card behavior. Other is normally empty, so a permanent fifth
zero card would be noise.

### Migrations and baselining

`Program.cs` calls a new `Data/DatabaseInitializer` instead of `EnsureCreated`:

1. If the file has an `Items` table but no `__EFMigrationsHistory`, create the history table and
   record the first migration (`InitialCreate`) as applied.
2. Run `Database.MigrateAsync()`, which applies `AddItemSlotClassification` and any later
   migration.

The first migration represents the pre-change schema. `AddItemSlotClassification` adds nullable
`GearSlot` and `WeaponType` TEXT columns, backfills them from `Slot` and `Category` with a
case-insensitive `CASE` that writes the enum member names (`SubmachineGun`, `LightMachineGun`, and
so on), and replaces the `(IsActive, Category, Slot)` index with
`(IsActive, Category, GearSlot, WeaponType)`. The raw slot text is left unchanged.

Alternatives considered:

- **Delete the database.** Loses collection timestamps, which the persistence spec forbids.
- **An ad-hoc `ALTER TABLE` check.** Not repeatable and does not resolve the schema-evolution open
  question in `doc.md`.

The migration files are checked in. When `dotnet ef` and the Design package are available, generate
`InitialCreate` before changing the model and `AddItemSlotClassification` afterwards. In the current
offline environment, author the same migration classes and model snapshot by hand; `MigrateAsync()`
only needs the migration classes, while the snapshot keeps future `dotnet ef` runs aligned. Either
path is verified against a copy of the existing database.

### Tests use migrations

`SqliteTestDatabase` switches from `EnsureCreated` to `Migrate` so the test schema is the shipped
schema. Persistence tests build the pre-migration table shape with SQL, insert gear, weapon, and
unknown-type items, run the initializer, and assert the items, their timestamps, and their
backfilled classifications.

## Risks / Trade-offs

- **Invalid column combinations** → The parser sets at most one type and only within the category;
  vocabulary, parser, and sync tests assert it. A database constraint is deferred because SQLite
  would need a table rebuild.
- **All-Other page rejection** → A legitimate wholesale category change fails the refresh with the
  page URL. That is the intended loud failure; the parser and vocabulary can be updated.
- **Unknown type is only reachable under "All types" and search** → The raw text is visible in the
  group header and matched by search, so it is not hidden.
- **Blank raw slot text** → The group label falls back to **Other** so a header never ends in a
  dangling separator; the item remains searchable.
- **Offline migration tooling** → Check in hand-authored migrations and the snapshot, and verify
  them by starting the app against a copy of `itemtracker.db`.
- **Baseline false positive** → Only baseline when `Items` exists and `__EFMigrationsHistory` does
  not; otherwise let `Migrate` decide. A mismatch fails startup instead of silently continuing.
- **Enum member names in the database** → Less readable than labels in raw SQL; accepted for
  consistency with the existing enum columns.

## Migration Plan

1. Back up `Division 2 Item Tracker/itemtracker.db`.
2. Start the new build once; the initializer baselines and applies the type migration.
3. Verify the checklist shows the same item count, checked items are still checked, and gear and
   weapon items have their specific slot or type.
4. Rollback: restore the backup and the previous build. The previous build ignores the extra
   columns if they have already been added.

## Open Questions

None.
