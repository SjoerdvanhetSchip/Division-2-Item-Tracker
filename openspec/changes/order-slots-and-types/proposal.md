# Proposal

## Why

The checklist does not present slots and weapon types in one consistent order. The slot/type filter
still lists weapon types in their legacy enum order (Pistol, SMG, Assault Rifle, LMG, Rifle, Shotgun,
Marksman Rifle), and the group headings sort alphabetically, so `Gear · Backpack` appears before
`Gear · Mask`, and gear and weapon groups interleave by name. When no category is selected, the
filter also jumps from gear slots straight into weapon types without a boundary, which makes the two
levels hard to read. The order should match how players think about the slots, everywhere they are
listed.

## What Changes

- Define one canonical taxonomy order:
  - Categories: **Gear**, **Weapons**, **Other**.
  - Gear slots (unchanged): Mask, Backpack, Chest, Gloves, Holster, Kneepads.
  - Weapon types: **LMG, Assault Rifle, SMG, Shotgun, Marksman Rifle, Rifle, Pistol**.
- In the slot/type filter, when it offers both categories, present the gear slots and the weapon
  types as two labelled groups — **Gear** first, **Weapons** second — instead of one flat list. A
  single selected category shows only its own group.
- Order the checklist group headings by that taxonomy: Gear groups first in gear-slot order, then
  Weapons groups in weapon-type order, then Other. Within a category, a group with an unrecognized
  slot text follows the recognized types and is ordered by its raw text. Item rows inside a group
  keep their existing rarity-then-name order.
- Update the taxonomy documentation to the new weapon order and describe the ordering rule.
- No storage change: weapon types are stored by name, so the new order needs no migration.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `checklist`: the slot/type options gain labelled Gear and Weapons groups and the canonical weapon
  order; the group headings are ordered by category and canonical slot/type instead of
  alphabetically.

## Impact

- `Models/WeaponTypeVocabulary.cs`: reorder the entries to the canonical weapon order.
- `Models/WeaponType.cs`: align the enum declaration order with the vocabulary, without changing
  member names; storage uses enum names, so there is no migration.
- `Services/`: the type options keep their canonical grouping, and the grouping/sorting rule moves
  somewhere testable instead of living in the component.
- `Pages/Items.razor`: render the type filter as labelled groups and order the group headings by the
  taxonomy, keeping the existing search, rarity, category, hide-collected, and progress behavior.
- `Tests/`: update the vocabulary and filter expectations and add ordering coverage for mixed
  categories, known and unknown types, and Other.
- `doc.md`: the weapon order and the ordering rule.
