# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.2]

Open **About** in the desktop header to see the version, the author's note and the AMR logo. Select the logo or the account name to open [AMRZueib on GitHub](https://github.com/AMRZueib). Available in English and Arabic on Windows, Linux and macOS, including classic WinForms on Windows.

اختر **حول البرنامج** من أعلى النافذة لرؤية رقم الإصدار ووصية المطوّر. اضغط شعار AMR أو اسم الحساب لفتح صفحته على GitHub.

## [Android 1.1.0-beta.2](https://github.com/AMRZueib/QR-Barcode-generation/releases/tag/android-beta-1.1.0-2) · public APK

Tap the information icon beside the language switch for the version, author's note and clickable AMR logo. Updates Beta 1 in place.

## [Android 1.1.0-beta.1](https://github.com/AMRZueib/QR-Barcode-generation/releases/tag/android-beta-1.1.0-1) · public APK

- Distribute a signed, non-debuggable APK as `io.github.amrzueib.qrtool.beta` for Android 8 and later.
- Provide an APK checksum, [certificate fingerprint](CODE_SIGNING.md) and [bilingual feedback form](https://github.com/AMRZueib/QR-Barcode-generation/issues/new?template=android-beta.md).

## Android 1.1.0 · source release

- Review scanned links, contact cards, phone numbers, messages, email, coordinates and calendar events before opening the corresponding app.
- Show Wi-Fi network details with a hidden password and report the result of Android's save request. Network connectivity is checked in system settings.
- Add device checks for eight actions. Keep dates and decimal amounts out of the dialer.

## Android 1.0.0 · source release

- Introduce the native Android 8+ app with CameraX scanning, image import, eight creation modes, colors, logos and PNG sharing in English and Arabic.

## Desktop [1.0.1]

### Desktop installers

- **Windows x64** — Open `QrTool-1.0.1-win-x64-Setup.exe` for English or Arabic setup, a Start menu shortcut and optional desktop shortcut. No administrator rights required.
- **Debian / Ubuntu x64** — Run `sudo apt install ./qrtool_1.0.1_amd64.deb` from the download folder.
- **Fedora x64** — Run `sudo dnf install ./qrtool-1.0.1-1.x86_64.rpm` from the download folder.
- Portable ZIPs remain available, including both macOS builds and classic WinForms. Downloads are unsigned. Check file hashes against `SHA256SUMS.txt`.

للتثبيت على ويندوز، افتح ملف Setup واختر العربية. لمستخدمي لينكس، اختر حزمة DEB لأوبونتو وديبيان أو RPM لفيدورا. تتضمن الحزم بيئة التشغيل.

## [1.0.0]

The original Windows project now has an offline desktop client for Windows, Linux and macOS. WinForms remains available for compatibility.

### Added

- Avalonia desktop app with a bilingual generator and reader, live preview and a scrollable editor.
- Self-contained ZIPs for Windows x64, Linux x64, macOS Intel and Apple silicon, plus classic Windows.
- Immediate preview invalidation when inputs change, masked Wi-Fi passwords and neutral Wi-Fi export names.

- QR generation for eight content types: free text, URL, Wi-Fi, email, phone, SMS, geographic
  coordinates, and vCard 3.0, each with validation and exact payload formatting. (Phase 8)
- Preview before saving, exact-size PNG export at 256/512/1024/2048 pixels, self-contained SVG
  export, and copy-image-to-clipboard. (Phases 6 and 9)
- QR reader window with open-file, drag-and-drop, and `Ctrl+V` paste input; every code in an image
  is listed with its format and a per-row Copy button. (Phase 9)
- Optional center logo with a 10–25% size slider, automatic level-H correction, rounded padding,
  aspect-ratio preservation, and a decode-based readability self-check that falls back to a
  logo-free code with a warning. (Phase 7)
- Complete English and Arabic interfaces with a remembered language selector, right-to-left Arabic
  layout, accessible names/descriptions, keyboard access keys, and a WCAG contrast warning for
  custom QR colors. (Phase 10)
- xUnit test suite covering round-trips, Unicode, all error-correction levels, colors, validation,
  logo behavior, structured payloads, exact PNG sizes, SVG validity, multi-code images, and
  resource key parity. (Phases 5, 7, 8, 9, and 10)
- GitHub Actions CI (build, test, TRX artifact) and release workflow (self-contained single-file
  `win-x64` zip attached to a GitHub Release), plus weekly Dependabot updates for NuGet and
  Actions. (Phase 11)
- English and Arabic READMEs, architecture and decision documents, screenshots, and suggested
  repository metadata. (Phases 2 and 11)
- Repository hygiene files: `.gitignore`, `.gitattributes`, `.editorconfig`, `LICENSE`,
  `CONTRIBUTING.md`, and GitHub issue/pull-request templates. (Phase 2)
- Baseline audit in `docs/AUDIT.md`. (Phase 1)

### Changed

- Migrated the Windows Forms application from the legacy .NET Framework project to an SDK-style
  `net10.0-windows` project with `PackageReference`, modern NuGet packages, and DPI awareness.
  (Phase 3)
- Extracted all generation, export, and reading logic into the UI-free `QrTool.Core` library,
  communicating with the UI through PNG byte arrays. (Phase 4)
- Rebuilt the main form with a resizable table/flow layout, meaningful control names, logical tab
  order, keyboard shortcuts, centralized UI helpers, and safe disposal of preview images.
  (Phase 6)
- Moved the reader into a separate `ReaderForm` opened from the header instead of overloading the
  generator window. (Phase 9)
- Set the application version to `1.0.0` and adopted Semantic Versioning for tags and releases.
  (Phase 11)

### Fixed

- Invalid image bytes now raise `ArgumentException` from the core reader instead of leaking a
  SkiaSharp exception. (Phase 5)
- Non-image drag-and-drop data is ignored with a friendly status message instead of crashing.
  (Phase 9)
- Clipboard writes retry briefly when another process holds the clipboard. (Phase 9)
- Flow panels are no longer mirrored twice under an RTL parent, which fixed reversed export and
  action rows in Arabic. (Phase 10)
- The export row and Arabic labels no longer clip at the 940×700 minimum window size. (Phase 10)

### Removed

- Removed `packages.config`, `App.config`, `Properties/AssemblyInfo.cs`, the empty settings files,
  the abandoned `Gma.QrCodeNet`, and the unused ImageSharp binding. (Phase 3)
- Stopped tracking the legacy `packages/` folder. (Phase 2)
