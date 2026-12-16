# Code signing policy

## Android stable

The GitHub release [QR Tool 1.0.0](https://github.com/AMRZueib/QR-Barcode-generation/releases/tag/android-stable-1.0.0) uses the package `io.github.amrzueib.qrtool` and a dedicated stable key. Run `apksigner verify --verbose --print-certs QR-Tool-1.0.0.apk` and compare the signer certificate SHA-256 with `66f8a176c4de2d618d2eeca642cc3fe5757a7f5fb6822a386ed4f7b99c928d5e`. The release checksum file verifies the individual APK. Keep using the same signing key for updates.

## Android public beta

GitHub beta APKs use a dedicated signing key and the package `io.github.amrzueib.qrtool.beta`. The certificate SHA-256 fingerprint is `e902bf92e778c83cea7560e13e0527b7f5d6278fd4e18abb1277b459bd1a108c`. Check the certificate with `apksigner verify --print-certs`. The checksum file in each beta release covers the APK itself.

## Current status

The public Windows downloads through **v1.0.2** are unsigned. No SignPath approval or certificate is claimed. Android development builds use a test key and a separate application ID. Gradle produces an unsigned release APK for independent builds. GitHub APKs are signed separately after the build.

For v1.0.2, download [SHA256SUMS.txt](https://github.com/AMRZueib/QR-Barcode-generation/releases/download/v1.0.2/SHA256SUMS.txt) alongside the installer. From that directory in PowerShell, compare the displayed hashes.

```powershell
Get-FileHash .\QrTool-1.0.2-win-x64-Setup.exe -Algorithm SHA256
Select-String 'Setup.exe' .\SHA256SUMS.txt
```

Matching hashes check the downloaded bytes against the release manifest. They do not authenticate a Windows publisher. For future signed installers, also check Properties → Digital Signatures and the signer named in the release notes.

## Responsibilities

- Committer and reviewer of outside contributions: [AMRZueib](https://github.com/AMRZueib).
- Signing approver: [AMRZueib](https://github.com/AMRZueib).

Before signing, every team member must enable multi-factor authentication on GitHub and SignPath. The owner reviews incoming changes, including build scripts and dependency updates. Signing requires explicit human approval for every release. Automation must never approve its own submission.

## Planned Windows signing

The proposed provider credit, applicable only after acceptance and successful signing, is **Free code signing provided by [SignPath.io](https://about.signpath.io/), certificate by [SignPath Foundation](https://signpath.org/)**.

1. Build from a reviewed version tag in this repository using GitHub Actions. Require passing tests, matching product and version metadata, and a verifiable link to the source commit.
2. Submit only our Windows executables from that build. Never submit third-party binaries separately. Check the approved signature, signer, timestamp and version before packaging the signed executable.
3. Build the Windows installer from that executable and submit the installer for approval. Test the signed setup, installed app and uninstaller. Stop publication if required signing or verification fails.
4. Generate hashes from the final files and document exactly which assets were signed. Prior unsigned releases remain unchanged.

See the [privacy policy](PRIVACY.md) and [SignPath Foundation conditions](https://signpath.org/terms). Report unexpected signatures or mismatched files through the [issue tracker](https://github.com/AMRZueib/QR-Barcode-generation/issues) without including private QR data.
