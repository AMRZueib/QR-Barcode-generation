# PHASE 15 — AVALONIA READER PARITY

## Goal
Bring the Avalonia desktop app to feature parity with the WinForms reader: open an image, drag and
drop an image, paste an image from the clipboard, decode multiple QR codes, show a preview and a
result list with per-row copy, and expose clear/close actions and status messages.

This phase follows Phase 14's generator parity and keeps `QrTool.Core` and the WinForms app
untouched.

## Scope
- `src/QrTool.Avalonia/ViewModels/ReaderViewModel.cs`, `Models/ReaderResultItem.cs`,
  `Views/ReaderWindow.axaml`/`.axaml.cs`.
- A "Read QR..." button in the generator header that opens the reader modally.
- `--smoke` reader coverage: decode a generated multi-code image through the same Core path.
- `tests/QrTool.Avalonia.Tests`: image-extension validation and reader result mapping where the
  logic is UI-independent.

## Out of scope
- Localization/RTL/accessibility/settings (Phase 16) and packaging/CI/docs (Phase 17).
- Camera scanning and background decoding.

## Steps
1. Add `ReaderViewModel` with file loading, byte loading, preview replacement, multi-result
   collection, status/warning state, and clear/dispose.
2. Add `ReaderWindow` with the image drop/preview area, results list, per-row Copy, Open/Paste/
   Clear/Close actions, Ctrl+O/Ctrl+V shortcuts, and drag-and-drop.
3. Add the header button and open the reader as a modal dialog.
4. Extend `--smoke` to compose a two-QR image and assert that the Core reader returns both payloads.
5. Add tests for supported extensions and result-item mapping.
6. Verify Release 0/0, tests, Windows GUI (open, drop/paste, multi-result copy), and `linux-x64`
   publish + WSL smoke.
7. Update `PROGRESS.md`/`ARCHITECTURE.md`, commit `feat: add Avalonia reader parity`, tag
   `phase-15-done`.

## ACCEPTANCE CHECKS
- [x] The reader opens from the generator header and closes without affecting the generator.
- [x] Open, drag-and-drop, and paste load an image; invalid/unsupported input shows a friendly
      warning and does not crash.
- [x] Multiple QR codes produce one row per code; per-row Copy writes the exact text.
- [x] Clear removes the preview and results and resets the status.
- [x] `--smoke` decodes a composed two-QR image and still passes all generator checks.
- [x] Release build 0/0; all tests pass; `linux-x64` publish + WSL smoke pass.
- [x] No `QrTool.Core` or WinForms source file is changed.

## RESULT (2026-12-16)
- Release build: 0 warnings, 0 errors.
- Tests: 90 Core + 46 Avalonia = 136 passed, 0 failed.
- Reader UI: opened from the header; pasted a two-QR image from the clipboard and got
  `Results (2)` with one row per code. Per-row Copy put the exact text on the clipboard
  (code points checked, including the Arabic `مرحبا`), Clear reset the preview/results/status,
  and Close returned to the unchanged generator.
- Open path: the native picker opens with the PNG/JPG/JPEG/BMP/GIF/WebP filter; a real generated
  PNG was decoded through `ReaderViewModel.LoadImageFile` in the test suite. Drag-and-drop uses the
  same `LoadImageBytes` path and the same extension validation (code-reviewed; automated OLE drop
  injection was not available in this environment).
- Invalid bytes and unsupported extensions show warning statuses without throwing.
- Windows smoke: `payloads=8 ecc=4 pngExports=14 svgExports=10 logo=applied
  sizes=256/512/1024/2048 readerCodes=2`, exit 0.
- Linux: `linux-x64` publish succeeded; the published `--smoke` run passed in WSL2 Ubuntu 20.04
  (26 artifacts).

## FINISH PROCEDURE
1. Commit: `feat: add Avalonia reader parity`. Tag: `phase-15-done`.
2. Continue to Phase 16 (localization, RTL, accessibility, settings).
