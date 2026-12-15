# PHASE 17 — PACKAGING, CI MATRIX, RELEASE DOCS

## Goal
Ship the Avalonia desktop app as versioned, self-contained downloads for Windows, Linux, and
macOS; validate every operating system in CI; and update the README, changelog, decisions, and
architecture documents so the cross-platform edition is the documented default while the WinForms
app remains available for Windows users.

This phase follows Phase 16 and does not change `QrTool.Core` behavior.

## Scope
- Version and product metadata on `QrTool.Avalonia`; window icon for every Avalonia window.
- Self-contained single-file publishes for `win-x64`, `linux-x64`, `osx-x64`, and `osx-arm64`.
- CI matrix: Windows build/test, plus publish-and-smoke jobs on Windows, Linux, and macOS.
- Release workflow: build every desktop archive from `v*` tags, run a native smoke test, and
  attach all archives to the GitHub release together with the existing WinForms `win-x64` zip.
- Documentation: README (English + Arabic) with downloads, per-OS requirements, screenshots, and
  the WinForms deprecation policy; `CHANGELOG.md`, `docs/DECISIONS.md`, `docs/ARCHITECTURE.md`.
- Phase tracker and this file updated; commit and tag `phase-17-done`.

## Out of scope
- Code signing, notarization, installers, and store packages.
- Automatic updates.
- Removing the WinForms project.
- Camera capture and new barcode symbologies.

## Steps
1. Add `Version`/`Product`/`Description` and the application icon to the Avalonia project; add the
   icon to the reader and color-dialog windows.
2. Publish `win-x64`, `linux-x64`, `osx-x64`, and `osx-arm64` self-contained single-file builds;
   verify the Windows build and the `linux-x64` build under WSL, and that macOS archives contain
   the expected host executable and libraries.
3. Rewrite `.github/workflows/ci.yml` with a Windows build/test job and a publish/smoke matrix for
   Windows, Linux, and macOS, uploading each archive as an artifact.
4. Rewrite `.github/workflows/release.yml` to validate the tag, publish all four Avalonia RIDs plus
   the WinForms `win-x64` build, smoke-test where the runner matches, zip the archives, and create
   one GitHub release.
5. Capture fresh Avalonia screenshots (English, Arabic, reader) at the default window size.
6. Update `README.md`/`README.ar.md`, `CHANGELOG.md`, `docs/DECISIONS.md`,
   `docs/ARCHITECTURE.md`, `markdown/PROGRESS.md`.
7. Commit `chore: package Avalonia desktop app` (or split `ci:`/`docs:` commits) and tag
   `phase-17-done`.

## ACCEPTANCE CHECKS
- [x] Avalonia project reports version `1.0.0`, product metadata, and the app icon.
- [x] `win-x64`, `linux-x64`, `osx-x64`, and `osx-arm64` self-contained single-file publishes
      succeed from this machine.
- [x] Windows archive launches; `--smoke` passes from the published Windows and `linux-x64` bits.
- [x] CI workflow is configured to build and test on Windows and publish + smoke-tests Windows, Linux, and macOS.
- [x] Release workflow is configured to attach all five archives (four Avalonia + WinForms) to one release.
- [x] README (EN/AR) documents downloads per OS, runtime requirements, screenshots, and the
      WinForms support policy.
- [x] `CHANGELOG.md`, `docs/DECISIONS.md`, and `docs/ARCHITECTURE.md` describe the cross-platform
      app, CI matrix, and deprecation policy.
- [x] Release build 0 warnings/0 errors; all tests pass.
- [x] Core unchanged. A separate privacy review also updated the classic Wi-Fi password field and suggested file name.

## FINISH PROCEDURE
1. Update `PROGRESS.md` (row 17 + session log) and mark the checks above.
2. Commit and tag `phase-17-done`.
3. Report the summary; the owner pushes `main` and creates `v1.0.0` after review.
