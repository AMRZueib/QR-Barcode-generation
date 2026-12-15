# Cross-platform options

**Status:** Phase 12 study — documentation only. No project, package, or source file was added or changed.
**Research date:** 2026-12-11. **Verification date:** 2026-12-12.
**Owner decision:** Avalonia desktop (owner delegated the choice on 2026-12-12; see [Decision requested](#11-decision-requested)).

## 1. Question

The Windows Forms application is complete on .NET 10 and its QR logic already lives in a
UI-free `QrTool.Core` library. The owner wants to know how to bring the same product to macOS,
Linux, and mobile, and which framework is the best fit.

This document compares **Avalonia UI**, **.NET MAUI**, and **Uno Platform**, and also records
the "stay on Windows" baseline. It does not implement anything. Framework claims cite the
official sources listed in [Sources](#12-sources); versions and package facts were checked against
NuGet and the projects' official repositories on 2026-12-11/12.

## 2. Summary

- **`QrTool.Core` is ready for non-Windows front ends.** It targets `net10.0`, contains no
  Windows-only API calls, generates PNG/SVG through QRCoder's platform-neutral renderers, and
  reads through ZXing.Net + SkiaSharp. A Linux x64 probe generated, exported, logo-composed, and
  decoded QR codes successfully, including Arabic text (Section 3).
- **Recommended: Avalonia UI, desktop first** (Windows, macOS, Linux). It adds the platforms a
  desktop QR utility needs with one desktop head [A1][A2], keeps all of Core, and avoids mobile
  and store toolchains. Camera scanning is deferred; the current product is file-based.
- **MAUI is the better choice only if native mobile is the primary goal.** It has no Linux
  target, and the current MAUI 11 packages require .NET 11; the project would use MAUI 10.0.130
  on its existing .NET 10 SDK unless the owner upgrades [M1][M6][M7].
- **Uno Platform covers the most targets, including WebAssembly, but is the largest rewrite**
  and has camera and accessibility gaps outside Android, iOS, and WinUI [U1][U3][U4].

## 3. What was verified about `QrTool.Core`

### 3.1 Dependency review

| Check | Result | Evidence |
|---|---|---|
| Target framework | `net10.0` (UI-free) | `src/QrTool.Core/QrTool.Core.csproj` |
| Windows-only APIs | No matches for `System.Windows`, `Microsoft.Win32`, `DllImport`, `Registry`, or `System.Drawing` in Core source | Source scan of `src/QrTool.Core/**/*.cs` |
| QR generation | QRCoder `PngByteQRCode` and `SvgQRCode`; QRCoder lists both as requiring no `System.Drawing` | [C1] |
| QR reading | ZXing.Net 0.16.11 + `ZXing.Net.Bindings.SkiaSharp` 0.16.25 | `QrTool.Core.csproj`, [C4], [C5] |
| Native imaging | SkiaSharp 4.159.0; the `net10.0` package brings Win32 and macOS native assets | [C2] |
| Linux native assets | Separate `SkiaSharp.NativeAssets.Linux` / `.NoDependencies` 4.159.0 packages exist | [C3] |
| Transitive Windows packages | `System.Drawing.Common` 6.0.0 and `Microsoft.Win32.SystemEvents` 6.0.0 appear transitively, but Core never calls them | `dotnet list package --include-transitive` |

The transitive Windows packages are package metadata, not a runtime requirement for the
renderers Core uses. Core never calls them, and the Linux probe below ran without using them.

### 3.2 Linux runtime probe

A temporary console probe **outside the repository** referenced `QrTool.Core`, added
`SkiaSharp.NativeAssets.Linux.NoDependencies` 4.159.0, and was published self-contained for
`linux-x64`. It ran under **WSL2, Ubuntu 20.04.6 LTS (Focal Fossa), x86_64, kernel
6.18.58.1-microsoft-standard-WSL2**:

```text
PASS linux probe: generated=654B exact=256x256 svg=3991chars logo=18%
EXIT:True
```

The probe exercised:

- `QrGenerator.Generate` with Arabic + Latin text and error correction Q, then `QrReader.Read`
  round-tripped the text;
- `QrPngExporter.Export` to an exact 256×256 PNG, verified by decoding the bitmap;
- `QrSvgExporter.Export` producing a valid-looking SVG root without a logo;
- logo compositing with a generated PNG logo at 18%, then a successful decode of the result.

### 3.3 Full unit-test suite on Linux

The repository's 90-test xUnit suite was also executed on the same Linux distro using a
temporary .NET 10 SDK installed in the WSL user profile (not part of the repository):

```text
Failed!  - Failed: 36, Passed: 54, Skipped: 0, Total: 90
```

All 36 failures are the same environment error: `DllNotFoundException: Unable to load shared
library 'libSkiaSharp'`. The test project does not reference `SkiaSharp.NativeAssets.Linux`, so
its build output contains no `libSkiaSharp.so`; the probe in Section 3.2 passed because it
referenced `SkiaSharp.NativeAssets.Linux.NoDependencies` explicitly. This is a test-project
packaging gap, not a Core code failure: every failure happened inside SkiaSharp before reaching
Core logic, and the 54 tests that do not need the native library passed. On Windows, the same
suite passes 90/90 in Release. Adding the Linux native-asset package to the test project is a
Phase 13+ task; nothing was changed in this documentation-only phase.

### 3.4 What is still unverified

- macOS was not available for a runtime probe; the evidence for macOS is the dependency review
  plus SkiaSharp's macOS native assets [C2].
- The app was not run on a Linux desktop, only the Core probe. Avalonia's own Linux requirements
  are documented in [A1].
- A plain `dotnet test` of the committed test project on Linux fails the Skia-dependent tests
  (Section 3.3); a future Linux CI leg must add the native-asset package.
- Camera capture and live barcode scanning were not tested on any platform.

## 4. Options compared

Effort is relative to this project's small, verifiable phases, not calendar time:
**Small** = one focused phase; **Medium** = three to five phases; **Large** = five or more
phases plus new toolchains and device/store work. "Camera" means live camera scanning, not
reading from an image file.

| Option | Targets | Maturity (official signal) | Camera / scanning | Effort | Main risks | Learning curve |
|---|---|---|---|---|---|---|
| **A. Avalonia desktop** (recommended) | Windows, macOS, Linux desktop; mobile/WASM can be added later | Desktop has Tier 1/2 support, reviewed each release [A1] | No documented cross-platform camera control; official docs list camera as an area that sometimes needs platform-specific code [A3]. File-based reading works from Core on all desktop OSes (Section 3). | **Medium** | SkiaSharp 4 vs Avalonia's 3.x default [A8][A9]; macOS signing/notarization [A10]; UI rewrite; RTL/accessibility re-verification; Linux distro matrix [A1] | **Medium** — XAML + MVVM, close to existing WinForms concepts |
| **B. Avalonia all targets** | A + Android, iOS, WebAssembly | iOS/Android are Tier 1 only on the newest OS versions; WASM needs .NET 8+ [A1] | Mobile camera via platform interop [A3][A4]; WASM camera via browser APIs/JS interop, not a packaged scanner | **Large** | Mobile UX and permissions; platform interop; WASM packaging; more heads to test | **Large** |
| **C. .NET MAUI** | Android, iOS, macOS (Mac Catalyst), Windows. **No Linux** [M1] | Current MAUI 11.0.20 targets `net11.0`; MAUI 10.0.130 targets `net10.0` [M6][M7] | Built-in `MediaPicker.CapturePhotoAsync` [M3]; `BarcodeScanning.Native.Maui` supports Android/iOS/macOS/Windows [M5][M9]; `ZXing.Net.Maui.Controls` camera does **not** support Windows [M4][M8] | **Large** | No Linux; iOS needs a networked Mac [M1]; .NET 11 for MAUI 11; two scanner libraries with different Windows support; touch-first rewrite; store signing | **Medium–Large** — mobile patterns, platform manifests |
| **D. Uno Platform** | Windows, macOS, Linux, Android, iOS/tvOS, WebAssembly [U1] | Uno 7.0.65; 7.0 makes Skia the only renderer and removes Mac Catalyst [U2][U6] | `CameraCaptureUI` works only on Android, iOS, and WinUI; it returns `null` on other platforms [U3] | **Large** | Broadest test matrix; Uno 7 breaking changes; camera gaps on macOS/Linux/WASM; accessibility WIP on Android/iOS [U4]; WASM/packaging work | **Large** — WinUI/Uno XAML, many heads |
| **E. Windows-only** (baseline) | Windows | Existing shipped app | Existing reader is file/drop/paste based; no camera | **Small** | No cross-platform reach | **None** |

## 5. Option A — Avalonia UI, desktop first

### 5.1 Official position

Avalonia targets Windows, macOS, Linux, iOS, Android, and WebAssembly. The latest stable
release checked for this study is **12.2.1** [A7]. Support is split into three tiers and
reviewed with each major release. Desktop highlights from the official matrix:
Windows 11 24H2 is Tier 1, Windows 10 22H2 and macOS 15 are Tier 2; macOS 26 and Ubuntu 25.x /
Fedora 43 / Debian 13 are Tier 1; Ubuntu 16.04–24.x are Tier 2. Linux renders through Skia on
X11, with an opt-in Wayland backend since 12.1. Desktop requires .NET 8 or later, and macOS apps
can be cross-compiled from Windows or Linux [A1].

The standard cross-platform template separates a shared **Core** project from thin **Desktop**,
**Android**, **iOS**, and **Browser** entry points; the Desktop head hosts Windows, macOS, and
Linux [A2]. That maps directly onto our existing `QrTool.Core` and leaves room to add mobile
later without restructuring.

### 5.2 Concrete plan

**New projects (proposed, not created in this phase):**

- `src/QrTool.Avalonia/` — shared Avalonia UI library (`net10.0`): views, view models,
  resources, settings, service interfaces.
- `src/QrTool.Avalonia.Desktop/` — desktop entry point (`net10.0`, `WinExe`) for Windows,
  macOS, and Linux; composition root and platform services.
- `tests/QrTool.Avalonia.Tests/` — headless view-model and flow tests.

**Reused from Core (no rewrite):**

- `QrGenerator`, `QrPngExporter`, `QrSvgExporter`, `QrReader`.
- All payload types in `QrTool.Core.Payloads` (text, URL, Wi-Fi, email, phone, SMS, geo, vCard).
- The logo pipeline: forced H, 10–25% clamp, padding, decode self-check, fallback warning.
- The existing English/Arabic `.resx` keys. Avalonia documents ResX localization [A6].
- The settings model and language choices; only the per-OS application-data path needs to be
  verified in Phase 13.

**Rewritten or ported:**

- `FormMain`, `ReaderForm`, and `ContentEditor` become AXAML views plus view models.
- `System.Drawing.Bitmap` preview/save code becomes Avalonia `Bitmap` and `IStorageProvider`
  file dialogs [A11]; drag-and-drop and clipboard use Avalonia services [A12][A13].
- Layout, tab order, mnemonics, accessible names/descriptions, and the contrast warning.
- RTL: set `FlowDirection="RightToLeft"` on the root; Avalonia documents RTL support through
  the `FlowDirection` property [A6].
- Accessibility: use `AutomationProperties`; Avalonia reports full support on Windows, macOS,
  and Linux, support on iOS/Android, and partial support on WebAssembly [A5].
- Camera (only if the owner wants live scanning in this phase): implement a platform service,
  because Avalonia's own guidance puts camera in the platform-specific bucket [A3]; native
  interop and `NativeControlHost` are documented [A4]. Deferring it avoids blocking desktop
  parity, since the current reader already works from files.

**SkiaSharp version decision (must be settled in the spike):**

- `Avalonia.Skia` 12.2.1 depends on SkiaSharp **3.119.4** [A9], while Core uses SkiaSharp
  **4.159.0** [C2].
- Avalonia maintainers state that 12.1 already supports SkiaSharp 4.x when it is referenced
  explicitly, but 3.x remains the primary target until 13.0 [A8].
- Preferred path: keep Core at 4.159.0, pin it explicitly in the Avalonia head, and smoke-test
  rendering plus QR display on Windows and Linux (and macOS when available). No Core change.
- Fallback path: if the spike finds a rendering regression, align Core to SkiaSharp 3.119.4 and
  a matching 3.119.x ZXing binding [C4], rerun all tests, and record the change as its own
  commit. Do not let the version float.

**Phase 13 result:** 4.159.0 was kept. The Avalonia head references
`SkiaSharp.NativeAssets.Linux` 4.159.0 explicitly; without it, Avalonia.Skia's transitive
3.119.4 native library was published and failed SkiaSharp's managed-version check on Linux.
With the override, the Windows window and the Linux `--smoke` run both passed.

### 5.3 Effort and risks

**Effort: Medium.** One UI rewrite and one desktop head, no mobile/store toolchains. A realistic
split is four to five small phases (Section 10).

**Risks and mitigations:**

- **SkiaSharp major version alignment** — see above; settle it with a rendering spike before
  building the full UI.
- **macOS distribution** — Avalonia can cross-compile, but a distributable macOS app still needs
  signing/notarization, a Mac for `codesign`/`notarytool`, and a paid Apple Developer account
  [A10]. Budget for this in the packaging phase.
- **Linux coverage** — Tier 1 only on the newest Ubuntu/Fedora/Debian; older Ubuntu is Tier 2
  and musl distributions need a custom Skia build [A1]. Publish a tarball and test on Ubuntu
  24.04/25.x.
- **UI rewrite** — RTL, accessibility, keyboard flow, and DPI behavior must all be re-verified;
  they are supported but not automatic.
- **Two UIs during migration** — keep the WinForms app until the Avalonia app reaches parity.

## 6. Option C — .NET MAUI

### 6.1 Official position

The MAUI 10 line — the likely target on .NET 10 — supports Android 5.0 (API 21) or higher,
iOS 12.2 or higher, macOS 12 or higher through Mac Catalyst, and Windows 10 1809 or higher
through WinUI 3 [M10]. MAUI 11 raises the minimums to Android 7.0 (API 24), iOS 15, and
macOS 14 [M1].
Microsoft's supported-platform list has **no Linux target**; Tizen is the only additional
platform [M1]. iOS development requires a networked Mac [M1].

The current MAUI **11.0.20** packages target `net11.0`; the latest 10.x package, **10.0.130**,
targets `net10.0` [M6][M7]. This repository has .NET SDK 10.0.403, so a MAUI implementation
would use MAUI 10.0.130 unless the owner installs .NET 11.

### 6.2 Concrete plan

**New projects:**

- `src/QrTool.Maui/` — multi-target `net10.0-android`, `net10.0-ios`,
  `net10.0-maccatalyst`, `net10.0-windows10.0.19041`.
- Optional shared view-model project if the UI is split from the heads.
- `tests/QrTool.Maui.Tests/` — view-model and payload tests that do not need a device.

**Reused from Core (no rewrite):**

- All generation, export, reading, payload, and logo code.
- The ResX string sets; MAUI documents ResX localization [M2].

**Rewritten or ported:**

- Touch-first pages and navigation; responsive layouts for phones and tablets.
- Permissions and manifests per platform; file pick/share instead of desktop save dialogs.
- Camera scanning integration and lifecycle handling.
- RTL setup: `FlowDirection` plus per-platform configuration (Android `supportsRtl`,
  `Info.plist` localizations, Windows manifest resources). Runtime `FlowDirection` changes are
  documented as expensive [M2].
- Store packaging and signing.

**Camera options:**

- `BarcodeScanning.Native.Maui` 3.1.0 uses native ML APIs on Android (ML Kit) and iOS/macOS
  (Apple Vision), and zxing-cpp on Windows; Windows support was added in 3.0.1 [M5][M9]. This is
  the most consistent live-scanning choice for a MAUI app that includes Windows.
- `ZXing.Net.Maui.Controls` 0.10.4 supports live camera scanning on Android, iOS, and Mac
  Catalyst, but its README states Windows is **not** supported for barcode scanning at this
  time; still-image decoding is available on Windows [M4][M8].

### 6.3 Effort and risks

**Effort: Large.** Four platform heads, device testing, an iOS build dependency on macOS, and
store/signing work.

**Risks:**

- **No Linux**, by design. If Linux is required, MAUI cannot be the only answer.
- **Version split**: MAUI 11 needs .NET 11, while the project is on .NET 10; choosing MAUI 10
  means staying one major version behind [M6][M7].
- **Windows scanning gap** in the older ZXing library; the native library covers Windows but
  adds a second scanning stack [M4][M5].
- **Mac Catalyst** is the documented macOS path [M1], not a separate native desktop head;
  desktop windowing and menu conventions need explicit testing.
- **Mobile rewrite**: a desktop form layout does not translate directly to touch; all screens
  and input flows need redesign.
- **Store policies and signing** for Google Play and the App Store.

**When to choose:** native mobile is the primary product goal and dropping Linux is acceptable.

## 7. Option D — Uno Platform

### 7.1 Official position

Uno applications run on Android, iOS/tvOS, WebAssembly, macOS desktop, Linux, and Windows. The
latest stable release checked for this study is **7.0.65** (`Uno.WinUI`) [U6][U7]. The
`net10.0-desktop` target uses Skia desktop and supports Windows 7+ as well as macOS/Linux; the
WinAppSDK path starts at Windows 10 2004 [U1].

Uno **7.0** removes the native UI rendering backends (Android Views, UIKit, and the DOM
renderer) and makes **Skia the single rendering engine** on every target. It also removes the
Mac Catalyst target framework entirely; macOS is served by the desktop head. This is a hard
change with no obsolete interim, and every Uno library must be recompiled against 7.0 [U2].

### 7.2 Concrete plan

**New project:**

- `src/QrTool.Uno/` using `Uno.Sdk`, multi-targeting `net10.0-desktop`,
  `net10.0-browserwasm`, `net10.0-android`, and `net10.0-ios` [U1]. An optional
  `net10.0-windows10.0.19041` WinAppSDK head can be added for a native Windows shell.

**Reused from Core (no rewrite):**

- All generation, export, reading, payload, and logo code.
- The translation content, but not necessarily the resource format: Uno's documented
  localization path is `.resw` with `x:Uid`, while the current app uses `.resx` [U5]. Expect a
  resource migration or a custom `ResourceManager` service.

**Rewritten or ported:**

- WinUI-style XAML UI and navigation across all heads [U1].
- Camera: `CameraCaptureUI` only on Android, iOS, and WinUI; on other platforms it returns
  `null` [U3], so macOS/Linux desktop and WebAssembly need a custom capture service or must
  fall back to file-based reading.
- Accessibility: `AutomationProperties` map across targets; Windows, macOS, WebAssembly, and
  Linux are listed as supported, while Android and iOS are marked WIP [U4].
- Language switching: `ApplicationLanguages.PrimaryLanguageOverride` does not retroactively
  update loaded pages; pages must be reloaded or re-navigated [U5].
- Packaging for MSIX, WASM, Linux/macOS desktop, and mobile stores.

### 7.3 Effort and risks

**Effort: Large.** The broadest target matrix and the highest testing/toolchain surface.

**Risks:**

- **Largest test matrix**: Windows, macOS, Linux, Android, iOS, and WebAssembly.
- **Uno 7 migration churn**: Skia-only rendering and the Mac Catalyst removal are breaking
  changes [U2].
- **Camera gaps** on macOS desktop, Linux, and WebAssembly [U3].
- **Accessibility WIP** on Android and iOS [U4].
- **WASM footprint/performance** and per-platform packaging.
- **Resource format** migration from `.resx` to `.resw` [U5].

**When to choose:** a single codebase across all six targets, especially WebAssembly, is a hard
requirement and the owner accepts the largest effort.

## 8. Option E — Windows-only baseline

Keep the WinForms app as it is. There is no new UI, no new toolchain, and no cross-platform
reach. This is the "none" option and remains the fallback if the owner does not want to fund a
second UI.

## 9. Recommendation

**Recommend Option A: Avalonia UI, desktop first.**

Reasons:

1. **It matches the product.** A QR generator/reader with file save, exact-size export,
   drag-and-drop, and keyboard shortcuts is a desktop utility. One desktop head covers Windows,
   macOS, and Linux [A2].
2. **It maximizes reuse.** Core is already platform-neutral and was proven on Linux
   (Section 3). The rewrite is the UI layer only; payloads, logo rules, export sizes, and
   reader behavior stay in Core.
3. **It has the smallest new surface.** No mobile stores, no device farms, and no Mac required
   to compile the desktop macOS target (Avalonia documents macOS cross-compilation from
   Windows/Linux [A1]); signing/notarization still needs a Mac [A10].
4. **The desktop support signal is strong.** Tier 1 on current Windows/macOS/Linux releases and
   Tier 2 on older ones [A1]; ResX localization and RTL are documented [A6]; accessibility is
   documented with full support on the three desktop OSes [A5].
5. **Camera is not a parity blocker.** The current app reads files, drag-and-drop, and clipboard
   images; live camera scanning is not a shipped feature. Avalonia explicitly treats camera as
   platform-specific work [A3], so it can be a later, optional phase without holding up the
   port.
6. **The SkiaSharp risk is bounded.** Avalonia 12.1+ supports SkiaSharp 4.x with an explicit
   reference, and 3.x remains primary until 13.0 [A8]. The spike will either confirm 4.159.0 or
   fall back to 3.119.4 with a Core alignment commit.

Trade-offs:

- **No native mobile UI.** If mobile is the primary goal, choose MAUI (Section 6) or add
  Avalonia mobile heads later (Option B). Avalonia's mobile support is real but newer and
  Tier 1 only on the newest OS versions [A1].
- **Two desktop UIs during the transition.** WinForms stays until the Avalonia app reaches
  parity; plan a deprecation decision after Phase 17.
- **macOS distribution work.** Cross-compilation is supported, but signing/notarization, a Mac,
  and a paid Apple Developer account are still required for a smooth install [A10].
- **Linux distribution matrix.** Tier 1 is limited to the newest distro releases; older Ubuntu
  is Tier 2 and musl needs a custom Skia build [A1].
- **Look and feel changes.** Avalonia draws its own controls with Skia rather than wrapping
  native controls [A3]; the result is consistent across OSes but not native WinForms.

Decision rules:

- Desktop (Windows/macOS/Linux) is the goal → **Avalonia desktop**.
- Native Android/iOS is the goal → **.NET MAUI**.
- All targets including WebAssembly are the goal → **Uno Platform**.
- No cross-platform work now → **none**.

## 10. Proposed split into future phases (13+)

These are proposals only. **No Phase 13 file exists**; the owner must approve an option and
write the phase files. Every phase must be independently verifiable, keep the existing
WinForms app working, and avoid combining UI work with Core changes. Framework and version
facts in these tables are sourced in Sections 3–7 and the [Sources](#12-sources) list.

### 10.1 If Option A (Avalonia desktop) is chosen — recommended

| Phase | Goal | Verification | Size |
|---|---|---|---|
| 13 | Avalonia desktop spike + SkiaSharp decision | New desktop project references Core; shows a generated QR; exports 256 PNG and SVG; builds for Windows and `linux-x64` and launches on Windows; Linux runtime smoke on a CI runner or WSLg; decides 4.159.0 vs 3.119.4; no WinForms changes | Small |
| 14 | Generator parity | All eight payload editors, ECC, colors, quiet zone, logo picker/size/warning, live preview, exact PNG/SVG export, copy/save; headless tests | Medium |
| 15 | Reader parity | Open/drop/paste, multi-code table, per-row copy; camera deferred or behind an explicit flag | Medium |
| 16 | Localization, RTL, accessibility, settings | Runtime English/Arabic, RTL screenshots at minimum size, automation names/descriptions, keyboard flow, contrast warning, settings persistence | Medium |
| 17 | Packaging, CI, docs | `win-x64`, `linux-x64`, `osx-x64`, `osx-arm64` publishes; CI matrix; smoke launch; README/screenshots; WinForms deprecation decision | Medium |

### 10.2 If Option C (MAUI) is chosen

| Phase | Goal | Verification | Size |
|---|---|---|---|
| 13 | MAUI spike and foundation | Choose MAUI 10.0.130 on .NET 10 or install .NET 11 for MAUI 11; Android + Windows heads reference Core; generate/export a QR | Small–Medium |
| 14 | Generator UI and payloads | Touch-first generator, eight payload types, logo, export/share | Medium |
| 15 | Scanner | `BarcodeScanning.Native.Maui` on Android/iOS/Windows plus still-image decoding; permissions and lifecycle | Medium |
| 16 | Localization, RTL, accessibility | English/Arabic, FlowDirection per platform, automation metadata, store metadata | Medium |
| 17 | CI, packaging, signing | APK/AAB, IPA via Mac, MSIX, store listings | Large |

### 10.3 If Option D (Uno) is chosen

| Phase | Goal | Verification | Size |
|---|---|---|---|
| 13 | Uno desktop + WASM spike | Desktop and browser heads reference Core; SkiaSharp alignment; camera feasibility check | Medium |
| 14 | Generator parity | Desktop/WASM generator, payloads, logo, export | Medium |
| 15 | Reader and camera | File-based reader everywhere; camera on Android/iOS/WinUI; custom desktop capture or defer | Large |
| 16 | Localization and accessibility | `.resw` migration, language switching, automation properties per platform | Medium |
| 17 | Packaging and CI | MSIX, WASM site, Linux/macOS desktop, mobile packages | Large |

### 10.4 If both desktop and mobile are chosen

Do **Option A first** (Phases 13–17) to reach desktop parity, then add a mobile phase set for
MAUI (or Avalonia mobile heads) starting at Phase 18. Core remains untouched, so the second
front end reuses the same generation, export, reading, payload, and logo code.

## 11. Decision requested

**Recorded decision (2026-12-12): Avalonia desktop.** The owner delegated the choice
("do what you want; I want the right thing"), so the agent selected the recommended Option A.
MAUI and Uno remain deferred until a mobile or WebAssembly requirement appears. The original
question was:

> **Which option should be implemented? (Avalonia desktop / MAUI mobile / both / none)**

The decision is recorded in `markdown/PROGRESS.md`. Implementation starts with the proposed
Phase 13 spike.

## 12. Sources

All sources are official framework documentation, Microsoft Learn, NuGet package pages, or the
projects' official repositories/releases. Accessed 2026-12-11/12.

**Avalonia UI**

- [A1] Supported platforms — https://docs.avaloniaui.net/docs/supported-platforms
- [A2] Setting up a cross-platform solution — https://docs.avaloniaui.net/docs/app-development/cross-platform-solution-setup
- [A3] Cross-platform architecture (camera and platform-specific areas) — https://docs.avaloniaui.net/docs/fundamentals/cross-platform-architecture
- [A4] Native platform interop — https://docs.avaloniaui.net/docs/app-development/native-interop
- [A5] Accessibility — https://docs.avaloniaui.net/docs/app-development/accessibility
- [A6] Localizing using ResX (RTL via FlowDirection) — https://docs.avaloniaui.net/docs/app-development/localizing
- [A7] Avalonia 12.2.1 release — https://github.com/AvaloniaUI/Avalonia/releases/tag/12.2.1
- [A8] Avalonia issue #21696, "Upgrade Avalonia to SkiaSharp v4" (maintainer statement that 12.1+ supports SkiaSharp 4.x explicitly; 3.x primary until 13.0) — https://github.com/AvaloniaUI/Avalonia/issues/21696
- [A9] Avalonia.Skia 12.2.1 package (SkiaSharp 3.119.4 dependency) — https://www.nuget.org/packages/Avalonia.Skia
- [A10] Deploying to macOS (`.app`, signing, notarization, paid Apple account) — https://docs.avaloniaui.net/docs/deployment/macos
- [A11] Storage provider (file dialogs) — https://docs.avaloniaui.net/docs/services/storage/storage-provider
- [A12] Clipboard (`IClipboard`, bitmap and text data) — https://docs.avaloniaui.net/docs/services/clipboard
- [A13] Drag and drop — https://docs.avaloniaui.net/docs/input-interaction/drag-and-drop

**.NET MAUI**

- [M1] Supported platforms for .NET MAUI apps (11.0 requirements; no Linux; Mac required for iOS) — https://learn.microsoft.com/en-us/dotnet/maui/supported-platforms?view=net-maui-11.0
- [M2] Localization, including right-to-left layout — https://learn.microsoft.com/en-us/dotnet/maui/fundamentals/localization?view=net-maui-11.0
- [M3] Media picker (`CapturePhotoAsync`) — https://learn.microsoft.com/en-us/dotnet/maui/platform-integration/device-media/picker?view=net-maui-11.0
- [M4] ZXing.Net.Maui README (Windows camera not supported; still-image decoding platforms) — https://github.com/Redth/ZXing.Net.Maui/blob/main/README.md
- [M5] BarcodeScanning.Native.Maui README (native APIs; Windows support since 3.0.1) — https://github.com/afriscic/BarcodeScanning.Native.Maui/blob/master/README.md
- [M6] MAUI 11.0.20 release — https://github.com/dotnet/maui/releases/tag/11.0.20
- [M7] Microsoft.Maui.Controls package (11.x targets `net11.0`; 10.0.130 targets `net10.0`) — https://www.nuget.org/packages/Microsoft.Maui.Controls
- [M8] ZXing.Net.Maui.Controls package — https://www.nuget.org/packages/ZXing.Net.Maui.Controls
- [M9] BarcodeScanning.Native.Maui package — https://www.nuget.org/packages/BarcodeScanning.Native.Maui
- [M10] Supported platforms (MAUI 10 minimums: Android API 21, iOS 12.2, macOS 12) — https://learn.microsoft.com/en-us/dotnet/maui/supported-platforms?view=net-maui-10.0

**Uno Platform**

- [U1] Supported platforms and target frameworks — https://platform.uno/docs/articles/getting-started/requirements.html
- [U2] Migrating to Uno Platform 7.0 (Skia-only; Mac Catalyst removed) — https://platform.uno/docs/articles/migrating-to-uno-7.html
- [U3] `Windows.Media.Capture` / `CameraCaptureUI` (Android, iOS, WinUI only) — https://platform.uno/docs/articles/features/windows-media-capture.html
- [U4] Accessibility (platform status table) — https://platform.uno/docs/articles/features/accessibility
- [U5] String resources and localization (.resw, `x:Uid`, `PrimaryLanguageOverride`) — https://platform.uno/docs/articles/features/working-with-strings.html
- [U6] Uno Platform 7.0.65 release — https://github.com/unoplatform/uno/releases/tag/7.0.65
- [U7] Uno.WinUI package — https://www.nuget.org/packages/Uno.WinUI

**Core dependencies**

- [C1] QRCoder README (cross-platform; `PngByteQRCode` and `SvgQRCode` require no `System.Drawing`) — https://github.com/Shane32/QRCoder
- [C2] SkiaSharp package (native assets; 4.159.0) — https://www.nuget.org/packages/SkiaSharp
- [C3] SkiaSharp.NativeAssets.Linux.NoDependencies 4.159.0 — https://www.nuget.org/packages/SkiaSharp.NativeAssets.Linux.NoDependencies
- [C4] ZXing.Net.Bindings.SkiaSharp package — https://www.nuget.org/packages/ZXing.Net.Bindings.SkiaSharp
- [C5] ZXing.Net package — https://www.nuget.org/packages/ZXing.Net
