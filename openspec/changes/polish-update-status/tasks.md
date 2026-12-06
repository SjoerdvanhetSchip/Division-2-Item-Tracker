# Tasks

## 1. Status presentation

- [ ] 1.1 Add state modifier classes to the update-status span in `Pages/Settings.razor` (`is-up-to-date` or `is-available`), keeping the existing text and release link; verify the rendered markup carries the class matching the status.
- [ ] 1.2 Style `.update-status` in `wwwroot/css/app.css` with a left margin, the success token for up to date, and the danger text token for available; verify no literal color is introduced and the styles apply in both themes.
- [ ] 1.3 Run `dotnet build "Division 2 Item Tracker.slnx"` (0 warnings) and `dotnet test "Division 2 Item Tracker.slnx"` (all tests passing), then open the settings page in the light and dark themes and confirm the gap and the color; run `openspec validate --all`.

## Workflow follow-up

- Stage the change and leave the commit to the user as a `spec:` commit.
- Implement only after the review and the explicit start signal, then archive after the project's review requirements are satisfied.
