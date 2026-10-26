# Proposal

## Why

The catalog already stores each item's attribute summary and talent text, but the checklist shows
only the talent name. A player who wants to compare an item's stats has to leave the page for
ProtoTrack. A hover/focus detail keeps the comparison in the checklist without opening a new tab.

## What Changes

- Hovering over or focusing an item row SHALL reveal a popover with the stored attribute summary,
  split into readable entries.
- Where the layout has room, that popover SHALL also show the item's talent name and description.
- When the layout is too narrow for the talent section, the talent SHALL move to its own hover/focus
  popover on the talent field, so the talent is never lost.
- When an item has no stored attributes, the stats popover SHALL say so and SHALL offer a link to a
  Fandom wiki search for the item name. The link is a link only; the app does not fetch or scrape the
  wiki.
- The popovers SHALL open on keyboard focus as well as hover and SHALL close when the pointer and
  focus leave. They SHALL NOT change the row's height.
- A panel SHALL open above its row when it does not fit below and there is more room above, so a row
  near the bottom of the window or the page never hides its detail or grows the page.
- No storage, schema, or source change. The attributes and talent text are already stored by the
  existing parser and refresh.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `checklist`: rows gain a hover/focus stats panel with a responsive talent section and a wiki link
  fallback.

## Impact

- `Pages/Items.razor`: the row and talent hover targets and their popovers.
- `Pages/Items.razor.css`: popover positioning, visibility, keyboard focus, the wide/narrow talent
  split, the upward flip, and narrow-screen behavior.
- `wwwroot/js/item-hover.js`: measures the open panel and flips it above its row when there is no
  room below.
- `Pages/Items.razor`: registers the module and adds no placement logic of its own.
- `Services/ItemDetails.cs`: a small helper that splits the attribute summary and builds the wiki
  search URL.
- `Tests/ItemDetailsTests.cs`: coverage for attribute splitting, an empty summary, and URL encoding.
- `doc.md`: the checklist hover behavior and the no-new-source boundary; `AGENTS.md` follows the test
  count.
- Builds on `checklist-item-columns` for the `.item-talent` field; apply that change first or keep the
  same field classes when both are implemented.
