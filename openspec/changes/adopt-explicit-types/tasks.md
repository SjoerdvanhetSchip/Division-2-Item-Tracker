# Tasks

## 1. Align the project style guide

- [x] 1.1 Replace the `var` line in the Formatting section of `styleguide.md` with the repository
      rule: explicit types are preferred, inference only where the language requires it (anonymous
      types) or an explicit type would be redundant noise; verify the wording no longer contradicts
      `../styleguide.md`'s Types section.

## 2. Models, data, and bootstrap

- [x] 2.1 Replace `var` with explicit types in `Models/` and `Data/` (including
      `DatabaseInitializer.cs` and `ItemTrackerDbContext.cs`), leaving anonymous types and
      inference-required declarations alone; verify `dotnet build "Division 2 Item Tracker.slnx"`
      succeeds with 0 warnings and those files contain no remaining `var` declaration.
- [x] 2.2 Replace `var` in `Program.cs` with explicit types, keeping `WebApplication` and builder
      types explicit; verify the app still starts and the database initializer runs.

## 3. Services

- [x] 3.1 Replace `var` in `Services/CatalogSyncService.cs`, `Services/GearModService.cs`,
      `Services/DashboardSummary.cs`, `Services/ChecklistFilter.cs`, `Services/ChecklistGrouping.cs`,
      and `Services/ItemCatalogService.cs`; verify build succeeds and the catalog and gear-mod
      service tests pass.
- [x] 3.2 Replace `var` in `Services/CatalogSyncRunner.cs` and `Services/ProtoTrack/` (the parser,
      the source, and the atlas locator); verify build succeeds and the parser, source, and locator
      tests pass.

## 4. Razor components

- [x] 4.1 Replace `var` in the `@code` blocks of `Pages/Home.razor`, `Pages/Items.razor`, and
      `Pages/GearMods.razor`, naming the concrete service and model types; verify build succeeds and
      each page still renders and behaves as before.
- [x] 4.2 Sweep the remaining components under `Pages/`, `Layout/`, and `App.razor` for `var`
      declarations outside `@code` and replace them; verify no Razor file declares a local with
      `var` except an inference-required case.

## 5. Tests

- [x] 5.1 Replace `var` in `Tests/` starting with the largest files
      (`CatalogSyncServiceTests.cs`, `ChecklistFilterTests.cs`, `DashboardSummaryTests.cs`,
      `DatabaseInitializerTests.cs`, `GearModServiceTests.cs`), then the rest; verify no test file
      declares a local with `var` except an inference-required case.
- [x] 5.2 Run `dotnet test "Division 2 Item Tracker.slnx"` and confirm the full suite passes unchanged;
      confirm no test assertion, fixture, or scenario was altered while changing declarations.

## 6. Integration check

- [x] 6.1 Run `dotnet build "Division 2 Item Tracker.slnx"` (0 warnings) and `dotnet test "Division
      2 Item Tracker.slnx"` (all tests passing), then search the web and test projects for a
      remaining `var` declaration and confirm each hit is an intended exception.

## Workflow follow-up

- Archive the change after the project's review requirements are satisfied.
