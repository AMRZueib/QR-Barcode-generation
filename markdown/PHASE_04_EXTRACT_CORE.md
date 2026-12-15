# PHASE 04 — EXTRACT A UI-FREE CORE LIBRARY

## Goal
Move all QR/barcode logic out of the forms into a separate class library that has **no
reference to Windows Forms**. The forms then call the library. Behavior stays identical.

## Prerequisites
Phase 3 is `DONE` and the app builds and runs.

## Scope
Create the solution layout below, move/adapt existing logic, update the form code that called it.

```
/src
  QrTool.Core/            (class library, no WinForms)
  QrTool.WinForms/        (the existing app, moved here)
QrTool.sln
```
Rename the existing app project folder to `src/QrTool.WinForms` only if it can be done without
breaking the build; keep the **assembly name** and namespace the same as before to avoid
side effects, unless the owner decided otherwise in `PROGRESS.md`.

## Out of scope
New features, UI redesign, tests (next phase), new libraries beyond those below.

## Design rules for QrTool.Core
- Target: `net10.0` (same LTS as the app but **without** `-windows`). No `System.Windows.Forms`,
  no `System.Drawing` types in public APIs.
- Public API uses `byte[]` / `Stream` / `string` only. Images are exchanged as **PNG bytes**.
- Public interfaces (keep them small):
  ```csharp
  public interface IQrGenerator { byte[] GeneratePng(QrOptions options); }
  public interface IQrReader    { IReadOnlyList<QrReadResult> Read(byte[] imageBytes); }
  public sealed record QrOptions(string Content, int PixelsPerModule = 10,
      QrErrorCorrection ErrorCorrection = QrErrorCorrection.M,
      string DarkColorHex = "#000000", string LightColorHex = "#FFFFFF", bool QuietZone = true);
  public sealed record QrReadResult(string Text, string Format);
  public enum QrErrorCorrection { L, M, Q, H }
  ```
- Libraries allowed in Core: `QRCoder` (generation; use its PNG byte renderer, not System.Drawing),
  `ZXing.Net` + `ZXing.Net.Bindings.SkiaSharp` + `SkiaSharp` (decoding). Verify current package
  names/versions on NuGet first.
- If the original app supports **1D barcodes**, add `IBarcodeGenerator` with the same style
  and keep all formats that worked before.
- Validate inputs (null/empty content → `ArgumentException`), no `catch {}` that hides errors,
  `IDisposable` resources disposed with `using`.

## Steps
1. Create `src/QrTool.Core` and add it to the solution; reference it from the WinForms project.
2. Implement the interfaces so results match the old behavior (same default size, colors, ECC
   as the old code used; read these values from the original code, do not invent defaults).
3. Replace the logic inside the form event handlers with calls to Core.
   Convert PNG bytes ↔ `Image` in the **WinForms project only** (`MemoryStream`).
4. Remove the now-dead old logic from the forms (only the code you replaced).
5. Build, then smoke-test generate/save/read exactly as in Phase 3.
6. Add `docs/ARCHITECTURE.md` with a short description and a text diagram of the layers.

## ACCEPTANCE CHECKS
- [ ] `dotnet build -c Release` on the solution → 0 errors.
- [ ] `grep -ri "System.Windows.Forms\|System.Drawing" src/QrTool.Core` → no matches.
- [ ] No QR generation/decoding code remains inside `*.cs` form files
      (`grep -rn "QRCoder\|ZXing" src/QrTool.WinForms` → no matches except `using` of Core types).
- [ ] Manual smoke test passes (generate, save, read) — result noted in `PROGRESS.md`.

## FINISH PROCEDURE
1. Update `PROGRESS.md` (Phase 4 = `DONE`).
2. Commit(s): `refactor: extract QR logic into QrTool.Core`. Tag: `phase-04-done`.
3. Print the STANDARD FINISH MESSAGE and STOP.
