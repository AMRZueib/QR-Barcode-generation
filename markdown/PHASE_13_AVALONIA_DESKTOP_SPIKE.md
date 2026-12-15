# PHASE 13 — AVALONIA DESKTOP SPIKE

## Goal
Prove that an Avalonia desktop front end can host `QrTool.Core` on .NET 10, display a generated
QR code, export an exact-size PNG and an SVG, and settle the SkiaSharp version question before
the full UI port.

This phase file was written by the agent under the owner's 2026-12-12 delegation ("do what you
want; I want the right thing"). It follows the Option A split proposed in
`docs/CROSS_PLATFORM_OPTIONS.md`.

## Prerequisites
Phase 12 is `DONE` with the **Avalonia desktop** decision recorded.

## Scope
- New project `src/QrTool.Avalonia/` (Avalonia 12.2.1, `net10.0`).
- `QrTool.sln`, `markdown/PROGRESS.md`, and a short architecture note if needed.

## Out of scope
- Full generator parity (Phase 14), reader (Phase 15), localization/RTL/accessibility (Phase 16),
  packaging/CI (Phase 17).
- Changing the WinForms app.
- Changing `QrTool.Core` unless the SkiaSharp fallback is required; such a change must be its own
  documented commit and all 90 tests must still pass.

## Steps
1. Create the Avalonia MVVM desktop project `src/QrTool.Avalonia` targeting `net10.0`, reference
   `QrTool.Core`, add `SkiaSharp` 4.159.0 explicitly, and add the project to `QrTool.sln` without
   touching the existing projects.
2. Build a minimal spike window: content text box, **Generate** button, QR preview, **Export PNG
   (256)** button, **Export SVG** button, and a status line. Use Avalonia `Bitmap` for the preview
   and `IStorageProvider` for save dialogs. Generate a default QR when the window opens.
3. Add a `--smoke <directory>` startup mode that exercises the same Core path without a window:
   generate Arabic + Latin content, export an exact 256×256 PNG and an SVG, verify the PNG
   dimensions, write `spike-ok.txt`, and exit 0.
4. Run: Release build with 0 warnings/0 errors, the smoke mode, the GUI on Windows (confirm the
   window opens), and a `linux-x64` publish (confirm it compiles; running a GUI is deferred to
   Phase 17).
5. Record the SkiaSharp decision. Preferred: keep Core at 4.159.0 and the Avalonia head explicitly
   references it. Fallback: align Core and the ZXing binding to 3.119.x, rerun everything, and
   document the change.
6. Update `PROGRESS.md` with the result and session log, commit, and tag.

## ACCEPTANCE CHECKS
- [ ] The Avalonia app launches on Windows and displays a generated QR code.
- [ ] `--smoke` exports a 256×256 PNG and a valid SVG and exits 0.
- [ ] Release build has 0 warnings and 0 errors.
- [ ] `linux-x64` publish succeeds.
- [ ] The existing WinForms app and 90 Core tests still pass unchanged.
- [ ] The SkiaSharp version decision is recorded.
- [ ] No WinForms project file or source file was changed.

## FINISH PROCEDURE
1. Commit: `feat: add Avalonia desktop spike`. Tag: `phase-13-done`.
2. Continue to Phase 14 (the owner authorized continuous execution on 2026-12-12).
