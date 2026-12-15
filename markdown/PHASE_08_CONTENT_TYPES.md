# PHASE 08 — CONTENT TYPES (URL, Wi-Fi, vCard, Email, Phone, SMS, Geo)

## Goal
Let the user generate QR codes from structured data instead of free text only.

## Prerequisites
Phase 7 is `DONE`.

## Scope
`QrTool.Core/Payloads/*`, tests, the generator form (a type selector + dynamic input panel),
`CHANGELOG.md`.

## Out of scope
Reader changes, export formats (Phase 9), localization (Phase 10).

## Payload formats (implement exactly; escape special characters as specified)
- **Text:** as is.
- **URL:** must start with `http://` or `https://`; if the user omits it, prepend `https://`.
- **Wi-Fi:** `WIFI:T:<WPA|WEP|nopass>;S:<ssid>;P:<password>;H:<true|false>;;`
  Escape `\`, `;`, `,`, `:` and `"` with a backslash in SSID/password.
- **Email:** `mailto:<address>?subject=<urlencoded>&body=<urlencoded>`
- **Phone:** `tel:<number>` (digits, `+`, spaces removed)
- **SMS:** `SMSTO:<number>:<message>`
- **Geo:** `geo:<lat>,<lon>` (validate lat −90..90, lon −180..180, invariant culture dot decimal)
- **vCard (3.0):** `BEGIN:VCARD / VERSION:3.0 / N / FN / ORG / TEL / EMAIL / URL / ADR / END:VCARD`
  with CRLF line endings and escaping of `,` `;` `\n`.

## Steps
1. Add `IQrPayload { string ToContent(); }` and one record/class per type above, with validation
   (throw `ArgumentException` with a clear message).
2. Add unit tests per type: exact expected string, escaping cases, invalid input, Arabic names in vCard
   (UTF-8), round-trip through generate → read.
3. UI: a `ComboBox` for the type; a panel that shows only the fields of the selected type
   (build panels in code or as user controls; keep each small). Live validation with an error label.
4. The existing free-text mode must keep working unchanged as the "Text" type.
5. Update `CHANGELOG.md`.

## ACCEPTANCE CHECKS
- [ ] `dotnet build` 0 errors; `dotnet test` all pass (new tests included, ≥ 20 new cases).
- [ ] For each type, a generated QR decodes back to the exact expected payload string.
- [ ] Invalid input shows a clear message and does not crash.
- [ ] Manual: scan the generated Wi-Fi/vCard QR with a phone and confirm it is recognized (note result,
      or note "not tested" if no phone available).

## FINISH PROCEDURE
1. Update `PROGRESS.md` (Phase 8 = `DONE`).
2. Commit: `feat: add structured QR content types`. Tag: `phase-08-done`.
3. Print the STANDARD FINISH MESSAGE and STOP.
