# Design

## Context

See `proposal.md` — Why. The checklist already filters live from `ItemFilters` through
`ChecklistFilter.Apply`, which applies hide-collected before the trimmed search term. The search box
uses `@bind="_search" @bind:event="oninput"` and the toggle binds `_hideCollected` directly. The
filter rules are in `Services/ChecklistFilter.cs` and covered by `Tests/ChecklistFilterTests.cs`, so
the decision belongs there rather than in `Items.razor`. The in-flight `color-code-rarities` change
also edits `Items.razor` and `Items.razor.css`, but not the filter markup or code block lines this
change needs.

## Goals / Non-Goals

**Goals:**

- A testable rule for when a long search should clear **Hide collected**.
- Clear the toggle only when doing so actually reveals at least one matching item.
- Restore the toggle when the search that caused the clear no longer qualifies.
- Never undo a filter change the user made themselves.

**Non-Goals:**

- Restoring the toggle while a search of four or more characters is still active, even if that
  search no longer needs the filter cleared.
- Re-enabling on any change other than search input, such as a category or rarity change.
- Persisting the toggle state, or adding a notice/banner about the automatic changes.

## Decisions

### A pure helper in `ChecklistFilter`

Add `ChecklistFilter.MinimumRevealSearchLength = 4`, `ChecklistFilter.IsSearchSpecific(string search)`
(trimmed length at or above the threshold), and
`ChecklistFilter.ShouldRevealCollected(IEnumerable<Item> items, ItemFilters filters)`. The latter
returns `false` unless all of these hold:

1. `filters.HideCollected` is enabled.
2. `IsSearchSpecific(filters.Search)` is true.
3. `Apply(items, filters)` is empty.
4. `Apply(items, filters with { HideCollected = false })` is not empty.

Condition 3 short-circuits the common case, so the second pass only runs on an empty result. Using
`Apply` for both passes means the rule automatically respects the rarity, category, and slot/type
filters without duplicating filter logic. Four characters are counted after trimming, matching how
the existing search trims before matching. Alternative considered: count only letters. Rejected
because item names contain digits and punctuation, and a length check is the simplest rule that
matches "4 or more letters" in practice.

### Handle the search input explicitly

Replace the search box's `@bind` with `value="@_search"` and `@oninput="OnSearchInput"`. The handler
assigns `_search` from the event and then runs both automatic rules: clear the toggle when
`ShouldRevealCollected` returns `true`, or restore it when the search is no longer specific and the
checklist was the one that cleared it. The rest of the screen re-renders from the same state, so the
checkbox and rows update together.

Alternative considered: keep `@bind` and add `@bind:after`. Rejected because it hides whether the
assignment happens before or after the binding, while an explicit handler makes the order obvious and
works regardless of the binding event.

The existing `FilteredItems` expression builds `ItemFilters` inline. Extract it to a `CurrentFilters`
property and use it from both `FilteredItems` and the handler, so the helper sees exactly the filters
the page renders.

### Remember whether the checklist cleared the toggle

Add a private `bool _hideCollectedClearedForSearch` to the page. `OnSearchInput` sets it when the
helper clears **Hide collected**, and restores the checkbox when the flag is set and
`IsSearchSpecific(_search)` becomes `false`. This provenance is view state tied to one page instance,
so it stays in the component; the threshold and the "would reveal something" rule stay in
`ChecklistFilter` and are unit-tested.

Without the flag, the page could not tell an automatic clear from a deliberate one. Restoring on
every short search would override a user who unchecked the box themselves, which the spec forbids.
An alternative was to always restore regardless of who cleared it; rejected as user-hostile.

### Handle the checkbox explicitly

Replace the checkbox's `@bind` with `checked="@_hideCollected"` and
`@onchange="OnHideCollectedChanged"`. The handler reads the new value and sets
`_hideCollectedClearedForSearch = false`. A manual change therefore ends the automatic behavior in
both directions: a manual uncheck is not restored later, and a manual re-check during a long search
does not get cleared again by a later search shortening. Only `OnSearchInput` and this handler write
`_hideCollected`, which keeps the flag in sync.

### Trigger only on search input

The runtime already renders every filter as an independent control, and changing one is an explicit
user action. Toggling the checkbox deliberately must not be undone by a rule that reacts to every
filter change, and a category/rarity change that finds nothing is legitimately a no-match state.
Therefore only the search input handler runs the automatic rules; the selects stay as they are.

### No notice

The changing checkbox and the visible rows are the feedback. A transient banner or an `aria-live`
announcement would explain the change but adds UI the request did not ask for; it can be added later
without changing the rule.

## Risks / Trade-offs

- **A filter flips while the user types** → it only happens at the fourth character and only when the
  alternative is an empty list, which is the situation the request targets; the checkbox makes the
  new state visible.
- **The restored filter hides everything again** → that is the user's preference returning once the
  specific search ends; the no-match message is the correct result.
- **The provenance flag drifts from the checkbox** → keep `_hideCollected` writes inside the two
  handlers and clear the flag on every manual change; a refresh or navigation recreates the page and
  the flag with it.
- **Two filter passes per keystroke** → the catalog is 260 items and the second pass is skipped unless
  the first is empty; this is negligible.
- **Existing behavior must not regress** → the helper returns `false` in every state the current
  checklist handles, so only the new empty-with-hide-collected case changes.

## Migration Plan

None. No schema, stored data, or configuration changes.
