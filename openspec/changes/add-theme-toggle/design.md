# Design

## Context

The app vendors Bootstrap 5.3.3 (`wwwroot/lib/bootstrap`), which understands
`data-bs-theme="light|dark"` on the document element. On top of it, `wwwroot/css/app.css` and the
scoped styles (`Layout/MainLayout.razor.css`, `Layout/NavMenu.razor.css`, `Pages/Items.razor.css`,
and the Home and Gear mods styles) hard-code colors. `Pages/Items.razor.css` already defines the
rarity accents as custom properties, so the token pattern exists locally.

The settings change supplies the per-browser preference store and the cookie helper; this change
adds the theme preference that uses them.

## Goals / Non-Goals

**Goals:**

- One palette definition per theme, consumed by every page and component.
- Theme resolution before the first paint, with the operating system preference as the default.
- A theme switch that updates the current page immediately and persists for the next visit.

**Non-Goals:**

- A per-page or per-component theme override, user-defined accent colors, or a high-contrast mode.
- Changing the layout, spacing, or typography.
- A server-wide theme setting shared by other browsers; preferences stay per browser.

## Decisions

### Drive Bootstrap through `data-bs-theme`, then map app tokens to it

Setting `data-bs-theme` on `<html>` gives Bootstrap's controls, tables, borders, and form fields the
right palette for free. App tokens are defined next to Bootstrap's variables and reference them
where possible (`--app-border: var(--bs-border-color)`), so the two palettes cannot drift. Only
tokens that Bootstrap does not cover — surfaces, muted text, rarity accents, the collected color —
are defined explicitly.

Alternative: write every component color twice under a `[data-theme]` selector. That duplicates
Bootstrap's dark palette and would drift on a Bootstrap upgrade.

### Resolve the theme in two layers: server first, inline script for the system case

`App.razor` sets `data-bs-theme` from the stored cookie during the server render, so a stored
choice never depends on JavaScript and the first painted frame is already correct. When no choice is
stored, a small inline script in `<head>` applies the operating system preference before the
stylesheets paint, and `preferences.js` listens for `prefers-color-scheme` changes while
**Follow system** is active.

The alternative — resolve everything in JavaScript — leaves the server-rendered markup with the
default theme and flashes on every load when JavaScript is slow.

### Add `color-scheme` and keep the rarity accents explicit

Both palettes set `color-scheme: light|dark`, so scrollbars and native controls match. The rarity
accents (`#FF6337`, `#FFAF10`) stay as tokens with dark badge text, because they are brand colors
rather than Bootstrap semantic colors; the dark palette may adjust their surrounding surface, not
their hue. Every badge keeps its spelled-out rarity, so color remains a secondary cue.

### Persist one cookie value: `light`, `dark`, or `system`

The settings select stores one of the three values through the preference store. An unknown stored
value falls back to `system`. `system` is also the default when no cookie exists, so a new browser
follows the operating system.

### Update the document element, not the body

Changing `document.documentElement.dataset.bsTheme` on a switch updates the whole canvas, including
the background behind short pages. Components do not need their own switch logic; they only read
tokens.

## Risks / Trade-offs

- **A literal color missed during the migration** → it stays fixed in one theme and becomes
  unreadable in the other. Mitigation: inventory every color literal in `app.css` and the scoped
  styles during the task, and check both themes on every page.
- **Bootstrap dark palette changes contrast for custom surfaces** → custom tokens derive from
  Bootstrap variables where possible and are checked against the rarity badges and the collected
  green.
- **The inline script is blocked or disabled** → the server-rendered theme still applies for a
  stored choice; only the system default falls back to light. That degradation is acceptable and
  never leaves the page unreadable.
- **Two preference sources drift** (cookie and inline script) → both read the same cookie name and
  value mapping, defined once in the design tasks and covered by the store's parsing tests.
