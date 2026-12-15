# PHASE 14 — AVALONIA GENERATOR PARITY

## Goal
Bring the Avalonia desktop app to feature parity with the WinForms generator: all eight payload
types, ECC selection, foreground/background colors, quiet zone, logo picker/size/warning, live
preview, exact PNG export (256/512/1024/2048), SVG export, and copy-preview-to-clipboard.

This phase file was written by the agent under the owner's 2026-12-12 delegation ("do it without
waiting for my confirmation"). It follows the Option A split proposed in
`docs/CROSS_PLATFORM_OPTIONS.md`.

## Prerequisites
Phase 13 is `DONE` with the Avalonia spike, Core reference, and SkiaSharp decision recorded.

## Scope
- `src/QrTool.Avalonia/`: models, payload builder, view models, views, color picker window, smoke
  coverage.
- `tests/QrTool.Avalonia.Tests/`: headless tests for the UI-independent payload and helper logic.
- `QrTool.sln`, `markdown/PROGRESS.md`, and `docs/ARCHITECTURE.md` notes.

## Out of scope
- Reader window (Phase 15), localization/RTL/accessibility/settings (Phase 16), packaging and CI
  matrix (Phase 17).
- Changing `QrTool.Core` or the WinForms app.
- Camera scanning.

## Steps
1. Add a self-contained RGB/hex color dialog (`ColorPickerWindow`) instead of taking a dependency on
   `Avalonia.Controls.ColorPicker`, whose Fluent theme does not run on the Fluent2 base theme.
2. Add `GeneratorContentKind`, `WifiSecurityChoice`, `PayloadInput`, and a pure `PayloadBuilder`
   that mirrors the WinForms `ContentEditor` validation and payload construction.
3. Rewrite `MainViewModel` with all input fields, payload validation, options creation, preview
   generation, logo state, color state, exact exports, status/warning state, and clipboard input.
4. Rebuild `MainWindow` with the full generator layout: content type selector, per-type fields,
   ECC, colors, quiet zone, logo group, preview, export size, actions, and status line. Keep a
   debounced live preview and Ctrl+Enter/Ctrl+S shortcuts. Add the RGB/hex `ColorPickerWindow`.
5. Extend `--smoke <directory>` to generate, read back, and export every payload type plus logo,
   custom colors, all ECC levels, and no-quiet-zone variants.
6. Add `tests/QrTool.Avalonia.Tests` for payload building, input detection, file-name safety,
   contrast detection, and hex conversion; add the project to the solution.
7. Verify: Release build 0 warnings/0 errors, full test suite, smoke mode, Windows GUI screenshot,
   and `linux-x64` publish + WSL smoke. Confirm the WinForms app and Core tests are unchanged.
8. Update `PROGRESS.md`/`ARCHITECTURE.md`, commit, and tag.

## ACCEPTANCE CHECKS
- [x] All eight content types can be entered, validated, generated, and decoded back exactly.
- [x] ECC L/M/Q/H, black/white/custom colors, quiet zone off, and the logo (10–25%, warning
      fallback) work through the Avalonia UI.
- [x] Live preview refreshes after input changes; Generate still validates and reports status.
- [x] Exact 256/512/1024/2048 PNG and SVG exports are produced; copy-image works.
- [x] `--smoke` covers all eight types and option variants, exits 0, and writes `spike-ok.txt`.
- [x] Release build has 0 warnings and 0 errors; all tests pass.
- [x] `linux-x64` publish succeeds and the published smoke run passes in WSL.
- [x] No `QrTool.Core` or WinForms source file is changed.

## RESULT (2026-12-12)
- Release build: 0 warnings, 0 errors.
- Tests: 90 Core + 30 Avalonia = 120 passed, 0 failed.
- Windows smoke: payloads=8, ecc=4, pngExports=14, svgExports=10, logo=applied,
  sizes=256/512/1024/2048.
- GUI: all eight type panels exercised by UI Automation, vCard filled and generated, custom color
  applied through the RGB/hex dialog, 1024×1024 PNG exported through the native save dialog,
  copy-image produced a 1025×1025 clipboard bitmap.
- Linux: `linux-x64` publish succeeded; the published `--smoke` run passed in WSL2 Ubuntu 20.04
  (25 artifacts).

## FINISH PROCEDURE
1. Commit: `feat: add Avalonia generator parity`. Tag: `phase-14-done`.
2. Continue to Phase 15 (the owner authorized continuous execution on 2026-12-12).
