# Design

## Context

See `proposal.md` - Why. The app already shows its assembly version on the settings page, keeps
per-page state in services, and has an `HttpClient` pattern for the ProtoTrack source. There is no
version property in the csproj today, so the assembly version is the framework default `1.0.0`.

## Goals / Non-Goals

**Goals:**

- One version number, used by the settings page, the GitHub check, and the release tag.
- A cheap check that never blocks rendering and never breaks the app.
- Testable without the network.

**Non-Goals:**

- Downloading or installing an update, or notifying outside the settings page.
- Authentication, prerelease handling, or commit-level comparison.
- Checking more often than once per process.

## Decisions

### Version in the csproj, tag mirrors it

`<Version>` in the web project becomes the single source; the assembly version reads it. A release
tag is `v` plus that version. Comparison parses the tag (leading `v` removed) and compares it with
the running version, so `v1.1.0` is newer than `1.0.0`. A tag that does not parse leaves the status
unknown rather than guessing.

### GitHub REST API, unauthenticated

`GET {Updates:ApiBaseAddress}repos/{Updates:Repository}/releases/latest` returns the latest non-draft,
non-prerelease release as JSON with `tag_name` and `html_url`. The repository is public, so no token
is stored in the app. GitHub requires a User-Agent, so the client sends
`Division2ItemTracker/{version}`. The base address is configuration so tests can point at a fake
handler instead of the network.

Alternative rejected: reading the repository's commits or `main` branch - it has no version and
would report a change on every push, including documentation-only ones.

### Lazy, cached check from the settings page

The check runs when the settings page first needs it, not at startup: a user who never opens
settings causes no traffic, and the page that shows the result is the one that pays for it. A
singleton caches the task, so repeated page loads reuse one outcome per process. The HTTP timeout is
short (10 seconds).

### Three-state status instead of an error

`UpdateStatus` is `Unknown`, `UpToDate`, or `Available(version, releaseUrl)`. Every failure - offline,
rate limit, 404 because there is no release, unreadable JSON, a bad tag, a disabled check - maps to
`Unknown` and is logged at information level. The page then shows only the version, exactly as
today. No exception reaches the component.

## Risks / Trade-offs

- **The repo has no releases yet** → the check shows nothing; creating releases (documented in the
  README) is what makes it useful.
- **Rate limits** → unauthenticated GitHub allows 60 requests per hour per address, and one request
  per process is far below that.
- **A stale cached result** → the process is short-lived and the check is advisory; a restart
  refreshes it.
- **A version that is forgotten in a release** → the tag is the release source of truth; the check
  compares against it, so a forgotten bump only makes the app claim it is older than it is.
