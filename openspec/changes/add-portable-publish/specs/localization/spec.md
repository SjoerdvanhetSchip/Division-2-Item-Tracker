# Spec Delta

## MODIFIED Requirements

### Requirement: Language choice

The settings page SHALL offer the cultures the application declares as supported and SHALL persist
the selected culture per browser. English SHALL be available, and adding a supported culture SHALL
require its resource file and one entry in the supported-culture list, not component changes. The
page SHALL show a hint under the language selector that a full set of texts, for example as an Excel
file, can be delivered so another language can be added.

#### Scenario: English only

- **WHEN** only English resources exist
- **THEN** the language selector offers English

#### Scenario: Choose a language

- **WHEN** the user selects a listed culture
- **THEN** the choice is stored and the application uses that culture

#### Scenario: Add a translation

- **WHEN** a resource file and supported-culture entry are added for another culture
- **THEN** that culture appears in the selector and its text is used when selected

#### Scenario: Language contribution hint

- **WHEN** the user opens the settings page
- **THEN** a hint under the language selector explains that a full set of texts can be delivered so another language can be added
