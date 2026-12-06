# app-host Specification

## Purpose

Defines the application shell: rendering mode, navigation, routing fallbacks, and startup
configuration for the database and catalog source.

## Requirements

### Requirement: Interactive server rendering
The application SHALL render its Blazor components with Interactive Server render mode.

#### Scenario: Page renders
- **WHEN** a user opens a page
- **THEN** the components run interactively on the server

### Requirement: Navigation
The navigation menu SHALL link to the home page, the checklist, the gear-mod page, and the settings
page.

#### Scenario: Navigate between pages
- **WHEN** the user opens the navigation menu
- **THEN** it offers links to the home page, the checklist, the gear-mod page, and the settings page

### Requirement: Unknown route
The router SHALL render the not-found page for routes that match no component.

#### Scenario: Unknown URL
- **WHEN** the user opens a route that does not exist
- **THEN** the not-found page is shown

### Requirement: Exception handling
Outside development, the application SHALL route unhandled exceptions to the error page.

#### Scenario: Unhandled exception in production
- **WHEN** an unhandled exception occurs outside the development environment
- **THEN** the error page is shown

### Requirement: Database creation
At startup the application SHALL create the SQLite database if it does not exist. By default it SHALL
store the database in the current user's local application-data folder under an application-specific
directory. An explicit connection string SHALL override the default, and a relative `Data Source`
SHALL resolve against the content root.

#### Scenario: First start
- **WHEN** no connection string is configured and the database file does not exist
- **THEN** the application creates it under the current user's local application-data folder before
  serving requests

#### Scenario: Relative connection string
- **WHEN** the connection string uses a relative path
- **THEN** the database is created next to the application, not in the process working directory

#### Scenario: Absolute connection string
- **WHEN** the connection string uses an absolute path
- **THEN** the database is created at that path regardless of the application folder

#### Scenario: Existing data adopted
- **WHEN** the default database does not exist and the application folder holds a database from an
  earlier version
- **THEN** its contents are copied into the default location before startup so collection state and
  gear-mod copies are preserved

### Requirement: Configuration
The application SHALL read the SQLite connection string from `ConnectionStrings:ItemTracker`, the
catalog settings from the `Catalog` section, and the listening address and browser-launch flag from
configuration.

#### Scenario: Configured values
- **WHEN** the application starts
- **THEN** it uses the configured connection string and catalog base address, interval, and sources

#### Scenario: Default storage
- **WHEN** no connection string is configured
- **THEN** the application uses the per-user default location instead of failing

### Requirement: Application icon
The application SHALL serve an icon that reflects its checklist purpose and SHALL reference that
icon from the document head, so the browser tab and a home-screen shortcut show the application
rather than a framework placeholder.

#### Scenario: Document references the icon
- **WHEN** a page renders
- **THEN** the document head references the application icon

#### Scenario: Browser requests the icon
- **WHEN** the browser requests the referenced icon URL
- **THEN** the server returns the icon image with a matching content type

#### Scenario: Touch shortcut icon
- **WHEN** the application is added to a home screen
- **THEN** the provided touch icon is used instead of the template image

### Requirement: Portable package
The application SHALL be publishable as a self-contained Windows package that runs without a .NET
runtime installed. The published folder SHALL contain the executable, the static assets, and the
configuration, and SHALL NOT require an installer.

#### Scenario: Publish a package
- **WHEN** the Release publish profile is used
- **THEN** a self-contained win-x64 folder is produced

#### Scenario: Run without the runtime
- **WHEN** the published executable runs on a machine without .NET installed
- **THEN** the application starts normally

#### Scenario: Move the folder
- **WHEN** the published folder is copied to another writable location
- **THEN** it still starts and serves the application

### Requirement: Published content root
When the application is published, it SHALL treat the executable's folder as its content root so that
static assets and configuration are found regardless of the process working directory.

#### Scenario: Started from another directory
- **WHEN** the published executable is started with a different working directory
- **THEN** static assets and configuration still come from the executable's folder

#### Scenario: Run from source
- **WHEN** the application runs from source during development
- **THEN** its content root remains the project folder

### Requirement: Local address
By default the packaged application SHALL listen on a local HTTP address. When no HTTPS address is
configured it SHALL NOT apply HTTPS redirection or HSTS. If the address cannot be bound, startup SHALL
fail with an error that names the address.

#### Scenario: Default address
- **WHEN** no address is configured
- **THEN** the application listens on a local HTTP address

#### Scenario: HTTP only
- **WHEN** only an HTTP address is configured
- **THEN** requests are served without HTTPS redirection or HSTS

#### Scenario: Address in use
- **WHEN** the configured address is already in use
- **THEN** startup fails with an error that identifies the address

### Requirement: Browser launch
After the packaged application starts listening, it SHALL open the default browser at its local
address. It SHALL NOT open a browser in Development or when no interactive session is available.

#### Scenario: Start the package
- **WHEN** the published executable starts in an interactive session outside Development
- **THEN** the default browser opens the application's local address

#### Scenario: Development
- **WHEN** the application runs in Development
- **THEN** it does not open a browser itself

#### Scenario: No interactive session
- **WHEN** the application runs without an interactive session
- **THEN** it starts without trying to open a browser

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
