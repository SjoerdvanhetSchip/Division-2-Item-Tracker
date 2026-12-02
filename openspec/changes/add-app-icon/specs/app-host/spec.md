# Spec Delta

## ADDED Requirements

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
