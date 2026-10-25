# Design

## Context

See `proposal.md` — Why. The checklist already classifies every active item into a `GearSlot` or
`WeaponType` and keeps the raw slot text for unrecognized values. Today `ChecklistFilter` builds the
type options in vocabulary order, but `Pages/Items.razor` renders them as one flat select and orders
group headings with `OrderBy(group => group.Key, StringComparer.OrdinalIgnoreCase)`. The weapon
vocabulary still follows the enum declaration order, which is not the order the user wants.

## Goals / Non-Goals

**Goals:**

- One canonical order that both the type filter and the group headings use.
- Labelled Gear and Weapons groups in the type filter when both categories are offered.
- A testable ordering rule, so the Razor page only renders what the services decide.

**Non-Goals:**

- No schema or migration change; classifications and stored names stay as they are.
- No change to rarity order, search, hide-collected, or the item order inside a group.
- No change to the home page, which has no per-slot listing.

## Decisions

### Canonical order lives in the vocabularies

`WeaponTypeVocabulary` is reordered to LMG, Assault Rifle, SMG, Shotgun, Marksman Rifle, Rifle,
Pistol; the gear vocabulary keeps Mask, Backpack, Chest, Gloves, Holster, Kneepads. Both vocabularies
gain a `Rank` lookup over `All`, so callers do not hard-code indexes or switch expressions. The
`WeaponType` enum declaration order is aligned with the vocabulary for readability only; values are
persisted by name (`HasConversion<string>()`), so this changes no rows and needs no migration.

Alternative considered: a separate `TaxonomyOrder` list. Rejected because the vocabularies already
own labels and order, and a second list could drift.

### Grouping moves into a service

Add `Services/ChecklistGrouping.cs` with a `ChecklistGroup` record (`Label`, `Items`) and a
`Group(items)` method. It groups by classification when one exists and by raw slot text otherwise,
so items that share a classification cannot split into groups over casing differences. It orders:

1. category rank: Gear, Weapons, Other;
2. recognized type rank within the category;
3. unrecognized groups after the recognized ones, by raw text, case-insensitively;
4. label as a final tie-breaker for stability.

The label is `"<category label> · <canonical label or raw text>"`, with `"Other"` for empty raw
text, matching today's headings. Items inside a group keep the order they arrive in, which
`ItemCatalogService` already sorts by rarity and name.

Alternative considered: keeping the grouping in `Items.razor` and passing a custom comparer to
`OrderBy`. Rejected because it cannot be tested without rendering and the key logic would stay in the
component.

### Type options are rendered as two groups

`ChecklistFilter.GetTypeOptions` keeps returning gear options before weapon options, now in the new
weapon order. The page groups those options by `Category` for display: when both Gear and Weapons
options exist it renders one `<optgroup>` per category with the existing category labels; when only
one category is offered it renders plain options. The `optgroup` is presentation only — the bound
value stays the stable `ItemTypeOption.Key`.

Alternative considered: a flat list with disabled separator options. Rejected because `optgroup` is
the native, accessible way to label a group and does not add selectable values.

## Risks / Trade-offs

- **Tests assert the old order** → update the vocabulary and filter expectations in the same task as
  the order change, and add grouping tests for the mixed, unknown, and Other cases.
- **Unrecognized groups have no rank** → place them deterministically after recognized types in
  their category, ordered by raw text; this keeps a changed source spelling visible instead of
  merging it into a known group.
- **Enum reordering looks like a data change** → confirm the property conversion is by name and add
  no migration; the existing tests that read stored names cover the round trip.
- **`optgroup` styling differs across browsers** → it is native markup with no custom CSS, so it
  degrades to a labelled list; verify the rendered select in the running app.
