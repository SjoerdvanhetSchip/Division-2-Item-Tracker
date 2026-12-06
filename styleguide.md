# Style Guide — Division 2 Item Tracker

Project-specific conventions for the **Division 2 Item Tracker** C# and Razor code. This
**extends** [../styleguide.md](../styleguide.md) (the repository-wide rules). Where this file is
silent, the repository-wide guide applies.

This guide is about *how we write and label* the code. What the application does — and the decisions
still open — lives in [`doc.md`](doc.md).

## Scope

A Blazor Web App (Interactive Server) on .NET 10 with EF Core and SQLite. The project already enables
nullable reference types and implicit usings; keep both on.

## Where code goes

- **Razor components** are one per file, and the file is named after the component
  (`ItemRow.razor` holds `ItemRow`).
- `Pages/` holds routable components (those with `@page`). `Layout/` holds layouts. A component that
  is neither goes in `Shared/` once the first one exists.
- **Keep the item model, source access, parsing, and EF Core in plain classes**, not in `.razor`
  files. Those classes are what the test project covers.
- `Models/` holds entities and records, `Data/` the `DbContext`, `Services/` the behavior. The
  ProtoTrack-specific code stays under `Services/ProtoTrack/`.
- `Program.cs` stays a bootstrap file: service registration, middleware, and startup only.
- Use inline `@code` for view state and event handlers. Move logic to a separate class when it needs
  its own tests; use a `.razor.cs` partial class when it stays specific to the component.
- Component-specific styles go in `<Component>.razor.css` (scoped CSS). Shared styles go in
  `wwwroot/css/app.css`. Do not add a new stylesheet when a scoped one will do.

## Naming

- `PascalCase` for types, components, methods, properties, events, and constants.
- Blazor component parameters are `PascalCase`, because they are properties.
- `camelCase` for locals and method parameters. `_camelCase` for private fields.
- Interfaces start with `I`.
- Async methods end in `Async` and return `Task` or `Task<T>`. Event handlers follow the same rule.
- Booleans read as assertions (`isLoading`, `hasIcon`), never `flag` or `status`.
- Use The Division 2's vocabulary — item, slot, attribute, brand set — instead of generic `data`,
  `thing`, or `info`. Use the project's own terms: catalog, collection, sync.
- Routes are lowercase; a multi-word segment uses kebab-case. Route parameters use a type
  constraint when the value is not a string.

## Razor markup

- Render a loading state and an empty state; never leave the page blank while work is pending.
  Distinguish "not loaded yet" (`null`) from "loaded, no results" (empty collection).
- Call a method from `@onclick` and similar events; do not write multi-statement logic inline in
  markup.
- Use `@key` on rows in a list that can be reordered or filtered, so Blazor keeps the right DOM
  nodes.
- Prefer a component over repeated markup once the same block appears a second time.
- Keep `@inject` to what the component actually uses; do not inject a service just to pass it down.

## Localization

- Every visible chrome string comes from a resource file; do not leave user-facing literals in a
  `.razor` file. Use `IStringLocalizer<T>` for a page's text and `IStringLocalizer<SharedResource>`
  for shell text.
- Keep the files where the localizer looks for them: `Resources/Pages/<Page>.resx` for a page,
  `Resources/SharedResource.resx` for the shell, and `Resources/Display.resx` for display-only
  domain labels resolved through `DisplayText`.
- Keep stored and parsed vocabulary invariant. Gear slots, weapon types, gear-mod keys, and stored
  values keep their existing spelling; change only the label the user sees.
- Format dates and numbers for display with `CultureInfo.CurrentCulture`. Parse and store values
  invariantly, so a comma-decimal culture cannot change a stored roll.
- Keep the English resource values identical to the wording the app already showed.
- Adding a language is one `SupportedCulture` entry plus the resource files for that culture; do not
  add per-language branches to components.
- The project keeps its default assembly name (`Division 2 Item Tracker`), and
  `Properties/AssemblyInfo.cs` declares `[assembly: RootNamespace("Division_2_Item_Tracker")]` so
  `IStringLocalizer<T>` looks for the resources under the underscore root namespace. Do not remove
  that attribute or set `AssemblyName` to the underscore form; renaming the assembly also renames the
  scoped CSS bundle and leaves incremental builds with mismatched CSS scope IDs.

## Nullability

- Do not use `!` to silence the compiler. Model "may be absent" explicitly (`Item?`) and handle it
  before rendering.
- Return an empty collection instead of `null` from services. At the page level, `null` means
  "loading", an empty collection means "nothing found".
- Validate external data at the boundary, so a missing field surfaces as a clear error rather than a
  `NullReferenceException` inside a component. The ProtoTrack parser is that boundary.

## Async and HTTP

- Use the named `HttpClient` registered in `Program.cs` through `IHttpClientFactory`. Never construct
  `new HttpClient()` in a component or service.
- Async all the way down. Never block with `.Result`, `.Wait()`, or `.GetAwaiter().GetResult()`.
- Accept and pass a `CancellationToken` for source calls, and stop work when the component is
  disposed or the page navigates away.
- Call `StateHasChanged` only when work completes outside the Blazor lifecycle, such as in a timer
  callback; normal event handlers and lifecycle methods do not need it.
- Use `TimeProvider` for "now"; do not call `DateTime.UtcNow` in services. Tests substitute it.

## Errors

- Catch around source access at the boundary, and surface a visible error state. Never swallow an
  exception to keep the page rendering as if nothing happened.
- A failed refresh keeps the stored catalog and records the message in `SyncStates.LastError`; the
  page shows it.
- Do not log and rethrow the same exception — pick one.
- Keep error messages concrete: what failed, and which item or URL was involved.
- Remember the app is reachable on the network without authentication: no secrets, no destructive
  operations on refresh.

## Comments and documentation

- Explain *why*, not *what* — see [../styleguide.md](../styleguide.md).
- Use XML doc comments on public component parameters and public service contracts whose meaning is
  not obvious from the name. Do not narrate parameters.
- No commented-out code, and no uncertainty or conversation history in comments.

## Tests

- The test project is `Tests/Division 2 Item Tracker.Tests.csproj`, xUnit, targeting `net10.0`.
- Test the plain classes — the parser, the sync upsert, and the catalog service — not rendered
  markup. Component rendering tests need a component-testing library; do not add one without a
  concrete need.
- A test name states the scenario and the expected outcome, not the method under test
  (`SyncAsync_CollectedItem_KeepsTheCollectionTimestamp`).
- Arrange–act–assert, one behavior per test.
- No network access in tests; fake the source at the boundary with captured markup or sample entries.
- Storage tests use the in-memory SQLite helper in `SqliteTestDatabase`; time-dependent tests use
  `TestTimeProvider`.

## Data and database

- Every persisted entity has a GUID primary key, and every foreign key is a GUID. Never add an
  integer identity or an autoincrement key.
- New rows get `Guid.CreateVersion7()`. Seeded lookups, the sync singleton, and migrated rows use
  deterministic GUIDs documented beside their constants, so an upgrade is reproducible.
- SQLite stores GUIDs as canonical lowercase text (`TEXT`) with an explicit value converter.
- Keep tables narrow: one concern per table, and a repeated value or repeated column set becomes a
  referenced lookup table. Item identity, details, classification, sync timestamps, and collection
  state are separate rows owned by the item.
- Vocabulary stays in the C# enums; a lookup table stores the enum name as its stable key plus a
  sort order, and is seeded through `HasData` from one helper.
- A schema change is a new EF Core migration. Never edit an applied migration or delete the database
  to change the schema; a normalization migration copies every stored value and its `Down` fails
  rather than reassign identities.

## Formatting

- Four spaces, no tabs. Braces on their own line, in C# and in Razor code blocks.
- One statement per line.
- Keep methods and components short enough to read on one screen; extract by intent, not by line
  count.
- **Use explicit types.** Declare variables, fields, parameters, and loop variables with their
  explicit type rather than `var`, matching the repository rule. Use `var` only where C# requires
  inference (anonymous types) or where an explicit type would be redundant noise. The rule is for C#;
  JavaScript inside a `<script>` block keeps JavaScript conventions.
