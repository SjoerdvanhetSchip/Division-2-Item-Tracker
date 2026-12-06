# Tasks

## 1. The guide

- [ ] 1.1 Write `Division 2 Item Tracker/HANDOVER.txt` for a non-technical reader, covering what the app is, Windows 10/11 64-bit, unzipping to a normal folder, starting the executable, the Windows SmartScreen warning and that no administrator rights are needed, the `http://localhost:5034` address, stopping it by closing the window, the data file with backup and reset, updating by replacing the folder, and troubleshooting; verify it uses no command line, no jargon, and no claim that the app needs elevation.
- [ ] 1.2 Include the self-contained nature (no .NET install), the first-start internet need, and the automatic browser open with the manual address as fallback; verify each statement against the code and the publish profile.

## 2. Package and link

- [ ] 2.1 Include the guide in the publish output as `README.txt` from the web project and link the source file from `README.md`; verify `dotnet publish "Division 2 Item Tracker" -c Release -p:PublishProfile=win-x64` puts `README.txt` beside the executable.
- [ ] 2.2 Rewrite `README.md` as the visitor page with a download notice and links to the hand-over guide and `DEVELOPING.md`, and move the Run, Build and test, Publish, Layout, and Planning sections into the new `DEVELOPING.md`; verify every moved command and path is still documented and nothing was dropped.

## 3. Verification

- [ ] 3.1 Read the guide as its target reader would, following each step against a real start of the published app; verify the steps work and correct any mismatch.
- [ ] 3.2 Run `dotnet build "Division 2 Item Tracker.slnx"` (0 warnings) and `dotnet test "Division 2 Item Tracker.slnx"` (all tests passing), and run `openspec validate --all`.

## Workflow follow-up

- Stage the change and leave the commit to the user as a `spec:` commit.
- Implement only after the review and the explicit start signal, then archive after the project's review requirements are satisfied.
