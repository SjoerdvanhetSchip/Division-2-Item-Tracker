# localization Specification

## Purpose

Defines how user-facing text is resolved from resources, how the language preference selects a
culture, and how that culture reaches requests, the document, and formatted values.

## Requirements

### Requirement: Resource-based text

All user-facing chrome text SHALL be resolved from resource files through the framework's
localization mechanism. Pages, layouts, and components SHALL NOT contain hard-coded user-facing
strings. Catalog content from the source and the vocabulary that parsing and storage depend on SHALL
stay as stored, with their display labels coming from resources. The English resources SHALL keep
the current wording.

#### Scenario: Page renders from resources

- **WHEN** a page renders
- **THEN** its visible chrome text comes from the resource files rather than component literals

#### Scenario: Parsed vocabulary stays invariant

- **WHEN** the active culture renders slot or gear-mod labels
- **THEN** the source-matching spellings and stored keys are unchanged and only the display label is
  localized

#### Scenario: Missing key surfaces during development

- **WHEN** a component requests a resource key that the active culture lacks
- **THEN** the framework's fallback provides the key so the gap is visible and fixable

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

### Requirement: Culture application

The application SHALL apply the selected culture to each request and interactive circuit and SHALL
set the document's language attribute to the active culture. A stored culture without resources
SHALL fall back to English. A language change SHALL take effect on the next render, reloading the
page when the hosting model requires it, and SHALL NOT require restarting the application.

#### Scenario: Stored culture applies

- **WHEN** a user with a stored culture opens a page
- **THEN** the page and its text use that culture

#### Scenario: Unsupported stored culture

- **WHEN** the stored culture has no resources
- **THEN** the application falls back to English

#### Scenario: Document language

- **WHEN** a page renders
- **THEN** the document's language attribute matches the active culture

### Requirement: Culture-aware formatting

Dates, times, and numbers SHALL be formatted with the active culture instead of a fixed format.

#### Scenario: Timestamp formatting

- **WHEN** the active culture formats a sync timestamp
- **THEN** the output follows that culture's date and time conventions

#### Scenario: Number formatting

- **WHEN** the active culture formats an item count or a gear-mod roll
- **THEN** the output follows that culture's number conventions
