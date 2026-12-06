# Design

## Context

See `proposal.md` - Why. The settings page renders the version and the status in one table cell:

```razor
<dd class="settings-value">
    @AppVersion
    <span class="update-status">@Localizer["UpToDate"]</span>
</dd>
```

The whitespace between the expression and the element does not survive as a visible gap, and
`.update-status` has no style. The theme already defines `--app-success` and `--app-danger-text` for
both palettes, and its spec requires component styles to use tokens and never color alone.

## Goals / Non-Goals

**Goals:**

- A clear gap and a state color that works in both themes.
- The text remains the cue; the color is reinforcement.
- No markup or logic change to the update check.

**Non-Goals:**

- A badge, banner, icon, or navigation indicator.
- New theme tokens unless the existing ones prove unreadable.

## Decisions

### Space through the status style, not a whitespace text node

Razor and HTML collapse the whitespace between the version text and the span, so relying on it is
fragile. The status span gets a left margin (and the status stays inline so a narrow window wraps it
below the version instead of squeezing). Alternative rejected: a non-breaking-space entity in the
markup - it is invisible in code review and easy to lose in a later edit.

### State modifier classes with existing tokens

The span gets `is-up-to-date` or `is-available` in addition to `update-status`:

- up to date: `color: var(--app-success)`
- update available: `color: var(--app-danger-text)`

`--app-success` is legible on both palettes, and `--app-danger-text` is the palette's readable red
(the raw `--app-danger` is a fill color, not a text color). The release link inherits the color and
keeps its underline. No new token is needed; if the contrast check fails in one theme, the palette
token is adjusted rather than a literal color added.

Alternative rejected: Bootstrap's `text-success` / `text-danger` - they bypass the app palette
tokens, which the theming spec forbids.

## Risks / Trade-offs

- **Color-only meaning** → the status text already states the state, and the spec keeps it that way.
- **The dark success token is muted** → it is the palette's defined success color; the text remains
  the cue if it is hard to see.
- **Long status with a link wraps** → inline layout with a margin wraps under the version on a narrow
  settings card instead of overflowing.
