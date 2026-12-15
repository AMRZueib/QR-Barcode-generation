# PHASE 03 — MIGRATE TO SDK-STYLE PROJECT + MODERN .NET (same behavior)

## Goal
Move the app from .NET Framework 4.7.2 (old-style `.csproj`) to a current **LTS .NET**
Windows Forms app with an SDK-style `.csproj`. The app must look and behave **exactly the same**.

## Prerequisites
Phase 2 is `DONE`. Machine must be Windows with a .NET SDK (see check below).

## Scope
The `.csproj`/`.sln`, `packages.config`, `App.config`, `Properties/AssemblyInfo.cs`, NuGet
package references, and the minimum code edits needed to compile.

## Out of scope
New features, refactoring, renaming, UI changes, moving logic to other files.

## Steps
1. **Pre-check:** `dotnet --list-sdks`. You need the newest installed **LTS** SDK that supports
   Windows Desktop (expected: `10.0.x`; at least `8.0.x`). If none is installed, set Phase 3 to
   `WAITING_OWNER`, ask the owner to install the .NET SDK (official download page), and STOP.
2. Commit the current state (safety) if there are uncommitted changes.
3. Back up the old project file: copy `*.csproj` to `*.csproj.old` temporarily (not committed).
4. Convert the `.csproj` to SDK-style:
   ```xml
   <Project Sdk="Microsoft.NET.Sdk">
     <PropertyGroup>
       <OutputType>WinExe</OutputType>
       <TargetFramework>net10.0-windows</TargetFramework> <!-- use the SDK's LTS version -->
       <UseWindowsForms>true</UseWindowsForms>
       <ImplicitUsings>enable</ImplicitUsings>
       <Nullable>disable</Nullable> <!-- enabled later, NOT in this phase -->
       <ApplicationIcon>(keep existing icon if any)</ApplicationIcon>
     </PropertyGroup>
   </Project>
   ```
   Keep the original assembly name, root namespace, icon, and startup object.
5. Remove old explicit `<Compile Include=...>` lists (SDK-style globbing handles them).
   Keep `.resx` and `.Designer.cs` pairings working.
6. Replace `packages.config` with `<PackageReference>` for each existing package, updating to the
   **latest stable** compatible version. For ZXing on modern .NET add the binding package that
   matches the imaging library used by the code (System.Drawing →
   `ZXing.Net.Bindings.Windows.Compatibility`). Verify package names on NuGet before adding.
7. Delete `packages.config`, `Properties/AssemblyInfo.cs` (only if duplicated by SDK
   auto-generation; otherwise set `<GenerateAssemblyInfo>false</GenerateAssemblyInfo>`).
8. Camera/webcam code (if any): if its library does not support modern .NET, STOP with
   `WAITING_OWNER` and propose 2 options in `PROGRESS.md`. Do not pick a replacement alone.
9. `dotnet restore` then `dotnet build -c Release`. Fix compile errors with the **smallest
   possible edits** (namespaces, removed APIs). Do not refactor.
10. Run the app (`dotnet run`) and verify manually that every feature listed in
    `docs/AUDIT.md` still works: generate a QR, save it, read a QR from an image.
    If the machine is headless, state that clearly and rely on build + Phase 5 tests later.
11. Add `<Version>0.1.0</Version>` (or the existing version) in the csproj.

## ACCEPTANCE CHECKS
- [ ] `dotnet build -c Release` → 0 errors.
- [ ] `TargetFramework` is a modern LTS `net*-windows` TFM; project is SDK-style.
- [ ] No `packages.config` remains; all packages are `PackageReference`.
- [ ] No behavior changes: manual smoke test result written in `PROGRESS.md`
      (generate, save, read).
- [ ] No unrelated file was modified (`git diff --stat` reviewed).

## FINISH PROCEDURE
1. Update `PROGRESS.md` (Phase 3 = `DONE`, note the final TFM and package versions).
2. Add a `CHANGELOG.md` entry under `[Unreleased] > Changed`.
3. Commit: `refactor: migrate to SDK-style project on modern .NET`. Tag: `phase-03-done`.
4. Print the STANDARD FINISH MESSAGE and STOP.
