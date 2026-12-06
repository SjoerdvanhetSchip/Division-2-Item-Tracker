# Proposal

## Why

The repository style guide now requires explicit types, preferring declarations over inference
except where inference is required or an explicit type adds noise. The project's own style guide
still says to use `var` when the right-hand side makes the type obvious, and the code relies on
`var` throughout, so the two guides disagree and the codebase does not follow the new rule.

## What Changes

- Replace inferred declarations (`var`) with explicit types across the web project, the test
  project, and Razor `@code` blocks, except where the language requires inference (anonymous
  types) or an explicit type would genuinely be redundant noise.
- Align the project style guide with the repository rule, replacing the weaker "`var` when obvious"
  wording, and state the exceptions.
- Treat the work as a pure refactor: no behavior, output, markup, or API changes.
- Not change the database, catalog, collection, or gear-mod behavior.

This change has no spec-level behavior change, so it opts out of spec deltas with
`skip_specs: true`; the tasks and the style-guide update carry it.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

None.

## Impact

- Every `*.cs` file under `Division 2 Item Tracker/` and `Division 2 Item Tracker/Tests/` that
  declares a local with `var`.
- `@code` blocks and markup loop declarations in `Pages/Home.razor`, `Pages/Items.razor`, and
  `Pages/GearMods.razor`.
- `styleguide.md`.
- Build and the full test suite verify that nothing changed behaviorally.

## Dependencies

- Implement this change last. The settings, theme, localization, and icon changes add and edit code;
  running the type sweep after them avoids a second pass over the new lines.
