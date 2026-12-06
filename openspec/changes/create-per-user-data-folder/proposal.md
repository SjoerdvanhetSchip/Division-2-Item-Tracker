# Proposal

## Why

A fresh installation crashes at startup with `SQLite Error 14: 'unable to open database file'`.
The per-user database folder (`%LOCALAPPDATA%\Division2ItemTracker`) is only created as a side effect
of adopting a legacy database, so a machine with no earlier database never gets the folder and
SQLite cannot create its file inside a missing directory. This affects every new user.

## What Changes

- Create the per-user data folder before the database is opened, whenever the per-user default
  location applies.
- Leave an explicitly configured connection string alone: its path is used as given.
- Add a regression test for the missing folder, the existing folder, and the explicit path.

Out of scope: changing where the database lives, creating folders for explicit connection strings,
and any schema change.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `app-host`: the database creation requirement gains the guarantee that the per-user folder is prepared on first run.

## Impact

- `Division 2 Item Tracker/Data/DatabaseLocation.cs`: a small folder-preparation step.
- `Division 2 Item Tracker/Program.cs`: call it before adoption and before the database factory opens a connection.
- `Division 2 Item Tracker/Tests/DatabaseLocationTests.cs`: regression tests.
