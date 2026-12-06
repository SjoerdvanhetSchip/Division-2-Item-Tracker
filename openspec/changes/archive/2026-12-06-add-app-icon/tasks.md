# Tasks

## 1. Icon assets

- [x] 1.1 Create the source mark as `wwwroot/favicon.svg`: a filled shield with two ticked checklist
      rows, no text, flat shapes, and colors that stay visible on light and dark browser chrome;
      verify it renders sharply at 16×16 and 32×32 in a browser preview.
- [x] 1.2 Export from that source a 32×32 `wwwroot/favicon.png` for browsers without SVG favicon
      support and an opaque 180×180 `wwwroot/apple-touch-icon.png`; verify each file has the
      intended pixel dimensions and that the touch icon has no transparent background.
- [x] 1.3 Remove the unreferenced template `wwwroot/icon-192.png` once the new icon set is in
      place; verify no source file, stylesheet, or document head still references the removed name.

## 2. Document head

- [x] 2.1 Update `App.razor` to reference the SVG favicon, the 32×32 PNG fallback, and the touch
      icon; verify the rendered document's head links point at existing files.
- [x] 2.2 Run the app and confirm the browser tab shows the new mark, the icon requests return 200
      with `image/svg+xml` and `image/png`, and no icon-related console errors appear.

## 3. Documentation

- [x] 3.1 Update the `wwwroot/` entry in `doc.md` and any `README.md` mention of the shell or
      assets to name the new icon files; verify every documented path exists.

## 4. Integration check

- [x] 4.1 Run `dotnet build "Division 2 Item Tracker.slnx"` (0 warnings) and `dotnet test "Division
      2 Item Tracker.slnx"` (all tests passing), and confirm no layout, navigation, or page
      behavior changed.

## Workflow follow-up

- Archive the change after the project's review requirements are satisfied.
