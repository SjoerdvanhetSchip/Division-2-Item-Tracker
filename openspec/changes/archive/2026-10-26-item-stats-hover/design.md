# Design

## Context

See `proposal.md` — Why. `Item` already stores `Attributes` (a ` · `-joined summary),
`TalentName`, `TalentDescription`, and `SourceUrl`; the parser fills them and the sync copies them.
All 81 exotics have attributes; 99 of 179 named items have none, so a fallback is needed.
`Pages/Items.razor` currently renders the talent name in the talent column and has no row popover.

## Goals / Non-Goals

**Goals:**

- Show the stored stats and talent without a new fetch.
- Show both in one panel when there is room, and keep the talent reachable on narrow layouts.
- Work with keyboard focus and touch focus, not only a mouse.
- Give missing stats an honest, useful fallback.

**Non-Goals:**

- Fetching or scraping Fandom at runtime.
- Adding a full item detail page or an edit/refresh action for one item.
- Changing the parser, the sync, or the database schema.
- Showing talent descriptions from the source's standard-talent comparison.

## Decisions

### One responsive panel, with a talent fallback on narrow layouts

The row's `.item-stats` panel holds the attribute list and, by default, an `.item-stats-talent`
section with the talent name and description. At the narrow breakpoint (the same `max-width: 700px`
used by the column layout), hide `.item-stats-talent` and activate the talent field's own
`.item-talent-detail` popover instead. Above the breakpoint, keep that talent popover hidden so the
talent is not shown twice.

This follows the request directly: the main hover shows stats and talent when there is room; when
space is tight, the talent gets its own hover. Alternative considered: always separate the two.
Rejected because it makes the user hunt for the talent even on a wide screen.

### CSS-only visibility with focus support

Show the panels with `.item-row:hover .item-stats`, `.item-row:focus-within .item-stats`,
`.item-talent:hover .item-talent-detail`, and `.item-talent:focus-within .item-talent-detail`. Give
the row and the talent field `tabindex="0"` when they have detail to show. Alternative considered:
JavaScript interop for visibility. Rejected because the app is Interactive Server and the dashboard
already uses CSS hover/focus for the same pattern. A small JavaScript module handles placement only
(see below); visibility stays in CSS, so the panels still work if the module fails to load.

### Flip the panel above its row when there is no room below

Opening a panel downward near the bottom of the window leaves it off screen, and an absolutely
positioned panel below the last row grows the page, so the view moves. The module
`wwwroot/js/item-hover.js` measures the active panel and its anchor on open, focus, scroll, and
resize, and adds `.opens-up` when the panel does not fit below and there is more room above. The CSS
rule swaps `top: 100%` for `bottom: 100%` and moves the gap from `margin-top` to `margin-bottom`.

A CSS-only `position-try-fallbacks: flip-block` cannot do this here: the panel's containing block is
the row, not the viewport, so the fallback never sees the window edge. CSS anchor positioning could
work, but needs unique anchor names per row and has narrower browser support. A tiny delegated module
covers every row, including ones rendered after the first load, without per-row interop calls.

### Only one panel at a time on narrow layouts

The talent field sits inside the row, so hovering it also hovers the row. At the narrow breakpoint,
use `:has()` to suppress the stats panel while the talent field is active:

```css
@media (max-width: 700px) {
    .item-row:has(.item-talent:hover) > .item-stats,
    .item-row:has(.item-talent:focus-within) > .item-stats {
        display: none;
    }
}
```

The talent panel also gets a higher `z-index` as a safeguard. On wide layouts the talent popover is
hidden, so only the combined panel can appear.

### Panel positioning inside the row

Set `position: relative` on `.item-row` and position `.item-stats` absolutely below it (`top: 100%`,
`left` aligned under the name column) with a `z-index` above later rows. The talent field is
`position: relative` and its narrow-layout panel opens below the talent cell. On narrow screens, make
both panels span the row width and allow a `max-height` with vertical scrolling. The panels must not
push the list down; the row height stays fixed. The `.opens-up` rule overrides `top` and the gap when
the module flips a panel upward, so the last row does not grow the page.

### Stored data, not a new source

Read `Attributes`, `TalentName`, and `TalentDescription` from the item already loaded by
`ItemCatalogService`. Do not fetch ProtoTrack detail pages or Fandom pages. The item's `SourceUrl`
remains the primary link; the fallback is a link to
`https://thedivision.fandom.com/wiki/Special:Search?query=<url-encoded name>`. The search page is
more reliable than guessing a page title for names with punctuation.

### A small helper for splitting and the wiki URL

Add `Services/ItemDetails.cs` with:

- `SplitAttributes(string? attributes)` — splits on ` · `, removes empty entries, and trims each one.
- `HasAttributes(string? attributes)` — returns whether the summary has at least one entry.
- `BuildWikiSearchUrl(string itemName)` — returns the encoded Fandom search URL.

The component renders the results. This keeps the separator and URL encoding out of Razor and gives
the tests a plain target.

## Risks / Trade-offs

- A long talent description can make the combined panel tall → cap its height and scroll inside it;
  the narrow layout moves the talent out of the panel entirely.
- Popovers can be clipped or cover neighboring rows → the module flips a panel upward when it does
  not fit below, and the last row no longer grows the page; verify near the bottom of the window and
  at the end of the page.
- Hover-only information is inaccessible → rows and talent fields are focusable and the panels also
  open on `:focus-within`; tapping focuses them on touch.
- Nested hover targets can show both panels on narrow layouts → the `:has()` rule hides the stats
  panel while the talent field is active; verify in the running browser.
- The `:has()` selector needs a modern browser → the app runs locally on current Chromium/Firefox/
  Safari; the talent panel's higher `z-index` keeps it usable if both panels appear.
- The talent breakpoint must match the column layout → use the same `max-width: 700px` value so the
  talent moves exactly when the row stacks.
- The wiki fallback is a link, not live data → the user chose this over a new scraping boundary.
