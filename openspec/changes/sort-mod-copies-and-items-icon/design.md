# Design

## Context

See `proposal.md` for motivation and `specs/gear-mods/spec.md` for the behavior.

`GearModState` already exposes `Copies` ordered by id and `SelectedCopies` ordered by power for the
completion calculation. The page renders `mod.Copies` directly, keyed per copy so an editor survives a
reload of the state. The navigation icons are single-background-image classes in
`NavMenu.razor.css`; the Items link already has the `bi-check2-square-nav-menu` span, but no rule
defines it.

## Goals / Non-Goals

**Goals:**

- Order every mod's copy editors by roll while keeping all stored data and calculations untouched.
- Keep the ordering independent of collapse state and reset it on reload.
- Restore the Items icon using the same CSS pattern as the other two entries.

**Non-Goals:**

- Persisting the sort preference or changing the schema.
- Sorting mods within a group or groups within the page.
- Changing the stored order, the completion calculation, or the gear-mod service.

## Decisions

- **Order in the read model.** Add `GearModState.CopiesHighestFirst`, ordered by value descending and
  then id, and leave `Copies` in stored order. This keeps the rule testable in plain xUnit, lets the
  page choose a list without LINQ, and avoids touching the service or the database.
  *Alternative rejected:* sorting in the page hides the rule from tests; sorting in the service would
  change the stored read order for every consumer.
- **One page-level button, session-only.** A button sets a `bool` in the page that starts off, so a
  click sorts every mod and a reload starts unsorted. There is no off state: the request is a sort
  action, not a view toggle, and pressing it again is a no-op. No storage is involved.
  *Alternative rejected:* a pressed toggle implies an off state the user did not ask for; a stored
  preference needs a migration.
- **Render the chosen list through a local variable.** Inside the mod loop the page picks
  `CopiesHighestFirst` or `Copies`, then keeps the existing keyed editor markup. Keys stay based on
  copy id, so Blazor moves the editors instead of rebuilding them.
- **Re-apply the order after a save for free.** Every save already reloads the state through
  `ReloadAsync`; because the page renders the ordered list, an edited copy lands in its new place
  without extra code.
- **Define the missing Items icon rule.** Add `.bi-check2-square-nav-menu` with the Bootstrap
  `check2-square` SVG as a `data:` URI, copying the encoding style of the existing rules. The markup
  stays as it is.
  *Alternative rejected:* dropping the span loses the icon; an inline SVG diverges from the established
  pattern.
- **Test the ordering at the state level.** Assert descending rolls and that equal rolls keep their id
  order, mirroring the existing `GearModStateTests` style.

## Risks / Trade-offs

- **Reordering keyed editors could disturb focus or a half-typed value.** A save only happens on
  change or blur and the reload already replaces the editors, so the risk is bounded; keys include the
  copy id, value, and revision, so the list moves rather than resets.
- **Accessible labels follow the visible position ("copy 1").** With sorting on, "copy 1" is the
  leftmost editor rather than the first collected copy. The label describes the visible slot, which is
  what a screen-reader user is operating.
- **The icon is a hand-encoded data URI.** A malformed URI renders nothing; keep the encoding identical
  to the neighbouring rules and check the computed background in the browser.

## Migration Plan

None. No schema, stored state, or service contract changes.
