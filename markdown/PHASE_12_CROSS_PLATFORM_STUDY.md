# PHASE 12 — CROSS-PLATFORM STUDY (documentation only, then WAIT)

## Goal
Produce a clear, evidence-based comparison of ways to bring the app to macOS, Linux, and mobile,
reusing `QrTool.Core`. **You do not implement anything in this phase.**

## Prerequisites
Phase 11 is `DONE`.

## Scope
`docs/CROSS_PLATFORM_OPTIONS.md`, `PROGRESS.md`.

## Out of scope
Creating any new project, adding UI frameworks to the solution, changing Core.

## Steps
1. Verify `QrTool.Core` runs on non-Windows: `dotnet test` the Core tests on Linux/macOS if available
   (otherwise review dependencies: SkiaSharp and ZXing bindings are cross-platform; confirm in the
   packages' current docs). Record findings.
2. Research the **current** state (use official docs / NuGet, not memory) of:
   - **Avalonia UI** (desktop Windows/macOS/Linux; mobile support maturity; camera scanning options)
   - **.NET MAUI** (Android, iOS, macOS, Windows; no Linux target; camera scanning libraries such as
     `BarcodeScanning.Native.Maui` and `ZXing.Net.Maui` and their Windows limitations)
   - **Uno Platform** (including WebAssembly)
3. Write `docs/CROSS_PLATFORM_OPTIONS.md` with:
   - A comparison table (platforms, maturity, camera support, effort, risks, learning curve).
   - For each option: a concrete plan listing new projects, what is reused from Core, what must be
     rewritten, rough effort in phases (small/medium/large).
   - A clear **recommendation** with reasons and the trade-offs.
   - A proposed split into future phases (13, 14, ...), each small and verifiable like the earlier ones.
4. In `PROGRESS.md`: set Phase 12 to `WAITING_OWNER`, and write under "Open questions":
   "Which option should be implemented? (Avalonia desktop / MAUI mobile / both / none)".

## ACCEPTANCE CHECKS
- [ ] `docs/CROSS_PLATFORM_OPTIONS.md` exists with all four parts of step 3.
- [ ] Every factual claim about a framework cites an official source URL.
- [ ] No project, package, or source file was added or changed.

## FINISH PROCEDURE
1. Commit: `docs: add cross-platform options study`. Tag: `phase-12-done`.
2. Print the STANDARD FINISH MESSAGE, add "Waiting for the owner's decision", and STOP.
   Do not start Phase 13 under any circumstances.
