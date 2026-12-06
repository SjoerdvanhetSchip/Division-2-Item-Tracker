# Tasks

## 1. Release workflow

- [ ] 1.1 Add `.github/workflows/release.yml` with a `v*` tag trigger, `windows-latest`, `10.0.x` .NET, `contents: write` permission, and a tag concurrency group; verify the YAML parses and the trigger is tag-only.
- [ ] 1.2 Add the version-agreement step that compares the tag with `v` plus the csproj version and fails with both values on a mismatch; verify it passes for a matching tag and fails for a different one.
- [ ] 1.3 Add restore, build, and test steps before publishing; verify a failing test stops the run before the publish step.
- [ ] 1.4 Add the `win-x64` publish, the zip of the publish folder, and the `gh release` create-or-upload step using `GITHUB_TOKEN`; verify the zip contains the executable, `wwwroot`, and `appsettings.json`.
- [ ] 1.5 Verify the workflow end to end with a temporary tag: confirm the release and asset appear, re-run it and confirm the asset is replaced without a duplicate release, then delete the test release and tag.

## 2. Documentation

- [ ] 2.1 Replace the "no CI" statements in `AGENTS.md`, `doc.md`, and `README.md` with the release pipeline, and update `README.md`'s publish section to say that pushing the version tag is the release step; verify every documented command and tag shape matches the workflow.

## 3. Integration check

- [ ] 3.1 Run `dotnet build "Division 2 Item Tracker.slnx"` (0 warnings) and `dotnet test "Division 2 Item Tracker.slnx"` (all tests passing), and run `openspec validate --all`; confirm the change and every spec pass.

## Workflow follow-up

- Stage the change and leave the commit to the user as a `spec:` commit.
- Implement only after the review and the explicit start signal, then archive after the project's review requirements are satisfied.
