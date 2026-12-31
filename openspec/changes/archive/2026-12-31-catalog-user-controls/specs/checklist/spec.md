# Spec Delta

## ADDED Requirements

### Requirement: Checklist authoring and confirmation controls

The checklist SHALL show pending removals with a **Deactivate** and a **Keep** action for each, an
**Add item** button in the top toolbar, and an edit button next to each row's external link. Both
add and edit SHALL open the item modal defined in **Add and edit item modal**. The checklist SHALL
also apply the hidden acquisition sources preference, hiding an item only when every one of its
acquisition source titles is hidden.

#### Scenario: Pending removal listed

- **WHEN** a pending removal exists
- **THEN** the checklist shows its name with **Deactivate** and **Keep** actions

#### Scenario: Add and edit reachable

- **WHEN** the checklist is shown
- **THEN** **Add item** is next to **Refresh catalog** and every row has an edit button beside its external link

#### Scenario: Hidden source hides only its items

- **WHEN** a source title is hidden
- **THEN** items whose acquisition consists only of hidden titles are not shown, and all others remain visible
