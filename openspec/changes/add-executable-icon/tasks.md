# Tasks

## 1. Icon file

- [ ] 1.1 Generate a multi-resolution `app.ico` from `wwwroot/apple-touch-icon.png` (16, 24, 32, 48, 64, 128, and a 256 ceiling) and place it beside the project file; verify the file opens as an icon and each entry has the expected size.

## 2. Embed and verify

- [ ] 2.1 Set `ApplicationIcon` in the web csproj and verify `dotnet build "Division 2 Item Tracker.slnx"` succeeds with 0 warnings.
- [ ] 2.2 Publish with the `win-x64` profile, extract the icon from the executable, and confirm it matches the committed file; open the publish folder in Explorer and confirm the app icon replaces the generic .NET icon.
- [ ] 2.3 Update `doc.md` to list the icon file, then run `dotnet test "Division 2 Item Tracker.slnx"` (all tests passing) and `openspec validate --all`.

## Workflow follow-up

- Stage the change and leave the commit to the user as a `spec:` commit.
- Implement only after the review and the explicit start signal, then archive after the project's review requirements are satisfied.
