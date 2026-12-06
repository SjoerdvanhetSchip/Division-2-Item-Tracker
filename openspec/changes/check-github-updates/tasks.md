# Tasks

## 1. Version

- [ ] 1.1 Add a `<Version>` to the web project, read the running version from the assembly on the settings page, and verify the page shows it and a release tag `v<version>` parses back to the same value.

## 2. Update check

- [ ] 2.1 Add the update options (`Updates:Repository`, `Updates:Enabled`, `Updates:ApiBaseAddress`) with their defaults in `appsettings.json`, and a singleton update checker that requests the latest release, sends a User-Agent, applies a short timeout, and caches the outcome per process; verify with a fake HTTP handler that one call is made for repeated reads.
- [ ] 2.2 Map the response to a three-state status (unknown, up to date, update available with version and release link), covering a newer, equal, and older tag, a bad tag, a 404 with no release, malformed JSON, a network failure, and a disabled check; verify the unit tests pass and nothing throws.
- [ ] 2.3 Register the checker and its `HttpClient` in `Program.cs` and show the status next to the version on the settings page with its resource entries; verify the page renders while the check is slow or failing and that no error is shown for a failed check.

## 3. Documentation

- [ ] 3.1 Document the version/release-tag rule, the update check, and the configuration keys in `doc.md`, and the release step in `README.md`; verify the documented keys match `appsettings.json`.

## 4. Integration check

- [ ] 4.1 Run `dotnet build "Division 2 Item Tracker.slnx"` (0 warnings) and `dotnet test "Division 2 Item Tracker.slnx"` (all tests passing), then open the settings page with and without a reachable GitHub and confirm the status line and the quiet failure.
- [ ] 4.2 Run `openspec validate --all` and confirm this change and every spec pass.

## Workflow follow-up

- Stage the change and leave the commit to the user as a `spec:` commit.
- Implement only after the review and the explicit start signal, then archive after the project's review requirements are satisfied.
