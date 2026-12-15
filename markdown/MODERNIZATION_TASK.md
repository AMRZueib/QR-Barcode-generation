# MODERNIZATION_TASK.md — MASTER INSTRUCTIONS (read this first, every session)

You are an AI coding agent working on a local copy of the project
**AMRZueib/QR-Barcode-generation**: a Windows Forms QR / barcode generator and reader
written in C# on .NET Framework 4.7.2.

The owner has split the work into **numbered phases**. Each phase has its own file in
this folder (`PHASE_01_...md`, `PHASE_02_...md`, ...). The current status of every phase is
in `PROGRESS.md`.

## THE ONLY WORKFLOW YOU ARE ALLOWED TO FOLLOW

1. Read this file completely.
2. Open `PROGRESS.md`. Find the **first** phase whose status is not `DONE`.
3. If its status is `BLOCKED` or `WAITING_OWNER`, STOP now and tell the owner why. Do nothing else.
4. Open that phase's file and read it completely before touching anything.
5. Check that the previous phase is `DONE`. If not, STOP.
6. Execute the phase steps **in the written order**, one at a time.
7. Run every check in the phase's "ACCEPTANCE CHECKS". All must pass.
8. Do the phase's "FINISH PROCEDURE" (update `PROGRESS.md`, commit, tag).
9. **STOP.** Print the finish message. Do NOT start the next phase, even if it looks easy.
   The owner will start the next phase in a new session.

## HARD RULES (breaking any of these is a failure)

- **Do only what the current phase file says.** No extra refactors, no extra features, no
  "while I'm here" improvements, no renaming things the phase did not mention.
- **If something is unclear or missing, do not guess.** Write the question in `PROGRESS.md`
  under "Open questions", set the phase to `WAITING_OWNER`, and STOP.
- **Never delete or overwrite the owner's original files without a git commit made first.**
  Always commit the current state before a risky step so it can be rolled back.
- **Do not change application behavior** unless the phase explicitly says so.
- **Do not add NuGet packages** that are not listed in the phase file. If you think one is
  needed, ask (see above).
- **Do not hallucinate APIs.** Before using a library method, check the real package
  (IntelliSense/XML docs, `dotnet build` errors, or the library's official docs).
  Verify versions with `dotnet list package` / the current NuGet listing.
- **Never commit** `bin/`, `obj/`, `.vs/`, `*.user`, secrets, or personal files.
- **Build must succeed** before every commit: `dotnet build` (or `msbuild` for phases that
  still use the old project format; the phase file says which).
- **If a check fails**, fix it and re-run. After **3 failed attempts** on the same problem,
  set the phase to `BLOCKED`, describe the error precisely in `PROGRESS.md`, and STOP.
- Write code, comments, commits, and docs in **English**.
- Commit messages follow Conventional Commits: `feat:`, `fix:`, `refactor:`, `docs:`,
  `chore:`, `test:`, `ci:`.

## GIT CONVENTIONS

- Work on branch `modernize` (create it from the current branch if it does not exist).
  If the folder is not a git repository, run `git init`, commit everything as
  `chore: import original project` first, then create the branch.
- One or more commits per phase, then one **tag** at the end: `phase-NN-done`
  (example: `phase-03-done`). This lets the owner roll back to any phase.
- Never force-push. Never rewrite history. Never push unless the owner asks.

## ENVIRONMENT CHECK (do this in Phase 1, re-check if a build fails mysteriously)

- Run `dotnet --list-sdks` and `dotnet --info`. Record the result in `PROGRESS.md`.
- Windows Forms builds only on Windows. If the machine is not Windows, say so in
  `PROGRESS.md`; phases that need a Windows build become `WAITING_OWNER`.

## PHASE LIST (order is mandatory)

| # | File | Goal |
|---|---|---|
| 1 | PHASE_01_AUDIT.md | Read-only audit + baseline build |
| 2 | PHASE_02_REPO_HYGIENE.md | Repo files (gitignore, editorconfig, license, README skeleton) |
| 3 | PHASE_03_MODERN_DOTNET.md | Migrate to SDK-style project + modern .NET (same behavior) |
| 4 | PHASE_04_EXTRACT_CORE.md | Move QR logic out of the forms into a UI-free Core library |
| 5 | PHASE_05_TESTS.md | Unit tests for Core (safety net) |
| 6 | PHASE_06_UI_CLEANUP.md | Clean and organize forms, naming, layout, disposal |
| 7 | PHASE_07_LOGO_FEATURE.md | Image/logo in the center of the QR |
| 8 | PHASE_08_CONTENT_TYPES.md | URL / Wi-Fi / vCard / email / phone / SMS / geo |
| 9 | PHASE_09_IO_IMPROVEMENTS.md | Export formats, clipboard, drag & drop, multi-QR reading |
| 10 | PHASE_10_LOCALIZATION.md | English + Arabic (RTL), accessibility |
| 11 | PHASE_11_CI_DOCS_RELEASE.md | CI, full README (EN + AR), docs, release prep |
| 12 | PHASE_12_CROSS_PLATFORM_STUDY.md | Written comparison, then WAIT for the owner's decision |

Phase 13+ (Avalonia / MAUI) do **not exist yet**. Do not invent them. They will be written by
the owner after Phase 12.

## STANDARD FINISH MESSAGE (print exactly this shape when a phase ends)

```
PHASE NN COMPLETE.
Summary: <2-4 lines of what changed>
Checks: <list of checks and PASS/FAIL>
Commit/tag: <hash> / phase-NN-done
Next phase: PHASE_(NN+1)_... — start it in a new session.
Questions for the owner: <none or list>
```
