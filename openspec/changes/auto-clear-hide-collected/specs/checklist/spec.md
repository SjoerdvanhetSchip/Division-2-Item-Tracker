# Spec Delta

## ADDED Requirements

### Requirement: Search reveals collected items
When the trimmed search term has at least four characters, **Hide collected** is enabled, and the current filters match no items with the filter on but at least one with it off, the checklist SHALL disable **Hide collected** and show those matches. When the search then drops below four characters, it SHALL re-enable **Hide collected** if the checklist disabled it for that search. Only search input SHALL trigger either change, and a manual checkbox change SHALL end the automatic behavior.

#### Scenario: Long search reveals collected matches
- **WHEN** the search holds at least four characters, the current filters with **Hide collected** enabled match no items, and the same filters without it match at least one
- **THEN** the page unchecks **Hide collected** and shows the matching items, including collected ones

#### Scenario: Short search does not reveal collected matches
- **WHEN** the search holds fewer than four characters and matches nothing with **Hide collected** enabled, although it would match with the filter disabled
- **THEN** the page keeps **Hide collected** enabled and shows the no-match message

#### Scenario: Search matches nothing either way
- **WHEN** a search of at least four characters matches no items with **Hide collected** enabled and still matches none with it disabled
- **THEN** the page keeps **Hide collected** enabled and shows the no-match message

#### Scenario: Another filter excludes the search matches
- **WHEN** the rarity, category, or slot/type filter excludes every item matching the search, so disabling **Hide collected** would still match nothing
- **THEN** the page keeps **Hide collected** enabled and shows the no-match message

#### Scenario: Enabling the filter does not trigger the reset
- **WHEN** the user enables **Hide collected** while the search already holds at least four characters and no rows match
- **THEN** the page keeps **Hide collected** enabled and shows the no-match message

#### Scenario: Search shortened or cleared restores the filter
- **WHEN** the page disabled **Hide collected** for a long search and the user then deletes characters so fewer than four remain, including clearing the box
- **THEN** the page checks **Hide collected** again and hides collected items

#### Scenario: Searching again reveals collected matches anew
- **WHEN** the page restored **Hide collected** and the user then types a new search of at least four characters that only matches collected items
- **THEN** the page disables **Hide collected** again

#### Scenario: Manual uncheck is not restored
- **WHEN** the user disables **Hide collected** themselves and then clears the search
- **THEN** the page leaves **Hide collected** disabled

#### Scenario: Manual re-check ends the automatic behavior
- **WHEN** the page disabled **Hide collected** for a long search and the user enables it again while the search still holds at least four characters
- **THEN** clearing the search leaves **Hide collected** enabled
