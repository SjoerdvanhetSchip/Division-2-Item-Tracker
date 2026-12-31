# Spec Delta

## MODIFIED Requirements

### Requirement: Hidden acquisition preference

The hidden acquisition sources and the always-available acquisition sources SHALL be stored in
per-browser preference cookies under the `d2it.` prefix, using the same cookie and request-to-circuit
mechanism as the other preferences. A missing or unreadable cookie SHALL mean an empty set.

#### Scenario: Preference survives reload

- **WHEN** the user hides or marks always-available sources and reloads the settings or checklist page
- **THEN** those classifications are still applied
