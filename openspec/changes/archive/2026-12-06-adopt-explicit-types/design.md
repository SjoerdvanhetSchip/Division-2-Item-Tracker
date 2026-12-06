# Design

## Context

See `proposal.md` — Why. The repository `styleguide.md` now requires explicit types; the project
`styleguide.md` still says to use `var` when the right-hand side is obvious. Around 470 `var`
declarations exist across the web and test projects, concentrated in the large test files and the
sync, dashboard, and gear-mod services.

## Goals / Non-Goals

**Goals:**

- Every declaration names its type, except where the language or readability rules forbid it.
- One consistent rule in the project style guide, matching the repository guide.
- A reviewable change with no behavioral diff.

**Non-Goals:**

- Rewriting expressions, extracting variables, or changing any method signature.
- Touching generated files, migrations metadata, or third-party code under `wwwroot/lib/`.
- Changing formatting elsewhere in the touched files.

## Decisions

### Apply the exception narrowly

`var` stays only for anonymous types (`new { ... }`, LINQ projections that produce one) and for
declarations whose explicit type would repeat the construction verbatim on the same line. The second
exception is judged per line during review; when in doubt, the explicit type wins.

### Work in batches that end in a build

The refactor is mechanical but wide. Batches follow the dependency order — models and data, then
bootstrap, services, Razor `@code`, tests — and each batch ends with `dotnet build` so a declaration
that needs a `using` is caught immediately. The tests are the behavioral check; no test content
changes.

## Risks / Trade-offs

- **A `var` replaced with the wrong explicit type** → the compiler rejects it or a test fails;
  batches keep the failure close to its cause.
- **A missing `using` after naming a type** → the batch build surfaces it before the next batch.
- **Noise in the diff** → declarations only; no reordering, reformatting, or renames.
