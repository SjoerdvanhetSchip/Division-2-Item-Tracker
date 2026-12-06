# Division-2-Item-Tracker

Check which exotic and named Division 2 items you have already gathered - and track your gear mods.

> **Just want the app?** Download the
> [latest release](https://github.com/SjoerdvanhetSchip/Division-2-Item-Tracker/releases/latest),
> unzip it, and run `Division 2 Item Tracker.exe`. The `README.txt` inside walks you through it step
> by step. Windows 10/11, no installation and no .NET needed.

The app is a small Blazor Web App (Interactive Server) on .NET 10. It mirrors the item catalog from
[prototrack.gg](https://prototrack.gg/exotic-gear.php) into a local SQLite database, shows one
checkbox per item, and keeps your collection state across refreshes. A separate page tracks gear
mods: how many copies of each mod you want and the roll of every copy, scored against its maximum.

- [Hand-over guide](<Division 2 Item Tracker/HANDOVER.txt>) - the same steps as the packaged
  `README.txt`.
- [Developer guide](DEVELOPING.md) - run from source, build, test, publish, and project layout.

Item data comes from the community [ProtoTrack](https://prototrack.gg) Division 2 wiki.
