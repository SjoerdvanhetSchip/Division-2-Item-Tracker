# Design

## Context

See `proposal.md` - Why. The package is a zip of the `win-x64` publish folder: executable, `wwwroot`,
`appsettings.json`. The app stores its data in `%LOCALAPPDATA%\Division2ItemTracker\itemtracker.db`,
listens on `http://localhost:5034`, and opens the browser itself outside Development. It is
unsigned, so Windows SmartScreen may warn on first start, but it needs no administrator rights and
writes nothing beside the executable.

## Goals / Non-Goals

**Goals:**

- A recipient who has never run a .NET app can unzip, start, use, stop, and back up the app.
- Honest wording about the Windows warning: what it is, why it appears, and that it is not an
  administrator prompt.
- One short plain-text file, no screenshots or links that can rot.

**Non-Goals:**

- An installer, a signed binary, or a troubleshooting support channel.
- Translating the guide.
- Changes to the application itself.

## Decisions

### `HANDOVER.txt` in the web project, shipped as `README.txt`

Plain text opens in Notepad on every Windows install, unlike Markdown. It lives at
`Division 2 Item Tracker/HANDOVER.txt` and the csproj marks it
`CopyToPublishDirectory="PreserveNewest"` with `Link="README.txt"`, so the zip the release workflow
builds contains a file the recipient recognizes as the readme. The repository `README.md` links to the
source file. Alternative rejected: a second Markdown README - a non-technical recipient would see raw
`#` markup.

### Visitor README, developer guide in `DEVELOPING.md`

The GitHub landing page is read by people who want the app, not the source. `README.md` keeps the
one-paragraph description, adds a download notice pointing at the releases (with the note that the zip
contains `README.txt`), and links `HANDOVER.txt` and `DEVELOPING.md`. Everything a developer needs -
`dotnet run`, build, test, publish, layout, planning - moves unchanged into `DEVELOPING.md`. Keeping
both audiences in one file made the first screen a wall of commands; splitting costs one extra file
and nothing is lost.

### Address the reader, order by what they do first

The guide starts with what the app is and what Windows needs, then unzip, start, the warning, the
browser, stopping, data, updating, and finally troubleshooting. Each step is one action with the
expected result, and the warning section explains that "Windows protected your PC" is a
reputation warning for a new unsigned program - not a virus report and not a request for
administrator permission - and how to continue.

### Lead with a user folder, not `Program Files`

Unzipping under `Program Files` would trigger an administrator prompt and could make the app folder
read-only. The guide tells the user to use Documents, Desktop, or another normal folder, where no
elevation is involved. The UAC wording stays accurate: if Windows ever asks for administrator
rights, the user has chosen a protected folder and should move the app instead.

### Data is described by what it means, not by schema

The guide names `%LOCALAPPDATA%\Division2ItemTracker\itemtracker.db` as "your collection lives here",
with copy-for-backup and delete-to-reset. It notes that replacing the app folder does not touch it.

## Risks / Trade-offs

- **The guide goes stale when the app changes** → the tasks include checking it against a real run,
  and the README links it so a developer sees it.
- **The user actually needs a newer Windows** → state Windows 10/11 64-bit up front instead of
  discovering it at start.
- **Antivirus may quarantine the unsigned executable** → troubleshooting names it and suggests
  allowing the file or contacting the sender.
- **Port 5034 already in use** → troubleshooting explains closing the other instance or restarting.
