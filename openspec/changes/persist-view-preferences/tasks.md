# Tasks

## 1. Preference helper

- [x] 1.1 Add a view-preference helper with the cookie names for **Hide collected** and the two mods
      collapse sets, plus parse and format for a comma-separated key set; add xUnit tests for an
      empty value, one key, several keys, duplicates, whitespace, unknown keys, and a round trip, and
      verify `dotnet test "Division 2 Item Tracker.slnx" --filter "FullyQualifiedName~ViewPreferences"`
      passes.

## 2. Hide collected

- [x] 2.1 Load **Hide collected** from the preference when the checklist starts and save only manual
      checkbox changes, leaving the long-search reveal in memory; verify by enabling it, reloading,
      and seeing it still enabled, then confirming that a long search still reveals collected items,
      that clearing the search restores the remembered choice, and that a reload keeps that choice.
- [x] 2.2 Update the `doc.md` checklist and preferences text to say the choice is remembered per
      browser and that the search reveal does not change it; verify no text still implies it resets.

## 3. Mods collapse

- [x] 3.1 Load the collapsed group and mod sets when the mods page starts and save after each
      toggle; verify by collapsing one group and one mod, reloading, and seeing both still collapsed,
      while a browser with no stored state still starts fully expanded.
- [x] 3.2 Update the `doc.md` mods page and preferences text, replacing "everything starts expanded
      and the state resets on reload" with the remembered behavior; verify the two cookie names and
      defaults match the code.

## 4. Integration check

- [x] 4.1 Run `dotnet build "Division 2 Item Tracker.slnx"` (0 warnings) and
      `dotnet test "Division 2 Item Tracker.slnx"` (all tests passing), search the docs for a stale
      "resets on reload" claim, and run `openspec validate --all`.

## Workflow follow-up

- Archive the change after the project's review requirements are satisfied.
