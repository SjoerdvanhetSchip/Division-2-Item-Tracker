# Design

## Context

See `proposal.md` - Why. `DatabaseLocator.Resolve` returns the per-user path
`%LOCALAPPDATA%\Division2ItemTracker\itemtracker.db` when no connection string is configured.
`LegacyDatabaseAdoption.AdoptAsync` creates that folder only after it finds a legacy database to copy,
so a clean machine reaches `Database.Migrate()` with a path whose parent folder does not exist.
SQLite does not create directories, so the connection fails with error 14. Reproduced by pointing the
published exe at a database path under a missing folder.

## Goals / Non-Goals

**Goals:**

- A clean first start succeeds.
- The fix is covered by a test that fails without it.
- An explicit connection string keeps its exact behavior.

**Non-Goals:**

- Creating folders for explicitly configured paths (a typo should stay visible, and the user chose
  the path).
- Moving or cleaning any existing data.

## Decisions

### `EnsureDirectoryExists` on `DatabaseLocation`

The location record knows whether the per-user default applies and where the file goes, so a method
there keeps the rule in one place:

```csharp
public void EnsureDirectoryExists()
{
    if (!UsesPerUserDefault)
    {
        return;
    }

    string? directory = Path.GetDirectoryName(DataSourcePath);
    if (!string.IsNullOrEmpty(directory))
    {
        Directory.CreateDirectory(directory);
    }
}
```

`Directory.CreateDirectory` is idempotent, so an existing folder is reused untouched. `Program.cs`
calls it right after resolving the location, before adoption and before the `DbContext` factory opens
a connection.

Alternative rejected: creating the folder inside the adoption step. Adoption returns early when
there is no legacy database, and its job is copying, not preparing the location.

Alternative rejected: creating the folder for every location. It would hide a mistyped explicit path
and touch locations the user deliberately chose.

### Test at the location level

`DatabaseLocationTests` resolves a per-user location under a temporary root that does not exist,
calls the method, and asserts the folder exists and the file can be created. It also asserts that an
explicit location leaves a missing folder missing. This is the same code path the app runs; the only
part a test cannot cover on this machine is the real `%LOCALAPPDATA%`, because deleting it would
delete the user's data.

## Risks / Trade-offs

- **Folder creation can fail** (read-only location, policy) → the exception still surfaces at
  startup, but the message now comes from the real attempt instead of a misleading SQLite error.
- **Another location, same bug** → an explicit path is the user's responsibility; the guide says
  where the default lives.
