# Spec Delta

## ADDED Requirements

### Requirement: Executable icon

The application executable SHALL carry the application's icon, so Explorer, the taskbar, the window,
and shortcuts show it instead of the framework default. The icon SHALL be a Windows icon file stored
in the repository and referenced by the project build.

#### Scenario: Built executable

- **WHEN** the project is built or published
- **THEN** the executable's embedded icon is the application icon

#### Scenario: Explorer and taskbar

- **WHEN** the user views the executable in Explorer or starts it
- **THEN** the Division 2 Item Tracker icon is shown, not the generic .NET icon

#### Scenario: Same artwork as the web icon

- **WHEN** the executable icon and the browser favicon are compared
- **THEN** they show the same artwork

#### Scenario: Shortcut

- **WHEN** the user creates a shortcut to the executable
- **THEN** the shortcut shows the application icon without choosing one
