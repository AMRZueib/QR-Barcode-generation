# PHASE 01 — AUDIT + BASELINE BUILD (read-only for source code)

## Goal
Understand the project exactly as it is, prove whether it builds, and write the findings
down. **You will not modify any source file in this phase.**

## Prerequisites
None. This is the first phase.

## Scope (files you may create/edit)
- `docs/AUDIT.md` (new)
- `PROGRESS.md` (update)

## Out of scope (do NOT do)
Any change to `.cs`, `.csproj`, `.sln`, `.resx`, `.Designer.cs`, `App.config`, packages.

## Steps
1. Read `MODERNIZATION_TASK.md` (already done) and confirm git state:
   - If not a git repo: `git init`, add a proper temporary ignore only if needed so `bin/` and
     `obj/` are not committed, commit as `chore: import original project`.
   - Create branch `modernize`.
2. Fill the "Environment" section in `PROGRESS.md` (OS, `dotnet --list-sdks`, MSBuild/VS, git).
3. Map the solution: list every project, its `TargetFramework(Version)`, project format
   (old-style vs SDK-style), `packages.config` or `PackageReference`, every NuGet package
   with version.
4. For every `.cs` file, write one line: its purpose. Mark which contain QR **generation**
   code, QR **reading** code, **camera** code, and UI logic.
5. Identify which libraries do generation and reading (ZXing? QRCoder? other?) and whether
   **1D barcodes** (Code128, EAN-13, etc.) are supported. List every supported format.
6. Try to build the project **as is** (`msbuild` / `dotnet build` / VS build). Record the
   exact result. If it cannot build on this machine, record the exact error and why.
7. Run the app if possible and list its screens and features (or derive them from the forms).
8. Search the code and list findings in these categories, with file name and line number:
   - Business logic inside form event handlers
   - Static/global mutable state
   - Hard-coded strings, paths, magic numbers
   - Resources not disposed (`Bitmap`, `Image`, streams, camera objects)
   - Blocking calls on the UI thread
   - Missing error handling (empty `catch`, no validation)
   - Bad control names (`button1`, `textBox3`, `label7`)
   - UI problems (fixed sizes, no Anchor/Dock, no tab order, no DPI awareness)
9. Run `dotnet list package --outdated --vulnerable` if SDK-style, otherwise note packages
   that are old.
10. Write `docs/AUDIT.md` with sections: Overview, Structure, Dependencies, Features,
    Build result, Findings (by category), Risks, Quick wins.

## ACCEPTANCE CHECKS
- [ ] `docs/AUDIT.md` exists and contains every section listed in step 10.
- [ ] `PROGRESS.md` Environment section is filled.
- [ ] `git status` shows only `docs/AUDIT.md` and `PROGRESS.md` as changes beyond the initial import.
- [ ] No source file was modified (`git diff --stat` against the import commit shows only docs).

## FINISH PROCEDURE
1. Set Phase 1 to `DONE` in `PROGRESS.md` with date and notes (build result in one line).
2. Commit: `docs: add project audit`. Tag: `phase-01-done`.
3. If the build is impossible on this machine, set Phase 1 to `DONE` but put a clear note in
   "Open questions" so the owner knows later phases may need Windows.
4. Print the STANDARD FINISH MESSAGE and STOP.
