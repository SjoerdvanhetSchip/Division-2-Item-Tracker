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
At startup the application SHALL create the SQLite database if it does not exist. A relative
`Data Source` SHALL resolve against the content root.

#### Scenario: First start
- **WHEN** the database file does not exist
- **THEN** the application creates it in the content root before serving requests

#### Scenario: Relative connection string
- **WHEN** the connection string uses a relative path
- **THEN** the database is created next to the application, not in the process working directory

### Requirement: Configuration
The application SHALL read the SQLite connection string from `ConnectionStrings:ItemTracker` and
the catalog settings from the `Catalog` section.

#### Scenario: Configured values
- **WHEN** the application starts
- **THEN** it uses the configured connection string and catalog base address, interval, and sources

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
