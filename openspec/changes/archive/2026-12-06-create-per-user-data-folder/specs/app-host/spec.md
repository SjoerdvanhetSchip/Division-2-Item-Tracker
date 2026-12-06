# Spec Delta

## ADDED Requirements

### Requirement: Per-user data folder

When the per-user default location applies, the application SHALL create its data folder if it is
missing before opening the database. It SHALL NOT create a folder for an explicitly configured
connection string, and it SHALL NOT delete or replace an existing folder.

#### Scenario: First run on a clean machine

- **WHEN** no per-user database or folder exists and no connection string is configured
- **THEN** the application creates the folder and starts with a new database instead of failing

#### Scenario: Existing folder

- **WHEN** the per-user folder already exists
- **THEN** it is reused and nothing inside it is deleted

#### Scenario: Explicit connection string

- **WHEN** a connection string is configured
- **THEN** its path is used as given and no folder is created for it
