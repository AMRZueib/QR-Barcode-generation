# PHASE 10 — LOCALIZATION (English + Arabic) AND ACCESSIBILITY

## Goal
The UI is available in English and Arabic (right-to-left), and is keyboard/screen-reader friendly.

## Prerequisites
Phase 9 is `DONE`.

## Scope
WinForms project resources, a language setting, `CHANGELOG.md`.

## Out of scope
Core logic, new features.

## Steps
1. Move **all** user-visible strings (labels, buttons, messages, tooltips, titles, error texts) into
   `Resources/Strings.resx` (English, default) and `Resources/Strings.ar.resx` (Arabic).
   Use a small `Loc` helper class: `Loc.T("key")`. No hard-coded visible strings may remain.
2. Provide professional, natural Arabic translations (Modern Standard Arabic, short and clear).
   Keep technical terms like "QR" unchanged.
3. Language selector (English / العربية) in a settings area; persist the choice in a simple user
   setting file (`%AppData%/<AppName>/settings.json`). Default: the system UI language if it is
   Arabic, otherwise English.
4. For Arabic: set `RightToLeft = Yes` and `RightToLeftLayout = true` on forms, verify the layout is
   mirrored correctly (no clipped text, icons/preview still sensible).
5. Applying the language may require reopening the form; implement a clean way (recreate main form).
6. **Accessibility:** set `AccessibleName`/`AccessibleDescription` on inputs and buttons, keep the tab order,
   make sure every button has a keyboard access key in both languages, check minimum contrast
   for custom colors.
7. Add a test or script that fails if `Strings.resx` and `Strings.ar.resx` have different key sets.

## ACCEPTANCE CHECKS
- [ ] Build and tests pass.
- [ ] Key-parity check between the two resource files passes.
- [ ] `grep` for string literals in `*.cs` form code finds no visible hard-coded UI text
      (acceptable: technical identifiers, file filters like "*.png", format names).
- [ ] Manual: switch to Arabic; every screen is mirrored and readable; switch back to English works.

## FINISH PROCEDURE
1. Update `PROGRESS.md` (Phase 10 = `DONE`).
2. Commit: `feat: add Arabic localization, RTL layout and accessibility`. Tag: `phase-10-done`.
3. Print the STANDARD FINISH MESSAGE and STOP.
