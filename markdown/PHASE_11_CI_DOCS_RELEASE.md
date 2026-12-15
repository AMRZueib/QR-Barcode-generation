# PHASE 11 — CI, DOCUMENTATION, RELEASE PREPARATION

## Goal
Make the repository look and behave like a finished professional open-source project.

## Prerequisites
Phase 10 is `DONE`.

## Scope
`.github/workflows/*`, `.github/dependabot.yml`, `README.md`, `README.ar.md`, `docs/*`,
`CHANGELOG.md`, version numbers.

## Out of scope
Code changes (except version number bump and fixes needed for CI to pass).

## Steps
1. **CI workflow** `.github/workflows/ci.yml`: on push and pull_request to `main`:
   runs on `windows-latest`; steps: checkout, setup-dotnet (version from the project's SDK),
   `dotnet restore`, `dotnet build -c Release --no-restore`, `dotnet test -c Release --no-build`.
   Upload test results as an artifact. Use current stable action versions (check them).
2. **Release workflow** `.github/workflows/release.yml`: on tag `v*`: publish a self-contained
   single-file `win-x64` build (`dotnet publish -c Release -r win-x64 --self-contained true
   -p:PublishSingleFile=true`), zip it, and attach it to a GitHub Release with notes from `CHANGELOG.md`.
3. **Dependabot** `.github/dependabot.yml` for `nuget` and `github-actions`, weekly.
4. **README.md (final):** badges (CI status, license, .NET version), a short pitch, feature list
   (generate, read, logo, content types, export, Arabic UI), a **screenshots section** with
   placeholders `docs/images/*.png` (list exactly which screenshots the owner must add), install
   (download from Releases), build from source, usage, project structure, roadmap
   (mention cross-platform study), contributing, license.
5. **README.ar.md:** full Arabic translation of the README, with a language link at the top of both files.
6. `docs/ARCHITECTURE.md` updated to the final structure; `docs/DECISIONS.md` with the key decisions
   taken so far (modern .NET, QRCoder + ZXing choice, Core separation, logo rules, ECC H).
7. `CHANGELOG.md`: finalize `[1.0.0]` with all changes by phase; set the project version to `1.0.0`.
8. Suggest (do not apply) GitHub repository settings in `PROGRESS.md`: description, topics
   (`qr-code`, `qrcode-generator`, `qrcode-scanner`, `csharp`, `dotnet`, `winforms`, `barcode`).

## ACCEPTANCE CHECKS
- [ ] YAML files are valid (`yamllint` or a careful manual review; note which).
- [ ] A local `dotnet publish` with the release command succeeds and the produced exe starts.
- [ ] README links all resolve to existing files; both README files have the same structure.
- [ ] `dotnet build` and `dotnet test` pass.

## FINISH PROCEDURE
1. Update `PROGRESS.md` (Phase 11 = `DONE`, list the screenshots the owner must add).
2. Commit: `ci: add workflows; docs: finalize README and docs`. Tag: `phase-11-done`.
   Do **not** create the `v1.0.0` tag; the owner does that after pushing.
3. Print the STANDARD FINISH MESSAGE and STOP.
