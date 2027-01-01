# Design

## Context

See `proposal.md` - Why. The startup failure happened before the web host existed, so only the
console showed it; request errors already route to `/error` in Production. The app is local and
single-user, and it is handed over as an executable, so anything shipped inside it is readable by the
recipient. The publish output includes the `.pdb`, so stack traces keep their line numbers. The data
folder is `%LOCALAPPDATA%\Division2ItemTracker`; it can be missing or unwritable, which is exactly the
failure that started this.

## Goals / Non-Goals

**Goals:**

- A startup failure leaves a report the user can send, with the stack trace.
- Request errors offer the same report.
- No secret, no automatic upload, no telemetry.
- Reporting itself never masks the original failure.

**Non-Goals:**

- Creating issues automatically (needs a token held server-side, which this app does not have).
- Sending the report anywhere from the app.
- Capturing user content such as the catalog or collection state.

## Decisions

### Pre-filled issue link instead of automatic filing

GitHub requires authentication to create an issue. A token inside a distributed exe can be extracted,
and there is no server component to hold it. A `https://github.com/<owner>/<repo>/issues/new` link with
`title` and `body` query parameters needs no credential: the user is already logged in in their
browser and reviews the text before submitting. The alternative - a small backend function with a
token - was rejected for this change because it adds hosting, a secret store, and a privacy decision;
it can be added later without changing the app's report format.

### Reuse the repository setting

The link uses `Updates:Repository`, the same `owner/name` the update check reads, so the repository
is configured once. `Updates:Enabled` does not affect reporting.

### Report is a plain text file

The report is a text document, not JSON: the recipient can open, read, and paste it, and the issue
body is exactly that text. It is written as `crash-<utc>-<short guid>.log` so reports never overwrite
each other. The content is a header (version, OS, time, context) followed by
`exception.ToString()`, which includes inner exceptions and the stack trace.

### Capture at the two entry points

- `Program.cs` wraps the bootstrap in a `try`/`catch`, writes the report, prints the path and the
  issue URL to the console, and rethrows so the exit code stays non-zero.
- The `/error` page receives the exception from `UseExceptionHandler`, writes or reads the report,
  and shows the same link.

Writing a file can fail, so the reporter catches its own I/O errors: it tries the data folder, then
the temporary folder, and finally gives up with a warning while the original exception still
propagates.

### Bound the URL length

Browsers and servers accept roughly 8 KB of URL. The body is truncated to a few thousand characters,
keeping the exception summary and the top of the stack trace, and always appending the report file
path so the full text is still available. Both parameters are percent-encoded.

## Risks / Trade-offs

- **A stack trace can contain local paths or names** → the user sees and edits the body before submitting; nothing is sent automatically.
- **Long reports lose detail in the link** → the full report stays on disk and its path is appended to the body.
- **Users may not report anyway** → the link lowers the effort to one click, which is the most this app can do without a backend.
- **The data folder may be the thing that failed** → the temporary-folder fallback keeps reporting possible.
