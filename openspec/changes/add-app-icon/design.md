# Design

## Context

`App.razor` references `wwwroot/favicon.png` (32×32 PNG), and `wwwroot/icon-192.png` (192×192) is
present but unreferenced. Both are the framework template's stock images. The csproj sets no
`ApplicationIcon`, and there is no logo in the layout.

## Goals / Non-Goals

**Goals:**

- A mark that reads as "The Division 2 item checklist" at 16–32 px in a browser tab.
- Crisp rendering on high-density displays and a usable home-screen shortcut.
- Correct content type for every icon URL the document references.

**Non-Goals:**

- A full brand system, splash screens, or a Windows executable icon.
- Changing layout, navigation, or any C# behavior.

## Decisions

### Checklist mark on a shield, no text

A rounded shield carries the Division-2 association, and two ticked rows inside it carry the
checklist function. The black field, white circular badge, and orange accent (`#fd6a0c`) are drawn
from the Division wiki's SHD mark, so the icon reads as both Division and checklist. No letters,
because two-letter marks are unreadable at tab size and no language is preferred.

### Author one SVG source, then rasterise the fallbacks

The SVG is the source of truth: a handful of shapes, a flat background, and two accent colors that
stay legible on light and dark browser chrome. Browsers that accept SVG favicons get the scalable
file; the rest get a 32×32 PNG generated from the same SVG, and iOS gets a 180×180 PNG with an
opaque background because it ignores transparency.

Alternative: ship only PNGs. It works everywhere but needs several hand-maintained sizes and blurs
on high-density tabs.

### Reference the icons explicitly in the document head

`App.razor` gets `<link rel="icon" type="image/svg+xml">`, a `sizes="32x32"` PNG fallback, and
`rel="apple-touch-icon"`. The static-file middleware already maps `.svg` to `image/svg+xml`, so no
MIME configuration is needed. The template files are deleted once the new set is referenced.

## Risks / Trade-offs

- **SVG favicon ignored by an older browser** → the 32×32 PNG fallback applies.
- **A transparent touch icon on iOS** → the touch icon is exported with an opaque background.
- **The mark disappears against dark chrome** → the mark keeps a filled background shape, so it does
  not depend on the tab color.
