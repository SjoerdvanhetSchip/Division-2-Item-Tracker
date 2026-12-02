# Design

## Context

Every screen hard-codes its English text, including `App.razor`'s error banner, the navigation
labels, the checklist headings, and the gear-mod editor labels. The app targets `net10.0` and has
no resource files or localization services today. `App.razor` hard-codes `lang="en"`.

The settings change supplies the preference store; this change adds the language preference and the
resource layer that consumes it. Timestamps and item counts are displayed in several places, and
gear-mod rolls are parsed from user input, so formatting and parsing must be separated carefully.

## Goals / Non-Goals

**Goals:**

- Every visible string comes from a resource file, so a new culture is a translation-only change.
- A language selector that persists the choice and applies it on the next render.
- English output identical to today's text.

**Non-Goals:**

- Shipping a second translation in this change; the user chose infrastructure plus English.
- Translating ProtoTrack item data, talents, or acquisition text; that is source content.
- Translating stored domain keys: gear-mod names and the slot spellings that the parser matches
  against source text stay invariant English. Their display labels are separate resources, so
  translating a label cannot break parsing.
- Changing stored values, gear-mod roll parsing, routes, or the database.
- Right-to-left layout work; no RTL culture is supported yet.

## Decisions

### Use the framework localization stack with a `Resources` folder

Register `AddLocalization` with `ResourcesPath = "Resources"` and inject `IStringLocalizer<T>` per
component. Resource base names follow the component type, so `Pages/Home.razor` reads
`Resources/Pages/Home.resx`; shared strings (app name, navigation, error banner) live in a
`SharedResource` file. Neutral English files are the fallback, matching the default culture.

Alternative: a hand-rolled dictionary keyed by string. It would duplicate the framework's fallback,
pluralization hooks, and satellite handling for no gain.

### Declare the supported cultures in code

The supported set is a single list of `CultureInfo` values, with English as the default. The
selector and `RequestLocalizationOptions` read that list.

Alternative: discover cultures by scanning satellite assemblies at startup. That fails when
resources are embedded differently after publish and makes the selector depend on deployment
layout. A one-line list entry per translation is a deliberate, visible cost.

### Apply the culture through the standard cookie provider and a reload

`RequestLocalization` uses `CookieRequestCultureProvider`, so the initial request already renders
in the chosen culture. The settings page writes the cookie value produced by
`CookieRequestCultureProvider.MakeCookieValue` through the preference helper, then forces a page
reload with `NavigationManager.Refresh(forceReload: true)`. The reload re-runs static rendering, so
the document language attribute and every resource lookup agree without tracking culture changes
inside a live circuit.

Alternative: set `CultureInfo.CurrentUICulture` inside the circuit and re-render. It avoids a
reload but leaves `RequestLocalizationMiddleware` out of sync with the circuit, and the document
attribute lives outside the interactive circuit.

### Separate display formatting from parsing

Displayed timestamps and counts use `CultureInfo.CurrentCulture`. Gear-mod input parsing, stored
values, keys, URLs, and CSS keep `InvariantCulture` so a culture with a comma decimal separator
cannot reinterpret a stored roll. A change to display formatting is allowed; a change to stored
values is not.

### Keep source content out of resources

Item names, talents, attributes, and acquisition text come from ProtoTrack and stay as stored. The
localization layer covers chrome and labels, not catalog content.

### Split parse vocabulary from display labels

`GearSlotVocabulary` matches slot spellings against source text and `GearModCatalog` names are
stored keys, so those strings stay invariant. Their display is a separate lookup: a resource keyed
by the enum value (slot, rarity, category) or the mod key, so a translation changes only the label.
Category, gear-mod group, rarity, and dashboard titles are display-only and move to resources like
any other text. Parsing tests keep covering the invariant spellings.

Alternative: translate the vocabulary tables themselves. It saves a lookup but couples a
translation to source matching and stored keys, so a Dutch label would stop matching ProtoTrack's
English slots. That breaks refreshes for a translated user.

## Risks / Trade-offs

- **A missed hard-coded string** → it stays English when another culture is selected. Mitigation:
  task-by-task extraction with a final screen review, and the framework returns the key when a
  resource is missing so gaps are visible.
- **Reload on language change** → a visible page refresh. Acceptable for a local app and the price
  of keeping request, circuit, and document culture consistent.
- **Culture-sensitive input parsing** → a user in a comma-decimal culture types `6,5` into a
  gear-mod box. The parse path stays invariant as today; the change must not route it through
  `CurrentCulture`.
- **Resource-name drift** → moving a component without moving its resource file silently falls back
  to the key. Task checks render each screen after extraction to catch it.
