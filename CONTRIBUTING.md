# Contributing

Thank you for your interest in improving QR-Barcode-generation.

## How to build

Install the .NET 10 SDK. Build the desktop app with `dotnet build src/QrTool.Avalonia -c Release`. On Windows, build the full solution with `dotnet build QrTool.sln -c Release`.

## Branch and commit conventions

- Create a focused branch for each change.
- Use Conventional Commits: `feat:`, `fix:`, `refactor:`, `docs:`, `chore:`, `test:`, `ci:`.
- Do not rewrite or force-push shared history.

## How to run tests

```
dotnet test "QrTool.sln" -c Release
```

For cross-platform checks run `dotnet test tests/QrTool.Core.Tests -c Release` and `dotnet test tests/QrTool.Avalonia.Tests -c Release`. The xUnit suites cover QR round-trips for text
and Unicode, all error-correction levels, colors, validation, structured payloads, logo behavior,
exact PNG sizes, SVG validity, multi-code reading, and English/Arabic resource parity. All tests
must pass before a change is submitted.

## GitHub Actions

- Desktop changes on pushes and pull requests to `main` run CI on Windows and Linux. Installer packaging starts once both desktop packages pass their smoke tests. macOS runs separately.
- Changes under `android/` or to its workflow run Android checks independently.
- Changes limited to Markdown, `docs/`, `markdown/`, `android/docs/` or Fastlane store metadata skip automatic builds. For mixed changes, the code paths determine which checks run.
- To check a branch manually, select **CI**, **macOS** or **Android** under **Actions** and choose **Run workflow**.
- Desktop release tags still require all platform packages and installers before publication.

## Pull requests

- Keep each pull request focused on one topic.
- Describe what changed and why.
- Include the build command and result in the description.
- Do not commit `bin/`, `obj/`, `.vs/`, `*.user`, secrets, or personal files.
- Update `README.md`, `CHANGELOG.md`, and `docs/` when behavior or usage changes.
