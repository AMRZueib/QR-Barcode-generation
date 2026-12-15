# PHASE 16 — AVALONIA LOCALIZATION, RTL, ACCESSIBILITY, SETTINGS

## Goal
Bring the Avalonia app to the same bilingual level as WinForms: English/Arabic UI strings, live
language switching, RTL layout, accessible names/help text, and a persisted language choice in
`%AppData%/QrTool/settings.json`.

This phase follows Phase 15 and keeps `QrTool.Core` and the WinForms app untouched.

## Scope
- `src/QrTool.Avalonia/Resources/Strings.resx` + `Strings.ar.resx` (English neutral, Arabic
  satellite) and `Services/Loc.cs`.
- `Services/AppSettingsStore.cs` sharing the WinForms settings file shape (language only).
- A header language selector in `MainWindow`, live resource swap, and `FlowDirection` updates for
  main/reader/color-picker windows.
- Localized generator/reader/color-picker text, status messages, validation messages, file-picker
  titles, and accessibility names.
- `tests/QrTool.Avalonia.Tests`: resource key parity, language switching, direction, formatting,
  and settings serialization.

## Out of scope
- Packaging, CI matrix, release notes (Phase 17).
- Translating third-party dialog chrome (the OS owns the native file picker).

## Steps
1. Add curated English/Arabic resource files and a `Loc` service that loads them through a
   `ResourceManager`, tracks `en`/`ar`, exposes `T`/`Format`, swaps `Application.Resources`
   entries for `DynamicResource`, and applies `FlowDirection`.
2. Add `AppSettingsStore` using the shared `%AppData%/QrTool/settings.json` language property.
3. Replace hardcoded XAML and code-behind strings with `DynamicResource`/`Loc.T`, add the language
   selector, and mirror layout in Arabic. Keep the QR preview, hex field, and numeric values LTR.
4. Localize view-model statuses, validation messages, reader statuses, and `UiHelpers` errors.
5. Add accessibility names to text fields, combos, sliders, preview images, and group controls;
   give interactive controls the shared help text.
6. Localize `ReaderWindow` and `ColorPickerWindow`, including their dialog titles and shortcuts.
7. Verify live switching (English ↔ العربية), persisted restart, RTL screenshots, and all existing
   generator/reader behavior.
8. Update `PROGRESS.md`/`ARCHITECTURE.md`, commit `feat: add Avalonia localization and settings`,
   tag `phase-16-done`.

## ACCEPTANCE CHECKS
- [x] Every visible Avalonia string comes from resources; English and Arabic key sets match.
- [x] The header selector switches language live without losing generator input.
- [x] Arabic sets RTL layout on the generator, reader, and color dialog; QR/preview/hex stay LTR.
- [x] Language choice persists across restarts; missing/corrupt settings fall back to the system
      language.
- [x] Interactive controls expose accessible names and the shared help text.
- [x] Release build 0/0; all tests pass; Windows smoke + `linux-x64` WSL smoke still pass.
- [x] No `QrTool.Core` or WinForms source file is changed.

## Result

- Added 177 English/Arabic keys covering the generator, reader, color dialog, statuses,
  validation, file pickers, and accessibility text. A parity test also rejects empty values.
- `Loc` loads the satellite assembly, publishes every string into `Application.Resources` for
  `DynamicResource`, and sets `FlowDirection` on each window. `AppSettingsStore` reads/writes the
  same `%AppData%/QrTool/settings.json` shape as WinForms and falls back to the system UI language.
- `LocalizedOption` keeps the content-type and Wi-Fi-security item instances stable, so a live
  language switch updates labels without clearing the selected index. The main input, preview,
  and color values survive the switch.
- Accessibility: explicit names on text fields, combos, ECC radios, sliders, previews, results,
  status/validation live regions, and color-preview controls; every interactive control gets the
  shared localized help text. Button names come from visible content so they follow the language.
- Verified Release build 0 warnings/0 errors; **90 Core + 55 Avalonia = 145 tests pass**.
- Windows smoke: 26 artifacts, `payloads=8 ecc=4 pngExports=14 svgExports=10 logo=applied
  sizes=256/512/1024/2048 readerCodes=2`.
- `linux-x64` publish + WSL2 Ubuntu 20.04 smoke: 26 artifacts, same PASS line.
- GUI: Arabic startup/RTL generator, live English→Arabic switch (content `Text`, selected index,
  input, preview preserved), Arabic reader (buttons, drop hint, results, shortcuts), and Arabic
  color dialog (RGB labels, mirrored sliders, LTR hex). Status/validation/language names verified
  through UI Automation; the stale English button name found during testing was fixed.
- No `QrTool.Core` or WinForms file changed.
