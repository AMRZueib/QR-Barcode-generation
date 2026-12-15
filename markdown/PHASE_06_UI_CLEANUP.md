# PHASE 06 — CLEAN AND ORGANIZE THE FORMS

## Goal
Make the WinForms UI tidy, consistent, resizable, and maintainable. **No new features.**

## Prerequisites
Phase 5 is `DONE`; tests pass.

## Scope
`src/QrTool.WinForms` only: forms, designer files, resources, `Program.cs`.

## Out of scope
Core logic, new features, localization (Phase 10), adding UI libraries/themes.

## Steps
1. Take stock: list all forms/user controls and their purpose in `docs/ARCHITECTURE.md`.
2. **Rename controls** in the designer (use the Designer / careful rename) to meaningful names with
   type prefixes: `txtContent`, `btnGenerate`, `picQrPreview`, `btnSave`, `cmbErrorCorrection`,
   `lblStatus`. Update all references. Build after each form.
3. **Layout:** use `TableLayoutPanel`/`FlowLayoutPanel` or `Anchor`/`Dock` so the window resizes
   sensibly; set `MinimumSize`; the preview `PictureBox` uses `SizeMode = Zoom`.
4. Set `AutoScaleMode = Dpi` and `Application.SetHighDpiMode(HighDpiMode.SystemAware)` in
   `Program.cs` (use modern `ApplicationConfiguration.Initialize()` if available).
5. Set a logical **TabIndex** order, `AcceptButton`/`CancelButton`, and keyboard shortcuts
   (e.g. Ctrl+S save) with `&` access keys on buttons.
6. Separate concerns: event handlers only gather input, call Core, update UI. Move any leftover
   non-UI logic into small helper/service classes in the WinForms project.
7. **Disposal:** dispose old `Image`s before replacing them in `PictureBox`; use `using` for streams;
   dispose forms shown with `ShowDialog`.
8. Long operations (reading big images, camera) must not freeze the UI: use `async/await` with
   `Task.Run` for decoding.
9. User-friendly errors: replace raw exception dialogs with clear `MessageBox` text or a status label;
   log technical details with `Debug.WriteLine` (no logging framework yet).
10. Consistent fonts/margins/spacing; remove unused controls, events, `using`s, and commented-out code.
11. Enable `<Nullable>enable</Nullable>` **only if** the resulting warnings can be fixed in this phase
    without large changes; otherwise leave disabled and note it.

## ACCEPTANCE CHECKS
- [ ] `dotnet build -c Release` → 0 errors, and no **new** warnings vs Phase 5.
- [ ] `dotnet test` still passes.
- [ ] `grep -rnE "\b(button|textBox|label|pictureBox|comboBox|panel|groupBox)[0-9]+\b" src/QrTool.WinForms`
      → no matches (no default control names left).
- [ ] Manual check: window can be resized/maximized without overlapping or clipped controls;
      Tab key follows a logical order; all earlier features still work.

## FINISH PROCEDURE
1. Update `PROGRESS.md` (Phase 6 = `DONE`).
2. Commit(s): `refactor: clean up WinForms UI`. Tag: `phase-06-done`.
3. Print the STANDARD FINISH MESSAGE and STOP.
