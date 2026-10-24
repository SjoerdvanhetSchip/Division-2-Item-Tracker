# Division-2-Item-Tracker

Check which exotic and named Division 2 items you have already gathered.

The app is a small Blazor Web App (Interactive Server) on .NET 10. It mirrors the item catalog from
[prototrack.gg](https://prototrack.gg/exotic-gear.php) into a local SQLite database, shows one
checkbox per item, and keeps your collection state across refreshes.

## Run

```powershell
dotnet run --project "Division 2 Item Tracker"
```

Open the printed URL (by default `http://localhost:5034`). The first start creates `itemtracker.db`
in the project folder and reads 260 items: 81 exotics and 179 named items.

The catalog refreshes automatically when it is older than 24 hours, and on demand with the
**Refresh catalog** button on the Items page.

## Build and test

```powershell
dotnet build "Division 2 Item Tracker.sln"
dotnet test "Division 2 Item Tracker.sln"
```

## Layout

- `Division 2 Item Tracker/` — the web application (also the git repository root).
- `Division 2 Item Tracker/Tests/` — xUnit tests for the parser and storage logic.

Item data comes from the community [ProtoTrack](https://prototrack.gg) Division 2 wiki.
