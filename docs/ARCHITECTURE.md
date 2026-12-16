# Architecture

## Layers

```
┌─────────────────────────────────────────────┐
│ QrTool.WinForms (net10.0-windows)           │
│ - FormMain + ContentEditor: input, colors,  │
│   ECC, logo, preview, export, clipboard     │
│ - ReaderForm: file/drop/paste + results     │
│ - Converts PNG bytes ↔ System.Drawing.Bitmap│
└──────────────────┬──────────────────────────┘
                   │ ProjectReference
┌──────────────────▼──────────────────────────┐
│ QrTool.Core (net10.0, no UI)                │
│ - IQrGenerator / QrGenerator                │
│ - IQrPngExporter / QrPngExporter            │
│ - IQrSvgExporter / QrSvgExporter            │
│ - IQrReader / QrReader                      │
│ - QrOptions, QrLogoOptions                  │
│ - QrGenerationResult, QrReadResult          │
│ - Payloads/* (URL, Wi-Fi, email, phone,     │
│   SMS, geo, vCard)                          │
│ - Imaging/LogoCompositor (SkiaSharp)        │
└──────────────────┬──────────────────────────┘
                   │ NuGet
┌──────────────────▼──────────────────────────┐
│ QRCoder (PNG + SVG generation)              │
│ ZXing.Net + SkiaSharp (multi-code decoding) │
└─────────────────────────────────────────────┘
```

Two front ends share the same Core: the shipped WinForms app and the Avalonia desktop app
(`QrTool.Avalonia`). The Avalonia app mirrors the full generator and reader UIs and reuses
generation, export, and reading without Core changes.

## Rules

- `QrTool.Core` has no reference to Windows Forms or `System.Drawing`.
- Images cross the Core boundary as PNG `byte[]`; the WinForms layer converts them to
  `System.Drawing.Bitmap`, and the Avalonia layer converts them to `Avalonia.Media.Imaging.Bitmap`.
- The Avalonia head explicitly references SkiaSharp 4.159.0 and
  `SkiaSharp.NativeAssets.Linux` 4.159.0. Without the Linux native package, Avalonia.Skia's
  transitive 3.119.4 library is published and SkiaSharp rejects it at runtime.
- Generation parameters come from the form: 25 pixels per module, the selected error-correction
  level, the selected colors, and a quiet zone.
- With a logo, Core forces error correction to H, clamps the logo side to 10–25% of the QR side,
  keeps the logo aspect ratio, and draws optional rounded padding in the configured light color.
  After compositing, it decodes the result with `QrReader`; failures retry 2 percentage points
  smaller down to 10%, then fall back to the logo-free QR with `LogoApplied = false` and a warning.
  `QrGenerationResult` exposes `Png`, `LogoApplied`, `FinalLogoPercent`, and `Warning`.
- Without a logo, `GeneratePng` uses the requested error-correction level and preserves the
  pre-Phase-7 output behavior.
- `QrPngExporter` produces exact 256/512/1024/2048-pixel PNGs. It rounds `target / moduleCount`
  down to an integer pixels-per-module value, renders at that scale, and centers the result on a
  square in the configured light color. Extra leftover space becomes quiet zone, never resampling.
- `QrSvgExporter` uses QRCoder's `SvgQRCode`. With a logo it forces H, clamps the logo size, and
  embeds the PNG bytes as a base64 `xlink:href` `<image>`, so the SVG is self-contained and valid XML.
- `QrReader.Read` uses ZXing's `DecodeMultiple`, so one image can return several `QrReadResult`
  rows; each row carries the decoded text and barcode format.
- Structured content lives in `QrTool.Core.Payloads` as `IQrPayload` implementations. They own
  validation, escaping, and the exact QR string; the WinForms layer only collects fields and calls
  `ToContent()`. Free text remains the `TextPayload` case of the same editor.

## Forms and controls

`FormMain` is the generator window; `ReaderForm` is opened from its header. Standard dialogs
(color, open-file, save-file) are the only modal dialogs.

| Area | Controls | Purpose |
|---|---|---|
| Header | `lblTitle`, `flpLanguage`, `lblLanguage`, `cmbLanguage`, `btnReadQr` | Application title, language selector (English/العربية), and the reader-screen opener. |
| Input | `lblContent`, `contentEditor` | `ContentEditor` selects the content type (text, URL, Wi-Fi, email, phone, SMS, geo, vCard), shows only that type's fields, validates them live, and builds the exact payload string. |
| Error correction | `grpErrorCorrection`, `rdoEccL/M/Q/H` | Selects the QR error-correction level. |
| Foreground color | `grpForeground`, `rdoForegroundBlack/White/Custom` | Selects the module color; "custom" opens `ColorDialog`. |
| Background color | `grpBackground`, `rdoBackgroundWhite/Black/Custom` | Selects the light-module color; "custom" opens `ColorDialog`. |
| Logo | `grpLogo`, `picLogoPreview`, `btnChooseLogo`, `btnRemoveLogo`, `trkLogoSize`, `lblLogoSize`, `lblLogoHint` | Choose/remove a PNG logo, show a thumbnail, select 10–25% size, and display the H-level/readability note. |
| Preview | `lblPreview`, `picQrPreview` | Shows the generated QR at 25 px/module (`SizeMode = Zoom`). |
| Export | `flpExport`, `lblExportSize`, `cmbExportSize`, `btnExportSvg`, `btnCopy` | Exact PNG size (256/512/1024/2048), SVG export, and copy-preview-to-clipboard. |
| Actions | `flpActions`, `btnGenerate`, `btnSave`, `btnClose` | Generate, export PNG, close. |
| Status | `lblStatus` | Ready/success/error messages. |

`ReaderForm` decodes images from a file, a drag-and-drop, or the clipboard.

| Area | Controls | Purpose |
|---|---|---|
| Header | `lblReaderTitle`, `lblReaderHint` | Title and drop/paste hint. |
| Actions | `flpReaderActions`, `btnOpenImage`, `btnPasteImage`, `btnClearResults`, `btnReaderClose` | Open, paste (Ctrl+V), clear, close. |
| Image | `grpReaderImage`, `pnlReaderImage`, `picReaderPreview`, `lblDropHint` | Drag-and-drop target and preview. |
| Results | `grpReaderResults`, `dgvReaderResults`, `colReaderText`, `colReaderFormat`, `colReaderCopy` | One row per decoded QR code, with a per-row copy button. |
| Status | `lblReaderStatus` | Ready/read/warning messages. |

Layout uses docked `TableLayoutPanel`/`FlowLayoutPanel` containers, a 46/54 split, a
`MinimumSize` of 940×700, and `AutoScaleMode = Dpi`. DPI awareness is set to `SystemAware` in
the project file and applied by `ApplicationConfiguration.Initialize()`.

### Avalonia desktop

`MainWindow` uses a two-column grid: the left column scrolls through content, ECC, and color
settings; the right column holds the preview, logo, export, and action areas. `MainViewModel`
owns all state and exposes `PreviewInvalidated`; the window debounces that event for 350 ms and
regenerates silently, while Generate (`Ctrl+Enter`) validates and reports. `Ctrl+S` exports PNG.

| Area | Controls | Purpose |
|---|---|---|
| Header | title/subtitle | Product name and "full generator" subtitle. |
| Content | content-type `ComboBox`; text, URL, Wi-Fi, email, phone, SMS, geo, and vCard field panels | Only the selected panel is visible; `PayloadBuilder` mirrors the WinForms validation and escaping. |
| Error correction | ECC radio group | L/M/Q/H; disabled while a logo is selected because Core forces H. |
| Colors | foreground/background preset radios, custom-color buttons, swatches | Custom colors use the self-contained RGB/hex `ColorPickerWindow`; WCAG 3:1 contrast is checked. |
| Preview | `Image` bound to `Preview` | Live QR preview generated at 25 px/module. |
| Logo | choose/remove buttons, thumbnail, 10–25% slider | PNG/JPEG/BMP/GIF/WebP picker; Core clamps, decodes, and falls back with a warning. |
| Export | size `ComboBox` (256/512/1024/2048), PNG/SVG buttons, copy image | Exact PNG and self-contained SVG; clipboard receives a fresh bitmap. |
| Actions | Generate, Close | Manual validation and window close. |
| Status | status line and validation message | Ready/success/error/warning text with a gold warning color. |

`App.axaml` uses `Fluent2Theme` only; the custom color dialog avoids an extra theme package.
Avalonia source is nullable-enabled, and old preview/logos are disposed on replacement or close.

`ReaderWindow` mirrors `ReaderForm` and opens from the generator header as a modal dialog.
`ReaderViewModel` calls `QrReader.Read`, keeps the preview bitmap, and maps every `QrReadResult`
to a `ReaderResultItem`. The window accepts PNG/JPEG/BMP/GIF/WebP through the native picker,
drag-and-drop, or clipboard paste; Ctrl+O opens, Ctrl+V pastes, and Esc closes. The result list
shows the decoded text and format with a per-row Copy button, and Clear resets the preview,
results, and status. Unsupported or unreadable images produce a warning status without closing
the window. Preview bitmaps are disposed on replacement, clear, and close.

## Localization and accessibility

### WinForms

- `Resources/Strings.resx` (English, neutral) and `Resources/Strings.ar.resx` (Arabic satellite)
  hold every user-visible string. `Loc.T(key)` resolves it, `Loc.Format(key, args)` handles
  placeholders, and `Loc.Language` is `en` or `ar`.
- `Loc.ApplyDirection` sets `RightToLeft`/`RightToLeftLayout` on forms and `RightToLeft` on the
  content editor. Flow panels stay `LeftToRight`; WinForms mirrors them automatically under an RTL
  parent, which avoids the double reversal caused by setting both.
- The header language selector saves the choice through `AppSettingsStore` to
  `%AppData%/QrTool/settings.json`. `Program.Main` loads it before creating the form and recreates
  the form when `FormMain.LanguageChangeRequested` is set. Missing/corrupt settings fall back to
  the system UI language (Arabic or English).
- `Loc.ApplyAccessibility` gives interactive controls an explicit `AccessibleName` (their text
  without the `&` mnemonic, or an explicit designer value) and an `AccessibleDescription`. All
  push buttons carry `&` access keys in both languages.
- `UiHelpers.ContrastRatio` implements the WCAG relative-luminance formula; a foreground/background
  ratio below 3.0 raises a localized warning because scanning may fail. Fixed theme colors use
  white/gainsboro on SeaGreen; large titles meet the large-text threshold.

### Avalonia

- The Avalonia project has its own `Resources/Strings.resx` + `Strings.ar.resx` (177 keys each,
  parity checked). `Services/Loc.cs` exposes `T`/`Format`, sets `en`/`ar`, and copies every string
  into `Application.Resources` so `DynamicResource` bindings update when the language changes.
  `Loc.ApplyDirection` sets `FlowDirection` on the main, reader, and color-picker windows.
- `Services/AppSettingsStore.cs` reads and writes the same `%AppData%/QrTool/settings.json`
  `Language` property as WinForms, so both front ends share one preference. `App` loads it before
  constructing `MainWindow`; missing, corrupt, or unknown values fall back to the system UI
  language.
- The header selector calls `Loc.SetLanguage`, rewrites application resources, updates direction,
  and calls `MainViewModel.RefreshLocalization`. Combo choices use stable `LocalizedOption`
  instances so updating their `Label` does not reset `SelectedKindIndex`/`WifiSecurityIndex`.
  Status and validation messages are localized when generated; `RefreshLocalization` revalidates
  and returns the status line to Ready. The QR preview, color hex field, and numeric values stay
  `LeftToRight`.
- Explicit `AutomationProperties.Name` values cover text fields, combos, ECC radios, sliders,
  previews, results, status/validation, and the color preview. Button names derive from visible
  content so they follow live language changes. `Loc.ApplyAccessibility` refreshes the shared
  localized help text on interactive controls, and status/validation use polite live regions.
- `ReaderWindow` and `ColorPickerWindow` use the same resources for titles, actions, hints,
  shortcuts, and errors, so they open fully translated and mirrored after a language change.

## UI conventions

- Event handlers only read controls, call Core, and update the preview/status.
- `ContentEditor` owns the dynamic type panel and live validation; `FormMain` asks it for an
  `IQrPayload` and never formats payloads itself.
- Non-UI helpers (`ToHex`, bitmap creation, safe file names, clipboard writes, friendly error
  text) live in `UiHelpers.cs`. Clipboard writes retry twice because another process can hold
  the clipboard briefly.
- Old preview images are disposed before replacement; streams and dialogs use `using`.
- `Nullable` remains disabled in the WinForms project: enabling it would require broad
  annotations across generated designer code, which is outside this phase.
- Reading is synchronous and local; drag-and-drop ignores non-image files with a status message
  instead of throwing. There is no camera or long-running decode path yet, so no background task
  is needed.

## Build, CI, and release

- The default client is Avalonia on .NET 10. Both clients share Core. WinForms is maintained for compatibility and critical fixes on Windows.
- The Avalonia editor invalidates old images immediately, then waits 350 ms before regenerating. A fixed preview and export area sits beside the scrolling settings. The reader and generator use the same light theme.
- CI builds and tests the solution on Windows, tests Core and Avalonia on Linux, and publishes and exercises self-contained binaries on Windows, Linux and Apple silicon. The smoke path exercises generation, decoding and export without opening a window.
- A version tag such as `v1.0.0` builds four desktop ZIPs (Windows x64, Linux x64 and both macOS architectures) and a classic Windows x64 ZIP. The Intel Mac binary is cross-published. Only the final job gets release write permission. The reusable installers workflow builds per-user Windows setup and Debian and Fedora packages from the tested archives. It checks installation and removal on each platform. The release job attaches the archives, installers, SHA-256 checksums and matching changelog entry.
- `.github/dependabot.yml` opens grouped weekly pull requests for NuGet and GitHub Actions updates.
- No `global.json` is committed; CI uses the latest `10.0.x` SDK line, matching the project's
  target framework.

## Solution layout

```
QrTool.sln
.github/
  workflows/ci.yml      Test and publish across desktop platforms
  workflows/release.yml Self-contained single-file release from v* tags
  dependabot.yml        Weekly NuGet and Actions updates
docs/
  ARCHITECTURE.md       This document
  DECISIONS.md          Key decisions and their consequences
  AUDIT.md              Baseline audit from Phase 1
  images/               README screenshots
markdown/               Modernization plan and progress tracker
src/
  QrTool.Core/          UI-free class library
  QrTool.WinForms/      Windows Forms application (assembly name unchanged)
  QrTool.Avalonia/      Avalonia desktop application (net10.0, generator + reader parity)
tests/
  QrTool.Core.Tests/    xUnit tests for the core library and resources
  QrTool.Avalonia.Tests/ xUnit tests for payloads, helpers, and the reader view model
README.md               English README
README.ar.md            Arabic README
CHANGELOG.md            Keep a Changelog history, starting at 1.0.0
```
