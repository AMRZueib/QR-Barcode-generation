# PROGRESS.md — State tracker (the agent updates this; do not delete rows)

For the subsequent desktop releases, Android migration, device testing and publication status, see the [Arabic project history](../docs/PROJECT-HISTORY.ar.md).

Allowed statuses: `TODO`, `IN_PROGRESS`, `DONE`, `BLOCKED`, `WAITING_OWNER`

| # | Phase | Status | Date | Commit / tag | Notes |
|---|---|---|---|---|---|
| 1 | Audit + baseline build | DONE | 2026-12-11 | phase-01-done | Baseline build OK (MSBuild + dotnet build, 0 warnings/errors); app launches; audit in `docs/AUDIT.md`. |
| 2 | Repo hygiene | DONE | 2026-12-11 | phase-02-done | Added standard repo files; `packages/` untracked; source untouched; build unchanged. |
| 3 | Modern .NET migration | DONE | 2026-12-11 | phase-03-done | SDK-style `net10.0-windows`; packages updated; smoke test (generate/save/decode, all ECC levels + logo) passed; GUI launches. |
| 4 | Extract Core library | DONE | 2026-12-11 | phase-04-done | Added UI-free `QrTool.Core` (`net10.0`); moved app to `src/QrTool.WinForms`; form now calls Core; smoke test passed. |
| 5 | Unit tests | DONE | 2026-12-11 | phase-05-done | Added `tests/QrTool.Core.Tests` (xUnit); 16 tests pass. Reader now throws `ArgumentException` for invalid image bytes (trivial fix). |
| 6 | UI cleanup | DONE | 2026-12-11 | phase-06-done | Meaningful control names, resizable TableLayoutPanel layout, DPI awareness, tab order/shortcuts, disposal and friendly errors verified; `Nullable` left disabled (noted). |
| 7 | Logo feature | DONE | 2026-12-11 | phase-07-done | Centered logo pipeline: forced H, 10–25% clamp, rounded padding, aspect ratio, decode self-check, warning fallback; UI picker/thumbnail/remove/size slider; 28 tests pass. |
| 8 | Content types | DONE | 2026-12-11 | phase-08-done | Added `IQrPayload` + text/URL/Wi-Fi/email/phone/SMS/geo/vCard 3.0 formats with escaping and validation; dynamic `ContentEditor` with live errors; 41 new tests (69 total) pass; all eight types decoded back exactly through the form; phone scan not tested (no phone available). |
| 9 | I/O improvements | DONE | 2026-12-11 | phase-09-done | Exact 256/512/1024/2048 PNG export (integer module scaling), SVG export with base64 logo, copy preview, `ReaderForm` (open/drop/paste/Ctrl+V, multi-QR table with per-row Copy), 88 tests pass. |
| 10 | Localization + accessibility | DONE | 2026-12-11 | phase-10-done | English/Arabic resources (145 keys, parity test), language selector persisted in `%AppData%/QrTool/settings.json`, RTL/LTR layout, accessible names/descriptions, button mnemonics, contrast warning; 90 tests pass. |
| 11 | CI + docs + release | DONE | 2026-12-11 | phase-11-done | GitHub Actions CI + tag-driven release + Dependabot; final English/Arabic READMEs with screenshots; ARCHITECTURE/DECISIONS; CHANGELOG 1.0.0; version 1.0.0; local self-contained publish starts and zips to one exe. |
| 12 | Cross-platform study | DONE | 2026-12-12 | phase-12-done | Docs-only `docs/CROSS_PLATFORM_OPTIONS.md`: Core dependency review + Linux probe pass; Avalonia 12.2.1 / MAUI 10.0.130 / Uno 7.0.65 compared with official sources; recommendation Avalonia desktop first; proposed Phase 13–17 split. No code/package changes. Owner delegated the choice; **Avalonia desktop selected**. |
| 13 | Avalonia desktop spike | DONE | 2026-12-12 | phase-13-done | Added `src/QrTool.Avalonia` (Avalonia 12.2.1, `net10.0`, MVVM) referencing Core; QR preview, exact 256 PNG + SVG export, `--smoke` mode. Kept SkiaSharp 4.159.0 and pinned `SkiaSharp.NativeAssets.Linux` 4.159.0 over Avalonia.Skia's 3.119.4. Release 0/0; Windows GUI + smoke pass; `linux-x64` publish + WSL smoke pass; 90 tests pass. |
| 14 | Avalonia generator parity | DONE | 2026-12-16 | phase-14-done | Full generator UI in Avalonia: 8 payload types, ECC, colors + custom RGB/hex dialog, quiet zone, logo picker/size, debounced live preview, exact 256/512/1024/2048 PNG, SVG, copy image, shortcuts, status/warnings. Added `tests/QrTool.Avalonia.Tests` (30 tests). Release 0/0; 120 tests pass; Windows smoke 8 payloads/4 ECC/14 PNG/10 SVG/logo; 1024 PNG exported and clipboard image verified; `linux-x64` publish + WSL smoke pass. Core/WinForms untouched. |
| 15 | Avalonia reader parity | DONE | 2026-12-16 | phase-15-done | `ReaderViewModel` + `ReaderWindow` opened from the generator header: file picker, drag-and-drop, clipboard paste, multi-QR result list, per-row Copy, Clear/Close, Ctrl+O/Ctrl+V/Esc, preview and warning states. `--smoke` now composes and decodes a two-QR image; 16 new tests (46 Avalonia, 136 total). Release 0/0; paste/copy (Arabic exact), clear, and close verified by UI Automation; `linux-x64` publish + WSL smoke pass (26 artifacts). Core/WinForms untouched. |
| 16 | Avalonia localization + settings | DONE | 2026-12-16 | phase-16-done | English/Arabic resources (177 keys, parity + empty-value tests), `Loc` for `DynamicResource`/direction, shared `%AppData%/QrTool/settings.json`, header language selector with live switching, `LocalizedOption` preserving selections, RTL generator/reader/color dialog, localized statuses/validation/errors/file pickers, accessible names + help text, status/validation live regions. 9 new tests (55 Avalonia, 145 total). Release 0/0; Arabic screenshots + live switch verified; Windows smoke 26 artifacts; `linux-x64` publish + WSL smoke pass. Core/WinForms untouched. |
| 17 | Desktop packaging and documentation | DONE | 2026-12-16 | phase-17-done | Four desktop builds, classic Windows archive, Windows and WSL smoke checks, bilingual documentation. |

## Environment (filled in Phase 1)

- OS: Windows 11 (10.0.26100), x64. .NET Framework 4.8.1 runtime (4.8.09221) and 4.7.2 targeting pack installed.
- `dotnet --list-sdks`: 10.0.403 [C:\Program Files\dotnet\sdk]
- Visual Studio / MSBuild available: Visual Studio 18 Enterprise; MSBuild 18.9.15 at `C:\Program Files\Microsoft Visual Studio\18\Enterprise\MSBuild\Current\Bin\MSBuild.exe`; `dotnet build` also succeeds.
- Git available: 2.56.0.windows.4
- Other runtimes: Microsoft.WindowsDesktop.App 6.0.36, 8.0.32/8.0.33, 9.0.21, 10.0.13/10.0.14.

## Open questions for the owner

None.

## Decisions made by the owner

- 2026-12-16 — MIT confirmed. Keep the usage reminder as a personal message.

- 2026-12-12 — Framework choice delegated to the agent ("do what you want; I want the right
  thing"). The agent selected **Avalonia desktop first** (Option A in
  `docs/CROSS_PLATFORM_OPTIONS.md`).

## Release screenshots

The English and Arabic guides use the corresponding `docs/images/avalonia-main-*.png` and `docs/images/avalonia-reader-*.png` captures.

## Suggested GitHub repository settings (owner, not applied)

- **Description:** `Modern .NET 10 QR code generator and reader for Windows, with logo support, exact-size export, and a bilingual English/Arabic UI.`
- **Topics:** `qr-code`, `qrcode-generator`, `qrcode-scanner`, `csharp`, `dotnet`, `winforms`, `barcode`
- **Website:** link to the latest release page.
- Enable GitHub Actions after pushing; the CI workflow runs on `main`.
- Merge the modernization work into `main`, then create the `v1.0.0` tag there. This phase does
  **not** create that tag; the release workflow publishes it.
- No Git remote is configured in the local working copy. Push the repository before creating the
  tag so the badge and release links resolve on GitHub.

## Session log (newest first)

- 2026-12-16 — Phase 17 and follow-up review. Verified five ZIPs, 147 tests and Windows/Linux smoke runs. Checked the desktop layout in Arabic and English at 1180×800 and 940×570. Fixed stale previews and Wi-Fi file names. Native macOS checks and release publication are separate from local validation.

- 2026-12-16 — Phase 16 complete. Localized the Avalonia app end to end with 177 English/Arabic
  keys and a `ResourceManager`-backed `Loc` that publishes strings to `Application.Resources` for
  `DynamicResource`, applies per-window `FlowDirection`, and exposes `T`/`Format`. Added an
  `AppSettingsStore` that shares `%AppData%/QrTool/settings.json` with WinForms and falls back to
  the system language when settings are missing, corrupt, or unknown. The header language selector
  switches live; stable `LocalizedOption` instances update labels without clearing the content-type
  or Wi-Fi security selection. Localized generator/reader/color-dialog text, statuses, validation,
  friendly errors, file-picker titles, and accessibility names/help text; added polite live regions
  for status and validation. Fixed a stale-accessible-name issue discovered during UI Automation by
  deriving button names from visible content instead of freezing them at startup. Added 9 tests
  (resource parity/emptiness, direction, payload/error localization, live label refresh, settings
  save/load/corrupt fallback). Verified Release 0/0, 90 Core + 55 Avalonia tests, Arabic/RTL
  generator + live English→Arabic switch with input preserved, Arabic reader and color dialog,
  Windows smoke (26 artifacts), and `linux-x64` publish + WSL2 smoke (26 artifacts). Core and
  WinForms source untouched.

- 2026-12-16 — Phase 15 complete. Added `ReaderViewModel`, `ReaderResultItem`, and `ReaderWindow`
  to the Avalonia app, opened modally from a new "Read QR..." header button. The reader supports
  the native file picker (PNG/JPG/JPEG/BMP/GIF/WebP), drag-and-drop, clipboard paste, a preview,
  one row per decoded QR code with per-row Copy, Clear/Close, Ctrl+O/Ctrl+V/Esc, and warning
  statuses for unsupported or unreadable input. `--smoke` composes a two-QR PNG and decodes it
  through Core. Added 16 reader tests. Verified Release 0/0, 90 Core + 46 Avalonia tests, Windows
  smoke (`readerCodes=2`), UI Automation paste of the two-QR image (`Results (2)`, exact copy
  including Arabic, clear, close), and `linux-x64` publish + WSL2 smoke (26 artifacts). Core and
  WinForms source untouched.

- 2026-12-16 — Phase 14 complete. Rebuilt the Avalonia app into a full generator: all eight payload
  types through `PayloadBuilder`, ECC L/M/Q/H, black/white/custom foreground and background, quiet
  zone, logo picker/size with fallback warning, debounced live preview, exact 256/512/1024/2048 PNG,
  SVG, copy image, Ctrl+Enter/Ctrl+S, validation/status/warning states. Added a self-contained
  RGB/hex `ColorPickerWindow` after the `Avalonia.Controls.ColorPicker` Fluent theme failed against
  Fluent2 (`SystemControlBackgroundBaseLowBrush` missing) and its Simple theme rendered unusably in
  dark mode. Added `tests/QrTool.Avalonia.Tests` (30 tests). Verified Release 0/0, 90 Core + 30
  Avalonia tests pass, Windows smoke (8 payloads, 4 ECC levels, 14 PNG, 10 SVG, logo applied, all
  four exact sizes), UI Automation across type panels, custom color flow, native save dialog
  (1024×1024 PNG), clipboard image (1025×1025), and `linux-x64` publish + WSL2 smoke (25 artifacts).
  Core and WinForms source untouched.

- 2026-12-12 — Phase 13 complete. Created `src/QrTool.Avalonia` (Avalonia 12.2.1 MVVM,
  `net10.0`) referencing Core. The window generates a QR at startup, previews it with an Avalonia
  `Bitmap`, and exports an exact 256×256 PNG or an SVG through `IStorageProvider`; a `--smoke`
  mode exercises the same Core path headlessly. Kept **SkiaSharp 4.159.0**. Avalonia.Skia 12.2.1
  pulls `SkiaSharp.NativeAssets.Linux` 3.119.4, which publishes a 119 native library that
  SkiaSharp 4 rejects; adding `SkiaSharp.NativeAssets.Linux` 4.159.0 directly fixed the Linux
  runtime. Verified: Release build 0 warnings/0 errors; Windows GUI opens and displays the QR
  (screenshot checked); smoke produced a 256×256 PNG and valid SVG on Windows and on WSL2 Ubuntu
  20.04; `linux-x64` framework-dependent publish succeeded and ran in WSL; all 90 Core tests pass;
  WinForms untouched.

- 2026-12-12 — Phase 12 complete, waiting for the owner. Wrote `docs/CROSS_PLATFORM_OPTIONS.md`
  (documentation only): reviewed Core's dependencies (targets `net10.0`; no `System.Windows`,
  `Microsoft.Win32`, `DllImport`, `Registry`, or `System.Drawing`), proved Core on Linux with an
  x64 WSL2 probe (Arabic/Latin round-trip, exact 256×256 PNG, SVG, 18% logo — all passed), and
  ran the 90-test suite on Linux (54 passed; 36 failed with `DllNotFoundException` for
  `libSkiaSharp.so` because the test project lacks `SkiaSharp.NativeAssets.Linux` — the probe
  that added that package passed). Compared Avalonia 12.2.1, .NET MAUI 10.0.130 (11.0.20 needs
  .NET 11), and Uno 7.0.65 on platforms, maturity, camera, effort, risk, and learning curve;
  recommended Avalonia desktop first; proposed a Phase 13–17 split and alternatives. Verified all
  35 source URLs return 200. Windows tests still 90/90. No project/package/source file changed;
  Phase 12 stays `WAITING_OWNER` until the owner picks an option.

- 2026-12-11 — Phase 11 complete. Added `.github/workflows/ci.yml` (restore → Release build →
  tests with TRX artifact on `windows-latest`), `.github/workflows/release.yml` (tag `v*` →
  validated version → self-contained single-file `win-x64` publish → zip without PDBs → release
  notes extracted from `CHANGELOG.md` → GitHub Release), and weekly Dependabot updates for NuGet
  and Actions. Verified all three YAML files with the `yaml` parser. Rewrote `README.md` and added
  `README.ar.md` with the same 14-heading structure, language links, CI/license/.NET badges,
  features, three real screenshots, install/build/usage/project/roadmap/contributing/license
  sections, and checked all 14 links in each file resolve. Added `docs/DECISIONS.md` (11 key
  decisions), updated `docs/ARCHITECTURE.md` with the build/CI/release pipeline and final
  structure, finalized `CHANGELOG.md` at `[1.0.0]` by phase, and set the app version to `1.0.0`.
  Local release command published a 124.9 MB exe that started successfully (window title
  `QR Code Generator`); the zip contains only that exe (51.2 MB), and release-note extraction
  produced the 63-line 1.0.0 section. Build 0 warnings/0 errors; 90 tests pass.

- 2026-12-11 — Phase 10 complete. Moved all user-visible strings (145 keys) into `Resources/Strings.resx` and `Strings.ar.resx` with a `Loc.T`/`Loc.Format` helper; added a parity test that fails on differing or empty keys. Added an English/العربية selector in the header, persisted to `%AppData%/QrTool/settings.json`, with the system UI language as the default and clean in-process form recreation on change. Arabic sets `RightToLeft`/`RightToLeftLayout`; flow panels stay LTR and are mirrored by WinForms, avoiding double reversal. Verified Arabic and English screenshots at 1000×760, 1400×900, and the 940×700 minimum with no clipping; switching ar→en and en→ar saves the choice and reloads the right strings. Added explicit accessible names/descriptions for 25 interactive controls per main form and 6 per reader, access keys on all 12 push buttons, and a WCAG 3:1 contrast warning for custom QR colors. Build 0 warnings/0 errors; 90 tests pass, including 2 resource tests.

- 2026-12-11 — Phase 9 complete. Added exact-size PNG export (256/512/1024/2048) using integer pixels-per-module and a centered light square, `IQrSvgExporter`/`QrSvgExporter` with QRCoder SVG and base64 `<image>` logos, copy-preview-to-clipboard, and a new `ReaderForm` with open-file, drag-and-drop, Ctrl+V paste, multi-QR results, and per-row Copy. Tests now total 88: 12 export-size/format cases, 6 SVG cases (valid XML, base64 logo, clamping, invalid input), and a composed two-QR image returning both codes. Manual smoke checks: export combo shows 256/512/1024/2048 and exact PNG dimensions; SVG test documents parse as XML and contain `data:image/png;base64,`; clipboard copy produced a decodable image; reader loaded a two-code PNG as 2 rows; dropping `not-an-image.txt` showed a friendly warning without crashing; Ctrl+V paste returned 2 rows; row Copy put the exact text on the clipboard. Phone/manual camera scan still not available.

- 2026-12-11 — Phase 8 complete. Added `QrTool.Core.Payloads` with `IQrPayload` and text/URL/Wi-Fi/email/phone/SMS/geo/vCard 3.0 records, including the specified escaping, invariant coordinates, validation exceptions, and CRLF vCards. Added a `ContentEditor` with a type combo, per-type field panels, live error label, and an output `IQrPayload`; free text remains the Text type. Moved the logo group under the preview so the content fields have room at the 940×700 minimum. Added 41 payload test cases (69 total, all pass), including exact formats, escaping, invalid input, Arabic vCards, and generate→read round-trips. The UI smoke run decoded all eight types back to their exact payloads, exercised invalid URL/email/geo/empty input, and generated a Wi-Fi QR with an 18% logo. Phone scan of Wi-Fi/vCard not tested (no phone available).
- 2026-12-11 — Phase 7 complete. Added `QrLogoOptions`/`QrGenerationResult`, extended `QrOptions` with an optional logo, and replaced the temporary Phase 4 compositor. With a logo, Core forces H, clamps the side to 10–25% (default 18%), preserves aspect ratio, draws rounded 8% padding in the configured color, and decodes the composed PNG; it retries 2 points smaller down to 10% and finally returns the logo-free QR with `LogoApplied=false` and a warning. The form now has a logo picker, thumbnail, remove button, 10–25% slider, and H/phone-test note; level-H radios are disabled while a logo is selected. Added 12 logo tests (28 total, all pass). Verified UI generation at 10/18/25%, remove, no-logo output, and the minimum window size; saved PNGs were read back with the Core reader because the app still has no reader screen.
- 2026-12-11 — Phase 6 complete. Renamed every control to a type-prefixed name and rebuilt `FormMain` with a resizable `TableLayoutPanel`/`FlowLayoutPanel` layout (46/54 split, 900×640 minimum, `SizeMode = Zoom`), DPI scaling and `SystemAware` high-DPI mode, logical tab order, `AcceptButton`/`CancelButton`, and `&`/Ctrl shortcuts. Moved non-UI helpers to `UiHelpers.cs`, disposed replaced preview images, kept friendly error messages, and documented the form/control inventory in `docs/ARCHITECTURE.md`. `Nullable` remains disabled because enabling it would touch generated designer code broadly. Release build and 16 tests pass; the smoke harness decoded all ECC levels and the logo case, and resizing to 1400×900 kept controls unclipped.
- 2026-12-11 — Phase 5 complete. Added the xUnit project `tests/QrTool.Core.Tests` with 16 tests covering text/URL/Arabic/emoji/long-text round-trips, all four ECC levels, custom and inverted colors, defaults, null/empty input, images without a QR, and corrupt image bytes. `dotnet test -c Release`: 16 passed, 0 failed, 0 skipped. Trivial production fix: `QrReader.Read` now wraps invalid image data in `ArgumentException` instead of leaking a SkiaSharp exception; documented in the tests.
- 2026-12-11 — Phase 4 complete. Created `QrTool.Core` (`net10.0`, no WinForms/System.Drawing) with `IQrGenerator`/`IQrReader`, QRCoder PNG generation, and ZXing + SkiaSharp decoding; moved the app to `src/QrTool.WinForms` and replaced the form's QRCoder/ZXing code with Core calls. Added `QrTool.sln` and `docs/ARCHITECTURE.md`. Release build: 0 warnings/0 errors. Smoke test: Core and form generated/saved QR PNGs for ECC L/M/Q/H plus custom colors and a center logo; the Core reader decoded all of them back to the original text. GUI launches from the new layout.
- 2026-12-11 — Phase 3 complete. Converted the app to an SDK-style project targeting `net10.0-windows` (.NET SDK 10.0.403), replaced `packages.config` with `PackageReference`, and removed `App.config`, `Properties/AssemblyInfo.cs`, and the empty settings files. Packages: QRCoder 1.9.0, ZXing.Net 0.16.11, ZXing.Net.Bindings.Windows.Compatibility 0.16.17, BarCode 2026.12.4, BitMiracle.LibTiff.NET 2.4.660, Newtonsoft.Json 13.0.4, System.Drawing.Common 11.0.1, System.Text.Encoding.CodePages 11.0.1. Dropped the abandoned `Gma.QrCodeNet` and the unused ImageSharp binding; the framework now supplies the old `System.*` support packages. Release build: 0 warnings/0 errors. Smoke test: generated and saved PNGs for ECC L/M/Q/H and with a center logo; ZXing decoded every one back to the original text. The GUI launches. The app has no reader UI, so reading was verified externally.
- 2026-12-11 — Phase 2 complete. Added `.gitignore`, `.gitattributes`, `.editorconfig`, `LICENSE` (MIT), `README.md`, `CHANGELOG.md`, `CONTRIBUTING.md`, and GitHub templates; stopped tracking `packages/`. Source files untouched; build still succeeds.
- 2026-12-11 — Phase 1 complete. Initialized Git and imported the original state (`2764d53`), created branch `modernize`, wrote `docs/AUDIT.md`, confirmed the baseline builds with MSBuild 18.9.15 and .NET SDK 10.0.403, and confirmed the app launches.
