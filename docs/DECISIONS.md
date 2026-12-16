# Decisions

This file records the architectural and product decisions made while modernizing the project.
Each entry states the context, the decision, and its practical consequences.

## D-01 — Modern .NET with SDK-style projects

**Context:** The original application targeted .NET Framework with a legacy project file,
`packages.config`, and checked-in NuGet folders.

**Decision:** Move both projects to SDK-style project files on .NET 10. The application targets
`net10.0-windows`; the core library targets `net10.0`.

**Consequences:** The build works with both `dotnet build` and Visual Studio MSBuild, packages are
restored with `PackageReference`, and the code runs on the current .NET runtime. The application
still requires Windows because it uses Windows Forms.

## D-02 — UI-free core library

**Context:** QR generation, export, and reading were embedded in the WinForms form, which made
them hard to test.

**Decision:** Put all generation/export/reading logic in `QrTool.Core`, with no reference to
Windows Forms or `System.Drawing`. Images cross the boundary as PNG `byte[]`.

**Consequences:** The core is unit-testable on any platform, the form only converts bytes to
`Bitmap` for display and saving, and future front ends can reuse the same core.

## D-03 — QRCoder for generation, ZXing.Net + SkiaSharp for reading

**Context:** The legacy project used the abandoned `Gma.QrCodeNet` and an ImageSharp binding.

**Decision:** Generate QR codes with QRCoder (PNG and SVG support), decode with ZXing.Net through
its SkiaSharp binding, and use SkiaSharp for logo compositing.

**Consequences:** All three libraries are actively maintained and compatible with modern .NET.
QRCoder supplies both raster and vector output without custom encoders, and ZXing supports
multiple codes per image.

## D-04 — Logo rules and forced level H

**Context:** A center logo covers QR modules and can make a code unreadable.

**Decision:** When a logo is present, force error correction to H, clamp the logo side to 10–25% of
the QR side (default 18%), keep the logo aspect ratio, and draw rounded padding in the configured
light color. After compositing, decode the result with the core reader; retry 2 percentage points
smaller down to 10%, then fall back to a logo-free code with `LogoApplied = false` and a warning.

**Consequences:** Users cannot silently produce an unreadable logo QR. Level-H correction is
mandatory with a logo even if another level was selected, because the higher redundancy is what
makes the covered modules recoverable. The extra decode pass costs a few milliseconds.

## D-05 — Exact PNG sizes with integer scaling

**Context:** Scaling a finished QR image to an arbitrary size blurs module edges and hurts scanning.

**Decision:** For the 256/512/1024/2048 presets, round `target / moduleCount` down to an integer
pixels-per-module value, render at that scale, and center the result on a square in the configured
light color. Export SVG through QRCoder's SVG writer, embedding any logo as a base64 `<image>`.

**Consequences:** PNG modules stay pixel-aligned and crisp, and the leftover space becomes extra
quiet zone rather than resampling blur. SVG files are self-contained and valid XML.

## D-06 — Separate reader window

**Context:** Reading QR codes was added after the main form had stabilized.

**Decision:** Add `ReaderForm` as a separate window opened from the main-form header instead of
restructuring `FormMain` around tabs or modes.

**Consequences:** The generator layout and tab order stay intact, the reader can grow independently,
and both windows share the same localization and accessibility helpers. ZXing's `DecodeMultiple`
returns every code found in the image.

## D-07 — Resource-based localization

**Context:** The interface started as Arabic-only with hard-coded strings.

**Decision:** Store every user-visible string in `Resources/Strings.resx` (English, neutral) and
`Resources/Strings.ar.resx` (Arabic satellite), resolved through `Loc.T` and `Loc.Format`. Do not
change the process culture; pass the selected culture explicitly to the resource manager.

**Consequences:** Switching languages does not affect formatting elsewhere in the process, both
files can be checked for key parity in tests, and adding a language is mostly a new `.resx` plus a
selector entry. The language choice is saved in `%AppData%/QrTool/settings.json`; the default follows
the Windows UI language. Changing the language saves the setting, closes the form, and lets
`Program.Main` recreate it in the new language.

## D-08 — RTL via form properties, not manual mirroring

**Context:** Manually reversing flow panels under an RTL parent produced double-mirrored layouts.

**Decision:** Set `RightToLeft` and `RightToLeftLayout` on the forms, but keep flow panels at
`LeftToRight` and let WinForms mirror them automatically.

**Consequences:** Arabic layouts mirror correctly without maintaining two flow directions. Custom
drawing and padding still need visual checks at the minimum window size.

## D-09 — Accessibility and color contrast checks

**Context:** Keyboard and screen-reader users need explicit metadata, and custom colors can make a
QR code unscannable.

**Decision:** Give interactive controls explicit `AccessibleName`/`AccessibleDescription` values,
add `&` access keys to every push button, keep a logical tab order, and compute the WCAG contrast
ratio for QR foreground/background colors. Warn below a ratio of 3.0.

**Consequences:** The UI is usable without a mouse and with assistive technology, and risky color
choices produce a localized warning instead of a silently broken code. Fixed theme colors were
chosen to keep text readable.

## D-10 — GitHub Actions for CI and releases

**Context:** The project is hosted on GitHub and has no external build server.

**Decision:** Run CI on `windows-latest` with the .NET 10 SDK for pushes and pull requests to
`main`; upload TRX test results as an artifact. Publish releases from `v*` tags as a self-contained
single-file `win-x64` build, zip it, and attach it to a GitHub Release with notes extracted from
`CHANGELOG.md`. Use Dependabot for weekly NuGet and GitHub Actions updates.

**Consequences:** Every change is built and tested on a clean Windows machine before merge.
Releases are reproducible from tags and require no .NET installation on the user's machine. The
first release, `v1.0.0`, is created by the owner after pushing the repository.

## D-11 — Semantic versioning

**Context:** The project had a `0.1.0` placeholder version and no release history.

**Decision:** Adopt Semantic Versioning and set the first stable version to `1.0.0`.

**Consequences:** Tags follow `vMAJOR.MINOR.PATCH`. The release workflow validates the tag format
and passes the version to MSBuild. Breaking changes require a major version bump.

## D-12 — Desktop distribution

Use Avalonia as the default client so Windows, Linux and macOS share an interface and a common QR engine. Keep the WinForms build for compatibility and critical fixes. There is no scheduled removal. Publish self-contained ZIPs to avoid requiring a separate runtime installation. Starting with 1.0.1, NSIS, DEB and RPM installers also ship for x64. Signing and notarization remain outside the current release.
