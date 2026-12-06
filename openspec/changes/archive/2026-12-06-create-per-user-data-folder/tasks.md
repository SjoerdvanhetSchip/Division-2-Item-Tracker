# Tasks

## 1. Folder preparation

- [x] 1.1 Add `EnsureDirectoryExists` to `DatabaseLocation` (per-user default only) and tests for a missing folder that gets created, an existing folder that is kept, and an explicit connection string whose missing folder stays missing; verify `dotnet test "Division 2 Item Tracker.slnx" --filter "FullyQualifiedName~DatabaseLocation"` passes.
- [x] 1.2 Call it from `Program.cs` right after resolving the location, before legacy adoption and before the database factory opens a connection; verify by review that no connection is opened before the call.

## 2. Verification

- [x] 2.1 Run `dotnet build "Division 2 Item Tracker.slnx"` (0 warnings) and `dotnet test "Division 2 Item Tracker.slnx"` (all tests passing), then confirm with a temporary per-user root that a start with no database succeeds where the old code failed, and run `openspec validate --all`.

## Workflow follow-up

- Stage the change and leave the commit to the user as a `spec:` commit.
- Implement only after the review and the explicit start signal, then archive after the project's review requirements are satisfied.
