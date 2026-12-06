# Design

## Context

See `proposal.md` - Why. The artwork exists only as `wwwroot/favicon.svg` (772 bytes), a 32x32
`favicon.png`, and a 180x180 `apple-touch-icon.png`. There is no `.ico` file, and the csproj has no
`ApplicationIcon`, so the linker embeds the default .NET icon. The app is a console-hosted executable,
so the window and taskbar icon come from the executable itself.

## Goals / Non-Goals

**Goals:**

- A real multi-resolution Windows icon from the existing artwork.
- The same icon in Explorer, the taskbar, the window, and shortcuts.
- A reproducible, versioned icon file, not a generated one at build time.

**Non-Goals:**

- Redrawing the artwork or adding a designer.
- Installer, MSIX, or shortcut icons beyond what the executable provides.
- Changing the browser favicon.

## Decisions

### Build the ICO from the 180x180 PNG, commit the result

The SVG cannot be rasterized offline, and the 180x180 `apple-touch-icon.png` is the largest raster
source. The icon file gets downscaled entries for the standard sizes Windows asks for (16, 24, 32, 48,
64, 128) with a 256 entry as the ceiling; a 256 entry derived from 180px is upscaled, so the design
accepts slight softness at the largest Explorer view rather than shipping a fake crisp image. The ICO
is generated once with a small script and committed, so the build needs no image tooling.

Alternative rejected: generating the icon during the build. It would add a tool dependency for a
file that changes only when the artwork does.

### `ApplicationIcon` in the csproj

`<ApplicationIcon>app.ico</ApplicationIcon>` is the compiler's supported way to embed the icon in the
Win32 resources of the executable; no manifest or code is needed. The file lives next to the project
file, not under `wwwroot`, because it is a build asset rather than a web asset. The browser favicon
stays where it is.

### Verify against the built executable

The test is the built artifact: extract the associated icon from the produced exe
(`Icon.ExtractAssociatedIcon`) and compare it with the committed file, and confirm Explorer shows it.
A unit test on an embedded resource would not prove the linker used it.

## Risks / Trade-offs

- **Soft 256px entry** → the source is 180px; a future high-resolution artwork can regenerate the ICO
  with the same script.
- **The ICO is a binary in git** → it changes only with the artwork; the alternative (build-time
  generation) adds tooling to every build.
- **Antivirus and SmartScreen** → the icon does not affect signing; the hand-over guide already
  explains the warning.
