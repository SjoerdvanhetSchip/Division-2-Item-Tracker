# Design

## Context

See `proposal.md` — Why. `Pages/Items.razor` renders `.item-row` as a flex row with a checkbox, a
label that stacks the name, meta, and acquisition, and a ProtoTrack link. Grouping and filtering are
unchanged. The checklist styles are scoped in `Pages/Items.razor.css`; the page already uses
Bootstrap form controls. The stats-hover change will add a detail panel to the same row, so the field
structure must be stable and semantic.

## Goals / Non-Goals

**Goals:**

- Reduce row height on wide screens by using the empty right side.
- Keep every field readable and operable at wide, medium, and narrow widths.
- Give the future stats and talent popovers stable field targets.

**Non-Goals:**

- Changing group order, filters, checkbox behavior, or the ProtoTrack link target.
- Adding sorting or per-column filtering.
- Making the checklist a data table with sortable headers.

## Decisions

### A shared grid template with named areas

Use one CSS grid template for the header and each row so the columns line up without a table. Expose
it as a custom property (`--item-row-columns`) and reuse it in the header and `.item-row`. Each field
gets a semantic class: `item-check`, `item-rarity`, `item-name`, `item-type`, `item-brand`,
`item-talent`, `item-drop`, and `item-link`.

### Three layouts instead of one

- **Wide (default):** checkbox, rarity, name, type, brand, talent, drop, link on one line. The name
  and drop columns are the flexible ones; the rest have sensible minimums.
- **Medium (max-width around 1100px):** two lines. Checkbox, rarity, name, type, and link stay on the
  first; brand, talent, and drop move to a second line aligned under the name.
- **Narrow (max-width around 700px):** stacked fields with their labels shown inline and the column
  header hidden. The checkbox, rarity badge, name, and link stay together at the top.

Use CSS `@media` queries on the page because the checklist is full-width. Alternative considered: a
`<table>`. Rejected because the checkbox plus name-label semantics and the responsive stacking are
harder to control, and the list is not tabular data in the HTML sense.

### Truncation with a title fallback

Apply `min-width: 0`, `overflow: hidden`, `text-overflow: ellipsis`, and `white-space: nowrap` to the
flexible value cells, and put the full value in a `title` attribute. The drop location and talent can
be long; the native tooltip keeps them inspectable without expanding the row. Alternative considered:
letting cells wrap. Rejected because it restores the variable row height this change removes.

### Only the item name toggles the checkbox

The existing label wraps the whole row content, so clicking any metadata toggles the checkbox. In the
new row, only the item name is a `<label for="item-N">`; the other fields are plain text. This keeps
the checkbox's accessible name, keeps the name clickable, and leaves the fields free to be hover
targets later.

### One header, empty fields as a dash

Render one header row under the progress summary, not one per group, so the list stays compact. On
narrow screens the header is hidden and each field shows its own label. A field with no value shows a
muted dash so the columns stay aligned.

## Risks / Trade-offs

- Truncated talent and drop text hides information → the title fallback, the item link, and the later
  stats hover provide the full data.
- A fixed grid can overflow with very long names → give the name column `minmax(0, 2fr)` and truncate;
  verify with the longest catalog names.
- Reflowing rows on resize can shift the pointer target → the row remains one element; verify hover,
  checkbox, and link behavior at both breakpoints.
- The header must match the row after the stats-hover change → keep both on the same custom property.
