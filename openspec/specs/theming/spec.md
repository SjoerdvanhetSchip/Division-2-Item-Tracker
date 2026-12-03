# theming Specification

## Purpose

Defines the light and dark palettes, how the chosen theme reaches the document, and how the
operating system preference becomes the default when the user has not chosen.

## Requirements

### Requirement: Theme tokens

The application SHALL define every color through semantic theme tokens and SHALL NOT use literal
color values in pages, layouts, or component styles. Each palette SHALL keep text, borders,
controls, and rarity accents readable, and SHALL keep color from being the only cue for meaning.

#### Scenario: Page follows the palette

- **WHEN** a page renders in the active theme
- **THEN** its surfaces, text, borders, controls, and accents come from that palette's tokens

#### Scenario: Theme switch has no stale colors

- **WHEN** the active theme changes
- **THEN** every page element adopts the new palette without a reload

### Requirement: Theme choice

The settings page SHALL offer **Light**, **Dark**, and **Follow system**, and the choice SHALL be
persisted per browser through the settings preference store.

#### Scenario: Choose dark

- **WHEN** the user selects **Dark**
- **THEN** the document switches to the dark palette and the choice is stored

#### Scenario: Choose light

- **WHEN** the user selects **Light**
- **THEN** the document switches to the light palette and the choice is stored

#### Scenario: Choose follow system

- **WHEN** the user selects **Follow system**
- **THEN** the document follows the operating system's color-scheme preference

### Requirement: Default theme

When no theme is stored, the application SHALL follow the operating system's color-scheme
preference. A stored choice SHALL take precedence over the system preference.

#### Scenario: First visit on a dark system

- **WHEN** no theme is stored and the operating system prefers dark
- **THEN** the application renders the dark palette

#### Scenario: Stored choice overrides the system

- **WHEN** a theme is stored and the operating system preference differs
- **THEN** the stored theme is used

### Requirement: No flash of the wrong theme

The application SHALL apply the active theme before the first paint, so a page never renders in one
theme and then switches to another after loading.

#### Scenario: Dark theme on load

- **WHEN** a stored or system dark theme applies
- **THEN** the first rendered page is already dark

#### Scenario: Light theme on load

- **WHEN** the light theme applies
- **THEN** the first rendered page is already light
