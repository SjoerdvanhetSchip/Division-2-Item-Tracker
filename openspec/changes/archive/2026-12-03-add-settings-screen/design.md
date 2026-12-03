# Design

## Context

The app is a single-user Blazor Web App (Interactive Server) with no authentication, so
"preferences" means per-browser choices rather than per-account records. `App.razor` renders the
document shell and `Layout/NavMenu.razor` the navigation. Services are registered in `Program.cs`,
and the app already uses a small JS interop script (`wwwroot/js/item-hover.js`) for hover
placement, so a second browser helper is consistent with the codebase.

The theme change, which comes next, needs the theme before the first paint. That rules out any
store the server cannot read from the request itself.

## Goals / Non-Goals

**Goals:**

- One settings page that can host preferences added by later changes without being rewritten.
- Preferences readable during the initial server render and writable from an interactive circuit.
- Preference parsing isolated in a plain class so it is unit-testable without a browser.

**Non-Goals:**

- Per-user accounts, cross-device sync, or server-wide settings.
- Any change to catalog, collection, or gear-mod storage.
- The theme and language preferences themselves; later changes add them.

## Decisions

### Store preferences in cookies, not SQLite

A cookie travels with every request, so the server can read a preference before rendering the
document — the requirement that makes a flash-free theme possible. A SQLite row would be per
machine and would need an async read before the shell renders, without helping the pre-paint case.
`localStorage` is invisible to the server and would always flash the default theme first.

Cookies also match the single-user, no-auth model: the preference follows the browser, and clearing
site data restores the defaults.

### Read once per scope, transfer from render to circuit, write through JS interop

The page's initial render is static server rendering on the HTTP request, where the request cookies
are available; the interactive circuit then runs in a new scope. A scoped `Preferences` service
therefore reads and parses the request cookies during static rendering and transfers the parsed
values to the circuit through `PersistentComponentState`. The circuit restores those values instead
of reading `IHttpContextAccessor`, which is not populated after the circuit starts, and caches them
for its lifetime.

Alternative: read `document.cookie` from JS on first render. It works, but every page starts with
defaults until the interop returns, and the server-rendered and interactive states briefly disagree.
`PersistentComponentState` is the framework's way to carry request-scoped data across that boundary.

Blazor Server cannot append response cookies after the response has started, so a change calls a
small `wwwroot/js/preferences.js` helper to write the cookie and updates the cached value
immediately. Components observe the change through a change event and re-render without a reload.

The service exposes a generic `Get`/`SetAsync` contract keyed by preference name, plus a change
event. Each preference's parsing and default live with the capability that introduces it, so the
settings page never learns cookie syntax. Cookie parsing and building live in a small
`PreferenceCookies` class that maps values to and from URL-encoded cookie text, which keeps that
logic under test.

### Add a `/settings` page with sections

`Pages/Settings.razor` renders the application-information section: version from the executing
assembly, item count and last successful sync from `ItemCatalogService`, and the configured
source address from `CatalogOptions`. The preferences section starts empty and gains a card per
preference as the theming and localization changes land. Each card states its label, the current
value, and the available choices, matching the card style of the home page.

### Extend the navigation, not the layout

`Layout/NavMenu.razor` gets a fourth link (`/settings`). The layout's structure stays as it is, so
the change does not disturb the existing responsive shell.

## Risks / Trade-offs

- **Cookies disabled or site data cleared** → preferences fall back to defaults; the page states
  the current value and the app keeps working. No preference is required for correctness.
- **Preferences lost between render and circuit** → the service registers its snapshot with
  `PersistentComponentState` during static rendering and restores it at circuit start; if the
  snapshot is absent, it falls back to defaults. No preference is required for correctness.
- **A preference stored by a future version** → unknown values parse to the default rather than
  throwing, so an upgrade never breaks the page.
- **Settings page drifts from the app's actual state** → the application-information section reads
  the same services the dashboard and checklist use, not a second copy of the data.
