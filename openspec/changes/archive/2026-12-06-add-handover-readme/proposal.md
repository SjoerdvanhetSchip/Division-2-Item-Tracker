# Proposal

## Why

The release package assumes a developer: it contains an executable, `wwwroot`, and `appsettings.json`,
and the only instructions live in a README full of `dotnet` commands. A non-technical recipient does
not know where to unzip it, what a Windows warning means, that the app opens in a browser, how to
stop it, or where their collection is stored.

## What Changes

- Add a plain-language hand-over guide (`HANDOVER.txt`, shipped as `README.txt` inside the release
  zip) for the person who receives the package: what the app is, what Windows version they need,
  where to unzip, how to start it, what the Windows warning means and that no administrator rights
  are needed, the browser address, how to stop it, where the data lives, how to back it up or reset
  it, how updates work, and what to do when something goes wrong.
- Ship the guide inside the release zip, named `README.txt`, and link it from the repository
  `README.md`.
- Turn the repository `README.md` into the visitor entry point: what the app is, a short download
  notice pointing at the GitHub releases, and links to the hand-over guide and the developer guide.
  The Run, Build and test, Publish, Layout, and Planning sections move to a new `DEVELOPING.md`.
- Keep the developer content intact in `DEVELOPING.md`; the main README only summarizes what the app
  does.

Out of scope: an installer, a signed executable, screenshots, translated copies, and any change to
the application's behavior.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `release-pipeline`: the release package also contains the hand-over guide, and the guide's
  content and audience are defined.

## Impact

- New `Division 2 Item Tracker/HANDOVER.txt`.
- `Division 2 Item Tracker/Division 2 Item Tracker.csproj`: include the guide in the publish output.
- `README.md` becomes the visitor page, and a new `DEVELOPING.md` holds the developer sections.
- `openspec/specs/release-pipeline/spec.md` through the delta.
