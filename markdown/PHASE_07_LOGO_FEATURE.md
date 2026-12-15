# PHASE 07 — LOGO / IMAGE IN THE CENTER OF THE QR

## Goal
Let the user place a logo image in the center of a generated QR code **without making it unreadable**.

## Prerequisites
Phase 6 is `DONE`; tests pass.

## Scope
`QrTool.Core` (Imaging + generator), `QrTool.Core.Tests`, the generator form in WinForms,
`CHANGELOG.md`, `README.md` (feature line only).

## Technical rules (these are requirements, not suggestions)
- When a logo is used, force error correction to **H** (about 30% recoverable).
- The logo is **centered**, never near a corner (the three finder squares must stay untouched).
- Logo size: default **18%** of the QR side length; allowed range **10%–25%**. Never exceed 25%
  of the total QR area-equivalent; clamp values outside the range.
- Add padding around the logo: a rounded white (configurable light color) background, padding ≈ 8% of
  logo size.
- Output stays **PNG**. Do not use JPEG for the QR output.
- Use **SkiaSharp** for compositing inside Core (no System.Drawing in Core).
- Keep the logo's aspect ratio (fit inside a square box, do not stretch).
- **Self-check:** after composing, decode the result with the Core reader. If it fails to decode,
  reduce the logo size by 2 percentage points and retry, until it decodes or reaches the 10% minimum.
  If it still fails, return a result flagged `LogoApplied = false` with a warning message instead of
  returning an unreadable code.

## Steps
1. Extend the options (keep old parameters working, i.e. backward compatible):
   ```csharp
   public sealed record QrLogoOptions(byte[] ImageBytes, double SizePercent = 18,
       bool Padding = true, string PaddingColorHex = "#FFFFFF");
   // add: QrOptions.Logo (nullable)
   ```
   and a result type: `QrGenerationResult(byte[] Png, bool LogoApplied, double FinalLogoPercent, string? Warning)`.
   Keep the old `GeneratePng` working (it can call the new method).
2. Implement `Imaging/LogoCompositor` using SkiaSharp.
3. Implement the self-check loop described above.
4. Tests (add to the Core test project): logo round-trip at 10%, 18%, 25%; oversized request
   (e.g. 40%) is clamped; transparent PNG logo works; non-square logo keeps aspect; a long payload
   (~300 chars) with a logo either decodes or reports a warning — never returns an unreadable code silently.
5. UI (generator screen): a "Choose logo…" button, a logo preview thumbnail, a "Remove logo" button,
   a size slider (10–25%) with the safe range shown, and a status label that shows the warning if any.
   Show a note: "Test the code with your phone before printing".
6. Update `CHANGELOG.md` and a one-line feature mention in `README.md`.

## ACCEPTANCE CHECKS
- [ ] `dotnet build -c Release` → 0 errors; `dotnet test` → all pass, including the new logo tests.
- [ ] Generating with a logo always yields a PNG that the Core reader decodes to the original text,
      or a result with `LogoApplied=false` and a warning.
- [ ] Without a logo, output is byte-for-byte compatible in behavior with Phase 6 (same decode result).
- [ ] Manual UI test: choose a PNG logo, generate, save, read the saved file back in the app.

## FINISH PROCEDURE
1. Update `PROGRESS.md` (Phase 7 = `DONE`).
2. Commit: `feat: add centered logo support with readability self-check`. Tag: `phase-07-done`.
3. Print the STANDARD FINISH MESSAGE and STOP.
