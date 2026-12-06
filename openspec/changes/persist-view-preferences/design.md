# Design

## Context

See `proposal.md` - Why. Relevant current behavior:

- Preferences are per-browser cookies under the `d2it.` prefix (`Preferences`, `PreferenceCookies`,
  `ThemePreference`, `CulturePreference`). The server reads them during the initial render and hands
  them to the circuit through `PersistentComponentState`; writes go through
  `wwwroot/js/preferences.js`.
- `Pages/Items.razor` keeps `_hideCollected` in memory. The search-reveal logic unchecks it for a
  long search and rechecks it when the search shortens, tracked by `_hideCollectedClearedForSearch`;
  a manual change clears that flag.
- `Pages/GearMods.razor` keeps `_collapsedGroups` and `_collapsedMods` as in-memory sets, and
  `ToggleCollapsed` flips one key. The gear-mods spec currently requires the state to reset on
  reload.

## Goals / Non-Goals

**Goals:**

- Restore both view choices on the next visit, per browser.
- Keep the search-reveal behavior unchanged, and keep the remembered **Hide collected** choice
  independent of it.
- Reuse the existing preference infrastructure; no database or schema change.
- Bound the cookie size by the fixed catalog (17 mods, 3 groups).

**Non-Goals:**

- Cross-browser or cross-device sync; preferences stay per browser.
- Persisting the mods page sort order, the items page filters, or the search text.
- A settings-page control for these; they are changed on the page they affect.
- Cleaning up stored keys for mods that no longer exist.

## Decisions

### Reuse the preference cookies

Cookies are already the preference mechanism, are available during the first server render (so the
page does not render expanded and then collapse), and need no schema migration. `localStorage`
would avoid sending the values with every request but is only available once the circuit starts, so
the first render would show the wrong state. The database would share the choice across browsers and
add tables for a view preference.

### Persist only manual Hide collected changes

The search reveal is a transient aid, not a preference. If it wrote the cookie, a user who searched
once and closed the page would return with **Hide collected** off. The component saves on the
checkbox change event (manual) and leaves the automatic uncheck/recheck in memory only. The existing
`_hideCollectedClearedForSearch` flag already separates the two paths.

### Two cookies with comma-separated keys

`d2it.mods.collapsedGroups` and `d2it.mods.collapsedMods` each hold a comma-separated list of keys.
Group keys are `GearModGroup` names and mod keys are the stable catalog keys, so both are short and
comma-free. Two cookies keep the two toggles independent: a corrupted one loses only its own state.
A single cookie would also work; the split is for isolation and readability.

The values pass through `PreferenceCookies`, which URL-encodes them, so a comma is the only
separator the parser handles. A missing or empty value parses to an empty set (everything
expanded). Unknown keys stay in the cookie and are ignored on read, so a retired mod costs nothing
and a returning key restores its old state.

### Toggles save immediately

A toggle is a discrete action, like a theme change, so each toggle writes the whole set through
`Preferences.SetAsync`. There is no debounce: the writes are tiny and infrequent. The toggle
handlers in `GearMods` become async.

### Defaults

**Hide collected** defaults to off and every group and mod defaults to expanded, matching today's
behavior when no cookie exists.

## Risks / Trade-offs

- **Cookies disabled or cleared** → the page falls back to the defaults; no error.
- **Cookie size** → the mod sets are bounded by the 17-mod catalog and 3 groups, far below the 4 KB
  cookie limit; no pruning is needed.
- **Stale keys** → a retired mod keeps its entry; it is ignored on read and could reappear if the
  key returns. This is deliberate.
- **Per browser, not per user** → another browser starts from the defaults, consistent with the
  theme and language.
- **Search reveal and the remembered choice can differ visibly** → while a long search is active
  the checkbox may be unchecked even though the remembered choice is on; clearing the search
  restores it, as today.
