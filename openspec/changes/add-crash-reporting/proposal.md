# Proposal

## Why

When a recipient hit `SQLite Error 14` at startup, the app printed the exception to a console window
and exited. Nothing reached the maintainer, and the user had no easy way to report it with the detail
needed to reproduce it. A local crash report with a one-click, pre-filled GitHub issue would turn
that into an actionable report without shipping a secret or any telemetry.

## What Changes

- Capture unhandled failures - at startup and during a request or circuit - into a crash report:
  application version, operating system, UTC time, the exception type and message, and the full
  stack trace.
- Write the report to a file in the per-user data folder (falling back to the temporary folder when
  that folder cannot be written) and show the user where it is.
- Offer a link that opens a **new GitHub issue with the report already filled in**; the user reviews
  and submits it. The app SHALL NOT send anything by itself and SHALL NOT contain a GitHub token.
- Keep the existing error page and add the same report link there.

Out of scope: automatic issue creation (it needs a server-side token), telemetry, third-party crash
services, and uploading any file automatically.

## Capabilities

### New Capabilities

- `crash-reporting`: captures a failure into a local report and builds a pre-filled GitHub issue
  link, without sending anything.

### Modified Capabilities

None. The existing error page keeps its behavior and gains the link through the new capability.

## Impact

- New report and issue-link helpers under `Division 2 Item Tracker/Services/`.
- `Division 2 Item Tracker/Program.cs`: a top-level handler around the bootstrap.
- `Division 2 Item Tracker/Pages/Error.razor` and its resources: the report link.
- `Division 2 Item Tracker/Tests/`: report content, fallback location, and link encoding.
- `doc.md`, the hand-over guide, and the new spec.
