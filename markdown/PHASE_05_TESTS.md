# PHASE 05 — UNIT TESTS FOR CORE (safety net)

## Goal
Add automated tests so later phases cannot silently break QR generation/reading.

## Prerequisites
Phase 4 is `DONE`.

## Scope
`/tests/QrTool.Core.Tests` (new xUnit project), solution file, `PROGRESS.md`, `CHANGELOG.md`.

## Out of scope
Changing Core behavior (if a test reveals a bug, fix it **only if trivial**, otherwise record it
in `PROGRESS.md` > Open questions and mark the test `[Fact(Skip="known bug: ...")]`).

## Steps
1. Create xUnit project targeting `net10.0`, reference `QrTool.Core`, add to solution.
2. Write these tests (use clear names, `Arrange/Act/Assert`):
   - **Round-trip:** generate then read gives the same text, for: simple ASCII, URL, long text
     (~500 chars), Arabic text, emoji/Unicode text.
   - Round-trip for **every error-correction level** (L, M, Q, H).
   - Custom colors still decode (dark on light). Inverted colors: record the actual behavior.
   - Invalid input: null/empty content throws `ArgumentException`.
   - Reading an image with **no QR** returns an empty list (no exception).
   - Reading corrupt bytes: does not crash the process; throws a documented exception type.
   - If 1D barcodes exist: round-trip for each supported format with valid sample data.
3. Run `dotnet test` and make everything pass.
4. Add a short "How to run tests" section to `CONTRIBUTING.md`.

## ACCEPTANCE CHECKS
- [ ] `dotnet test` → all tests pass (skipped tests allowed only with a recorded reason).
- [ ] At least 12 meaningful test cases exist.
- [ ] No production code changed except trivial bug fixes noted in `PROGRESS.md`.

## FINISH PROCEDURE
1. Update `PROGRESS.md` (Phase 5 = `DONE`, include the test count).
2. Commit: `test: add Core unit tests`. Tag: `phase-05-done`.
3. Print the STANDARD FINISH MESSAGE and STOP.
