# PHASE 02 — REPOSITORY HYGIENE (no code changes)

## Goal
Add the standard files a professional repository has. Source code stays untouched.

## Prerequisites
Phase 1 is `DONE`.

## Scope (files you may create/edit)
`.gitignore`, `.gitattributes`, `.editorconfig`, `LICENSE`, `README.md`, `CHANGELOG.md`,
`CONTRIBUTING.md`, `.github/ISSUE_TEMPLATE/*`, `.github/pull_request_template.md`,
`PROGRESS.md`.

## Out of scope
Any `.cs`, `.csproj`, `.sln`, `.resx` file. No CI yet (Phase 11). No Dependabot yet.

## Steps
1. `.gitignore`: use the standard **Visual Studio / .NET** template (ignores `bin/`, `obj/`,
   `.vs/`, `*.user`, `packages/`, `TestResults/`, etc.). If any ignored file is already tracked,
   run `git rm -r --cached <path>` for those only.
2. `.gitattributes`: `* text=auto`, and mark `*.sln`, `*.csproj` as `text eol=crlf`; `*.png`,
   `*.jpg`, `*.ico` as `binary`.
3. `.editorconfig`: C# conventions: 4 spaces, UTF-8, final newline, `var` usage preferences
   moderate, `_camelCase` private fields, PascalCase for members. Do **not** reformat any code
   in this phase.
4. `LICENSE`: check whether one exists. If not, create an **MIT** license with the
   copyright holder `AMRZueib` and the current year, and add the question
   "Is MIT the license you want?" to `PROGRESS.md` > Open questions (do not stop for it).
5. `README.md` (temporary skeleton, will be completed in Phase 11): project title, 2-3 line
   description, "Status: under modernization", features list taken from `docs/AUDIT.md`,
   "How to build" (use the real result from the audit), license.
6. `CHANGELOG.md` in Keep a Changelog format with an `[Unreleased]` section.
7. `CONTRIBUTING.md`: short: how to build, branch/commit conventions, run tests.
8. Issue templates (bug report, feature request) and a PR template, short and in English.

## ACCEPTANCE CHECKS
- [ ] All files in the Scope list that are required (steps 1-8) exist.
- [ ] `git status` is clean after the commit and `bin/`, `obj/`, `.vs/` are not tracked
      (`git ls-files | grep -E "(^|/)(bin|obj|\.vs)/"` returns nothing).
- [ ] `git diff phase-01-done --stat` shows **no** `.cs`, `.csproj`, `.sln`, `.resx` changes.
- [ ] The project still builds exactly as it did in Phase 1.

## FINISH PROCEDURE
1. Update `PROGRESS.md` (Phase 2 = `DONE`).
2. Commit: `chore: add repository hygiene files`. Tag: `phase-02-done`.
3. Print the STANDARD FINISH MESSAGE and STOP.
