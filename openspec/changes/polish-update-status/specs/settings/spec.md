# Spec Delta

## ADDED Requirements

### Requirement: Update status styling

The settings page SHALL show the update status visually separated from the version text. It SHALL
use the palette's success color when the application is up to date and the palette's attention color
when an update is available, readable in both the light and the dark theme. The status text SHALL
remain the primary cue, so the color only reinforces it.

#### Scenario: Up to date

- **WHEN** the update check reports the application is up to date
- **THEN** the status is separated from the version and shown in the success color

#### Scenario: Update available

- **WHEN** the update check reports a newer release
- **THEN** the status is separated from the version and shown in the attention color, with the release link

#### Scenario: Both themes

- **WHEN** the theme switches while the status is shown
- **THEN** the status uses that theme's palette and stays readable

#### Scenario: Color is not the only cue

- **WHEN** the status is shown without color, for example in monochrome
- **THEN** its text still states whether an update exists
