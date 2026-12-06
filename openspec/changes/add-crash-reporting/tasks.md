# Tasks

## 1. Report and link

- [x] 1.1 Add a crash reporter that formats a report (version, OS, UTC time, context, exception type and message, full stack trace) and writes it as a unique file to the data folder, falling back to the temporary folder when the data folder is unwritable; add xUnit tests for the content, the unique names, and the fallback, and verify the filtered tests pass.
- [x] 1.2 Add a GitHub issue link builder that percent-encodes a short title and the report body, truncates a long body while keeping the report path, and returns a valid `https://github.com/<owner>/<repo>/issues/new` URL; add tests for encoding, a short report, and a truncated report.
- [x] 1.3 Reuse `Updates:Repository` for the link and document it, so the repository is configured once.

## 2. Capture the failures

- [x] 2.1 Wrap the startup bootstrap in `Program.cs` with a handler that writes the report, prints its path and the issue link, and rethrows; verify by forcing a startup failure (for example a database path in a missing read-only folder) that the report exists and the process still exits with an error.
- [x] 2.2 Add the report link to `Pages/Error.razor` with its resource entries; verify the page renders the link when an exception is handled.
- [x] 2.3 Add the report step to the hand-over guide and `doc.md`; verify the described file name and folder match the code.

## 3. Integration check

- [x] 3.1 Run `dotnet build "Division 2 Item Tracker.slnx"` (0 warnings) and `dotnet test "Division 2 Item Tracker.slnx"` (all tests passing), confirm no GitHub request is made when a crash is captured, and run `openspec validate --all`.

## Workflow follow-up

- Stage the change and leave the commit to the user as a `spec:` commit.
- Implement only after the review and the explicit start signal, then archive after the project's review requirements are satisfied.
