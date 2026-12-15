# Project Audit — QR-Barcode-generation

- **Date:** 2026-12-11
- **Repository:** local copy of `AMRZueib/QR-Barcode-generation`
- **Branch:** `modernize`
- **Baseline commit:** `2764d53` (`chore: import original project`)
- **Scope:** read-only audit. No source, project, resource, or package file was changed.

## Overview

The solution is a single Windows Forms desktop application written in C# on
**.NET Framework 4.7.2**. The UI is Arabic and right-to-left. Despite the repository name and the
master task description ("QR / barcode generator and reader"), this copy contains **only a QR code
generator**. There is no barcode (1D) generation code, no QR/barcode reading code, and no camera
code.

What the application does today:

- Accepts free text in a multiline text box.
- Generates a QR code with **QRCoder 1.4.3**.
- Lets the user choose the QR error-correction level (L/M/Q/H, shown as `0`/`1`/`2`/`3`).
- Lets the user choose foreground/background colors (black, white, or a custom color).
- Optionally draws a logo image in the center of the QR code.
- Shows a preview in a `PictureBox` and exports the result as a PNG file.

Hand-written application logic is very small: `FormMain.cs` is 162 lines (about 130 lines of real
logic) inside a 413-line generated designer file, plus the standard `Program.cs` entry point.

## Structure

### Solution and project

| Item | Value |
|---|---|
| Solution | `barcode Form.sln` (Visual Studio format 12.00, VS 17) |
| Projects | 1 — `barcode Form/barcode Form.csproj` |
| Project format | **Old-style MSBuild** (`ToolsVersion="15.0"`, `Microsoft.CSharp.targets`), not SDK-style |
| Target framework | `.NET Framework v4.7.2` (`<TargetFrameworkVersion>v4.7.2</TargetFrameworkVersion>`) |
| Package management | **`packages.config`** (no `PackageReference`) |
| Output type | `WinExe` (Windows Forms) |
| Assembly name | `برنامج توليد الباركود` (Arabic, non-ASCII) |
| Root namespace | `barcode_Form` |
| Platform | AnyCPU |
| Application icon | `QRlogo.ico` |
| Checked-in packages | `packages/` (353 files in the initial import, including binaries) |

### Every `.cs` file

Tags: **UI** = Windows Forms/UI logic, **QR-GEN** = QR generation, **READ** = QR/barcode
reading, **CAMERA** = camera access.

| File | Purpose | Tags |
|---|---|---|
| `barcode Form/FormMain.cs` | Main form logic: settings, QR generation, preview, PNG export, logo selection. | UI, QR-GEN |
| `barcode Form/FormMain.Designer.cs` | Generated layout for the single main form (all controls). | UI |
| `barcode Form/Program.cs` | Application entry point; enables visual styles and runs `FormMain`. | UI |
| `barcode Form/Properties/AssemblyInfo.cs` | Assembly metadata and version (`1.0.0.0`). | — |
| `barcode Form/Properties/Resources.Designer.cs` | Generated accessor for `Resources.resx` (only `Layer_12`). | — |
| `barcode Form/Properties/Settings.Designer.cs` | Generated, empty application settings class. | — |

No file contains QR/barcode **reading** or **camera** code.

### Other files

| File | Purpose |
|---|---|
| `barcode Form/FormMain.resx` | Form resources, including the embedded form icon. |
| `barcode Form/Properties/Resources.resx` | Embedded `Layer 12.png` (511×511 PNG used as the initial preview placeholder). |
| `barcode Form/Resources/Layer 12.png` | Preview background image. |
| `barcode Form/QRlogo.ico` | Application/form icon (512×512 ICO). |
| `barcode Form/App.config` | .NET Framework 4.7.2 startup and assembly binding redirects. |
| `barcode Form/packages.config` | 15 NuGet package entries. |
| `barcode Form/barcode Form.csproj.user` | Local IDE state (ignored by Git, not committed). |
| `README.md` | 5-line Arabic description; no build/run instructions. |
| `markdown/` | Modernization task, phase files, and progress tracker. |
| `packages/` | Restored/checked-in NuGet package folders. |

## Dependencies

### NuGet packages

"Used?" refers to code in this repository. Current stable versions were checked against the
NuGet.org flat-container API on 2026-12-11.

| Package | Version | Used? | Where / why | Latest stable | Notes |
|---|---|---|---|---|---|
| QRCoder | 1.4.3 | **Yes** | `FormMain.cs:20,51-72,82` | 1.9.0 | QR generation only; no 1D barcode support. |
| ZXing.Net | 0.16.8 | Type only | `FormMain.cs:9,17` (`BarcodeFormat` on an unused property) | 0.16.11 | Full 1D/2D reader and writer library, but no ZXing API is executed. |
| ZXing.Net.Bindings.ImageSharp.V2 | 0.16.14 | No | Unused binding for ZXing + ImageSharp | 0.16.20 | Brings SixLabors.ImageSharp. |
| BarCode (IronBarCode) | 2022.10.9871 | No | Unused | 2026.12.4 | Commercial licensing; adds a large dependency tree. |
| IronSoftware.System.Drawing | 2022.10.9851 | No | Dependency of IronBarCode | — | Not used directly. |
| Gma.QrCodeNet | 0.4.1.2 | No | Unused alternative QR generator | 0.4.1.2 | Abandoned; no newer release. |
| Newtonsoft.Json | 13.0.1 | No | Unused | 13.0.4 | — |
| BitMiracle.LibTiff.NET | 2.4.649 | No | Transitive of IronBarCode | 2.4.660 | — |
| SixLabors.ImageSharp | 2.1.3 | No | Transitive of ZXing.ImageSharp binding | 4.1.4 | 2.x is end-of-life; security review needed before shipping. |
| System.Buffers | 4.5.1 | No | Support dependency | — | — |
| System.Memory | 4.5.4 | No | Support dependency | — | — |
| System.Numerics.Vectors | 4.5.0 | No | Support dependency | — | — |
| System.Runtime.CompilerServices.Unsafe | 5.0.0 | No | Support dependency | — | Binding redirect in `App.config:9-11`. |
| System.Text.Encoding.CodePages | 5.0.0 | No | Support dependency | — | — |
| System.Drawing.Common | 6.0.0 | No direct use | Explicit reference/redirect | 11.0.1 | Binding redirect in `App.config:13-15`. |

**Framework/assembly references that are unused:** `PresentationCore`,
`PresentationFramework`, `WindowsBase`, `zxing.presentation`, `System.Deployment` (ClickOnce).
The project also carries ClickOnce/publish properties (`csproj:15-29`) and .NET Framework
bootstrapper packages (`csproj:163-174`) that are not needed by the application logic.

`dotnet list package --outdated --vulnerable` could not be used: the project uses
`packages.config` (the command only supports `PackageReference` projects), and the SDK rejects
combining `--outdated` with `--vulnerable`. Both switches were tried separately; the SDK reported
that the project uses `packages.config`.

### Generation / reading capability

| Library | Generation | Reading | 1D barcodes |
|---|---|---|---|
| QRCoder 1.4.3 (used) | QR codes only | No | **No** |
| ZXing.Net 0.16.8 (referenced, not executed) | Yes | Yes | **Yes** |
| IronBarCode (referenced, not executed) | Yes | Yes | **Yes** |
| Gma.QrCodeNet (referenced, not executed) | QR only | No | No |

Formats available in the referenced **ZXing.Net** assembly (`ZXing.BarcodeFormat`):
`AZTEC`, `CODABAR`, `CODE_39`, `CODE_93`, `CODE_128`, `DATA_MATRIX`, `EAN_8`, `EAN_13`, `ITF`,
`MAXICODE`, `PDF_417`, `QR_CODE`, `RSS_14`, `RSS_EXPANDED`, `UPC_A`, `UPC_E`, `All_1D`,
`UPC_EAN_EXTENSION`, `MSI`, `PLESSEY`, `IMB`, `PHARMA_CODE`.

Formats available in the referenced **IronBarCode** assembly (`IronBarCode.BarcodeEncoding`):
`Codabar`, `Code39`, `Code93`, `Code128`, `EAN8`, `EAN13`, `ITF`, `UPCA`, `UPCE`, `MSI`, `Plessey`,
`Databar`, `Rss14`, `PDF417`, `Aztec`, `DataMatrix`, `MaxiCode`, `QRCode`, `IntelligentMail`,
`PharmaCode` (plus aggregate values `All`, `AllOneDimensional`, `AllTwoDimensional`).

**None of these 1D capabilities is exposed or used by the current UI.**

## Features

### Screens

There is exactly **one** screen: `FormMain` (title `برنامج توليد الباركود`, 787×470 px,
`RightToLeft = Yes`, `RightToLeftLayout = true`).

### Implemented features

- Multiline text input (`textBox1`); leading/trailing whitespace is trimmed before generation.
- QR preview (`button2` → "معاينة الباركود") in a 282×263 `PictureBox`.
- PNG export (`button1` → "تصدير الباركود") through `SaveFileDialog` (PNG filter only).
- Error-correction level selection: radios labelled `0`–`3`, mapped to L/M/Q/H
  (`FormMain.cs:49-64`); default is `1` = M.
- Foreground color: black, white, or custom color dialog.
- Background color: black, white, or custom color dialog.
- Optional center logo (`checkBox1` → "إضافة لوغو") using a `logo.png` file.
- Logo replacement (`btnEditicon` → "تغيير اللوغو"): pick a PNG and copy it to `logo.png`.
- Arabic RTL UI and Arabic error messages.

### Not implemented

- No 1D barcode generation or format selection.
- No QR/barcode reading from images, screenshots, files, or camera.
- No content-type builders (URL, Wi-Fi, vCard, email, phone, SMS, geo).
- No clipboard integration, drag & drop, batch generation, or multi-code reading.
- No settings persistence (`Settings` is empty), no recent files, no localization resources.
- No tests, logging, telemetry, installer, CI, or release scripts.
- No About/Help screen, menus, or keyboard shortcuts.
- No built-in logo asset: the "add logo" option fails until the user chooses one.

### Important behavioral notes

- The logo path is the **relative** path `logo.png`, resolved against the process current working
  directory (`FormMain.cs:76,159`), not the executable folder or application data.
- The preview is updated as a side effect of generation (`FormMain.cs:84`), including when the
  export dialog is later cancelled.
- Export always creates a PNG-named file at 25 pixels per QR module; there is no size/quality
  option.
- A placeholder image (`Layer 12.png`) is shown before the first preview.
- The custom Arabic font `Al-Jazeera-Arabic-Bold` is referenced by the designer but is **not
  shipped** with the project. If it is not installed, Windows substitutes another font and the
  fixed-pixel layout may clip.

## Build result

Environment (recorded in `PROGRESS.md` as well):

- Windows 11, version 10.0.26100, x64.
- .NET SDK **10.0.403** (`C:\Program Files\dotnet\sdk`), MSBuild 18.9.15.
- Visual Studio **18 Enterprise** installed; MSBuild at
  `C:\Program Files\Microsoft Visual Studio\18\Enterprise\MSBuild\Current\Bin\MSBuild.exe`.
- .NET Framework 4.8.1 runtime (4.8.09221) installed, including the 4.7.2 targeting pack.
- Git **2.56.0.windows.4**.

### Commands and results

1. Baseline MSBuild build:
   `MSBuild.exe "barcode Form.sln" /p:Configuration=Debug`
   → **Build succeeded, 0 warnings, 0 errors.**
   Output: `barcode Form\bin\Debug\برنامج توليد الباركود.exe`.
2. SDK build:
   `dotnet build "barcode Form.sln"`
   → **Build succeeded, 0 warnings, 0 errors** (despite the old-style project format).
3. Launch test: the produced `.exe` was started and stayed running with the main window open
   (window title `برنامج توليد الباركود`); the process was then closed manually.
4. Tests: none exist in the repository.

The baseline **builds and runs on this machine**. No build blocker was found.

## Findings (by category)

### 1. Business logic inside form event handlers

- `FormMain.cs:25-65` — `SettingsQRcode()` reads control state and mutates form fields; UI and
  generation settings are coupled.
- `FormMain.cs:66-86` — `GeneretorQR()` performs QR generation, loads a logo from disk, and
  updates the preview (`pictureBox1.BackgroundImage`) in one method.
- `FormMain.cs:87-101` — export handler validates input, generates, opens a dialog, and writes
  the file.
- `FormMain.cs:103-112` — preview handler duplicates validation/generation.
- `FormMain.cs:146-168` — logo handler performs file I/O and copies images into the working
  directory.
- No UI-free service/core layer exists; QRCoder types are used directly inside the form.

### 2. Static/global mutable state

- `FormMain.cs:18-20` — mutable instance fields `forecolor`, `Backcolor`, `level`, changed from
  two places (`SettingsQRcode()` at 25-65 and the color `CheckedChanged` handlers at 114-144).
  The UI is therefore the source of truth for generation settings.
- `FormMain.cs:17` — public property `BarcodeFormat BacodeFormat` (typo "Bacode") is never
  assigned or read. Its default enum value is misleading.
- No static mutable state was found. `Program.cs` holds only the entry point.

### 3. Hard-coded strings, paths, magic numbers

- `FormMain.cs:76` — `new Bitmap("logo.png")`: hard-coded, CWD-relative path.
- `FormMain.cs:77` — `GetGraphic(25, forecolor, Backcolor, logo, 20, 0, true, null)`: magic
  numbers 25 (pixels/module), 20 (logo size %), 0 (logo border), `true` (quiet zones).
- `FormMain.cs:82` — `GetGraphic(25, forecolor, Backcolor, null)`: duplicated magic 25.
- `FormMain.cs:94` — hard-coded filter `"Png Image (.png)|*.png"`.
- `FormMain.cs:95` — default file name is the raw content text.
- `FormMain.cs:100,111,166` — hard-coded Arabic messages.
- `FormMain.cs:153-154` — hard-coded dialog title and PNG filter.
- `FormMain.Designer.cs:68,93,106,120,134,147,160,172,197,232,246,260,272,295,309,321,334,347`
  — hard-coded font family `"Al-Jazeera-Arabic-Bold"` and many fixed font sizes.
- `FormMain.Designer.cs:74,100,112,126,140,154,166,178,204,238,253,267,278,301,316,327,341,353,378`
  — all UI strings are hard-coded Arabic literals in the designer.
- `barcode Form.csproj:10` — non-ASCII assembly name; `FormMain.Designer.cs:378` — non-ASCII
  window title.
- `FormMain.Designer.cs:140,154,166,178` — ECC options labelled only `0`–`3`; the L/M/Q/H
  meaning is hidden in code (`FormMain.cs:49-64`).
- No constants class and no resource-based strings.

### 4. Resources not disposed

Verified with reflection against `QRCoder.dll` 1.4.3: `QRCodeGenerator`, `QRCodeData`, and
`QRCode` all implement `IDisposable`.

- `FormMain.cs:69` — `QRCodeGenerator` not disposed.
- `FormMain.cs:71` — `QRCodeData` not disposed.
- `FormMain.cs:72` — `QRCode` not disposed.
- `FormMain.cs:76` — logo `Bitmap` not disposed.
- `FormMain.cs:84` — replacing `pictureBox1.BackgroundImage` does not dispose the previous
  bitmap; the form never disposes the final background image either.
- `FormMain.cs:93,109` — the generated bitmap is held only through the picture box, with no
  ownership/disposal rule.
- `FormMain.cs:158` — the bitmap loaded from the chosen file is not disposed.
- `FormMain.cs:35,55,148` — dialogs are created locally/not in the `components` container; minor
  lifetime issue.
- Designer fonts are custom instances; they are not explicitly disposed (low impact, process
  lifetime).

### 5. Blocking calls on the UI thread

- `FormMain.cs:69-83` — QR generation runs synchronously in a click handler.
- `FormMain.cs:76` — logo file load is synchronous.
- `FormMain.cs:97` — PNG write is synchronous.
- `FormMain.cs:156-159` — open dialog plus image load/write are synchronous.
- No `async`/`await`, background worker, or cancellation exists.

### 6. Missing error handling and validation

- `FormMain.cs:70` — `string.Format(textBox1.Text)` treats user text as a format string. Any
  text containing `{` or `}` throws `FormatException` (and `string.Format` is unnecessary).
- `FormMain.cs:76` — `new Bitmap("logo.png")` is unguarded. Checking "add logo" without first
  choosing a logo crashes with `FileNotFoundException`/`ArgumentException`; no `logo.png` is
  shipped.
- `FormMain.cs:97` — `Bitmap.Save(...)` has no `try/catch`; I/O errors (locked file, invalid
  path, no permission) are unhandled.
- `FormMain.cs:95` — the default file name is arbitrary user content; it can contain newlines or
  characters invalid in file names.
- `FormMain.cs:71` — no payload-length validation; QRCoder throws `DataTooLongException` for
  oversized input, unhandled by the app.
- `FormMain.cs:146-168` — the only `try/catch` in the app; it catches all exceptions, writes only
  to `Debug`, and shows the raw exception message to the user. No logging.
- `FormMain.cs:114-128,130-144` — if the color dialog is cancelled, the "custom" radio stays
  checked while the previous color remains. The `else` branches force `Color.Black` even when the
  user selected "white" (later corrected by `SettingsQRcode()`), which is confusing and fragile.
- `FormMain.cs:49-64` — if no ECC radio is selected, the previous/field default level silently
  remains; there is no explicit default handling beyond the designer.
- No validation that foreground and background colors differ (for example, white-on-white
  produces an unreadable code).
- `FormMain.cs:89-90,105-106` — manual `TrimEnd`/`TrimStart` (equivalent to `Trim()`);
  duplicated validation logic in two handlers.

### 7. Bad control names

`FormMain.Designer.cs:393-417` declares: `button1`, `button2`, `textBox1`, `label1`–`label4`,
`checkBox1`, `pictureBox1`, `panel1`–`panel3`, `RBlevel0`–`RBlevel3`,
`RBForeColorinfo`/`RBForeColorBlack`/`RBForeColorWhite`,
`RBBackColorinfo`/`RBBackColorBlack`/`RBBackColorWhite`, `btnEditicon`.
Names do not describe purpose, and the event handlers (`Button1_Click`, `Button2_Click`) inherit
the same weakness.

### 8. UI problems

- `FormMain.Designer.cs:362` — fixed `ClientSize` 787×470; no `MinimumSize`/`MaximumSize`.
- Most controls use `Anchor = None` with fixed pixel locations/sizes:
  `65, 81, 91, 104, 117, 183, 195` (buttons, text box, labels, check box, picture box); `panel1`,
  `panel2`, `panel3`, and `btnEditicon` have no anchor at all (`212-216, 225-228, 288-291,
  346-352`). There is no `Dock`, `TableLayoutPanel`, or `FlowLayoutPanel`; the form does not
  adapt when resized.
- `FormMain.Designer.cs:359-360` — `AutoScaleDimensions = 6F, 13F` with `AutoScaleMode.Font`
  while a custom font is used; scaling depends entirely on the font being present.
- No `app.manifest` and no DPI-awareness configuration. .NET Framework Windows Forms defaults
  to DPI-unaware, so the fixed layout is bitmap-scaled (blurry) at >100% DPI.
- Duplicated/incoherent tab indexes: `1` at 73 and 125; `2` at 87; `3` at 99, 203, 266, 315;
  `4` at 111; `5` at 139, 152, 165, 177, 237, 251, 274, 300, 325, 339; `6` at 216, 227, 290;
  `7` at 352. Keyboard navigation was not designed.
- Mixed RTL handling: the form sets `RightToLeft`/`RightToLeftLayout` (375-376), and labels 1-4
  set `RightToLeft = Yes` (97, 201, 264, 313), while other controls rely on inheritance and
  manual pixel positions.
- Layout inconsistency: `panel3` starts at X=12 and is 459 px wide, while `panel1`/`panel2` start
  at X=19 and are 452 px wide (`FormMain.Designer.cs:213-215, 224-226, 287-289`).
- Buttons use `TextAlign = TopCenter` (`75,127`), which can clip text vertically.
- No accessibility metadata (`AccessibleName`, `AccessibleDescription`), no access keys, and
  labels are not associated with the text box.
- Color/ECC groups are only visually grouped by `Panel`; no explanatory labels for the ECC
  levels.
- Preview uses `BackgroundImage` with `Zoom` (`184-185`) rather than `Image`; the placeholder
  image is also a background, so image ownership is implicit.

### 9. Dead code, unused references, and project leftovers

- Unused `using` directives: `FormMain.cs:1,6,7,9`; `Program.cs:2-4`.
- Unused public property `FormMain.cs:17` (`BacodeFormat`, never assigned/read).
- Unused package references and WPF/ClickOnce references in `barcode Form.csproj:55-117`;
  `zxing.presentation` at 115-117; `System.Deployment` at 103; ClickOnce publish properties at
  15-29; bootstrapper entries at 163-174.
- `barcode Form.csproj:156-161` lists files that do not exist in the repository: `logo.ico`,
  `Resources\Layer 0.png`, `Resources\logo2.png`,
  `Resources\green-curve-frame-template-vector_53876-144370.jpg`.
- `Properties/Settings.settings` defines no settings; the generated `Settings` class is unused.
- `App.config` contains only startup and binding redirects.
- Old package versions (see dependency table); `Gma.QrCodeNet`, `IronBarCode`, ZXing bindings,
  and JSON/TIFF libraries add weight without being used.

### 10. Repository / build hygiene

- The folder was **not a Git repository**; it was initialized during this phase, the original
  state was committed as `2764d53`, and branch `modernize` was created.
- Only a temporary `.gitignore` exists (`bin/`, `obj/`, `.vs/`, `*.user`). There is no license,
  no CI, no test project, no docs folder before this audit, and the README has no build/run
  instructions.
- `barcode Form.csproj.user` exists on disk (correctly ignored, not committed).
- NuGet `packages/` binaries are checked in (353 files). This bloats the repository and mixes
  sources with third-party binaries.
- The assembly and executable have an Arabic name with spaces; this works, but complicates
  command-line automation and packaging.
- `.NET Framework 4.7.2` is a legacy, out-of-support target; the machine has 4.8.1 installed.

## Risks

1. **Regression risk without a safety net.** All logic lives in one form; there are no tests.
   Any extraction/migration must preserve subtle behavior (trimming, defaults, dialog flow).
2. **Missing logo asset / CWD dependency.** The logo feature fails out of the box and depends on
   where the process was started. Users can lose or overwrite a `logo.png` in unexpected places.
3. **Crash paths on normal input.** Text containing braces (`string.Format`), oversized payloads,
   missing `logo.png`, and file-write failures can crash the app or show raw exception text.
4. **Unreadable QR codes.** No color-contrast validation; white-on-white or low-contrast
   combinations are allowed.
5. **Legacy platform.** .NET Framework 4.7.2 is out of support; the old-style project and
   `packages.config` complicate modern tooling and CI.
6. **Dependency risk and licensing.** Most referenced packages are unused; IronBarCode is
   commercial; ImageSharp 2.1.3 is end-of-life; QRCoder 1.4.3 is far behind 1.9.0. Keeping
   unused packages increases attack surface and repository size.
7. **UI scalability/DPI.** Fixed pixel layout, no DPI awareness, missing custom font, and
   duplicated tab indexes will produce clipping, blurriness, or awkward keyboard navigation on
   many machines.
8. **Scope mismatch.** The repository/task describes a QR **and barcode reader**, but this copy
   has no reader or 1D generation. Later phases that assume reading/camera features will need
   those built from scratch (or the scope clarified).
9. **Non-ASCII assembly name.** Some CI, antivirus, installer, or command-line tooling handles
   Arabic file names poorly.

## Quick wins

These are recommendations for later phases only; nothing here was applied in Phase 1.

- Replace `string.Format(textBox1.Text)` with the raw string and wrap generation/export in
  `try/catch` with a user-friendly message.
- Dispose `QRCodeGenerator`, `QRCodeData`, `QRCode`, and every `Bitmap` with `using`; define who
  owns `pictureBox1.BackgroundImage`.
- Check for the logo file before using it and store it next to the application (or in
  `%LOCALAPPDATA%`) instead of the current working directory.
- Use `textBox1.Text.Trim()` once and validate QR payload length before generation.
- Validate color contrast and give the ECC radios meaningful labels (L/M/Q/H with explanation).
- Rename controls and handlers to intent-revealing names, fix tab order, and replace fixed
  positions with a layout panel plus `MinimumSize`.
- Add a DPI-awareness manifest and ship or remove the custom Arabic font.
- Remove unused `using`s, the unused `BacodeFormat` property, unused package references, the
  ClickOnce leftovers, and the four non-existent content entries.
- Add a test project around a UI-free QR core (after Phase 4/5), then modernize the project file
  and dependencies.
- Add a real README (build/run/features), a license, and CI; stop committing `packages/`.
