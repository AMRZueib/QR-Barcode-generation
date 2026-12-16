# QR Code Generator & Reader

[العربية](README.ar.md) · [Releases](https://github.com/AMRZueib/QR-Barcode-generation/releases) · [Changelog](CHANGELOG.md) · [MIT](LICENSE)

Create and read QR codes offline on Android, Windows, Linux and macOS. Choose English or Arabic, customize colors and logos, then save or share the result.

| Platform | Get QR Tool |
| --- | --- |
| Windows x64 | [Setup 1.0.1](https://github.com/AMRZueib/QR-Barcode-generation/releases/download/v1.0.1/QrTool-1.0.1-win-x64-Setup.exe) |
| Linux x64 | [Debian / Ubuntu](https://github.com/AMRZueib/QR-Barcode-generation/releases/download/v1.0.1/qrtool_1.0.1_amd64.deb) · [Fedora](https://github.com/AMRZueib/QR-Barcode-generation/releases/download/v1.0.1/qrtool-1.0.1-1.x86_64.rpm) |
| macOS and portable desktop builds | [ZIP downloads and checksums](https://github.com/AMRZueib/QR-Barcode-generation/releases/tag/v1.0.1) |
| Android 8+ | [Source, screenshots and build instructions](android/README.md) · F-Droid listing pending submission |

![QR code generator with a live preview and export controls](docs/images/avalonia-main-en.png)

## Get the desktop app

[Code signing policy](CODE_SIGNING.md) · [Privacy policy](PRIVACY.md)

Download the installer for your system from the [latest release](https://github.com/AMRZueib/QR-Barcode-generation/releases/latest). The app includes .NET. All three installers target x64.

| Platform | Install from your downloads folder | Uninstall |
| --- | --- | --- |
| Windows | Run `QrTool-1.0.1-win-x64-Setup.exe` and select English or Arabic | Settings → Apps → Installed apps |
| Ubuntu / Debian | `sudo apt install ./qrtool_1.0.1_amd64.deb` | `sudo apt remove qrtool` |
| Fedora | `sudo dnf install ./qrtool-1.0.1-1.x86_64.rpm` | `sudo dnf remove qrtool` |

Windows setup installs for your account and adds a Start menu entry. A desktop shortcut is optional. Linux users can open the app from the applications menu or run `qrtool`. Close the app before upgrading. Uninstalling preserves your language preference.

The installers are unsigned. Windows may show an unknown publisher warning. Compare the file's SHA-256 hash with `SHA256SUMS.txt` from the release to check the download.

### Portable editions

Extract the ZIP matching your system before starting the app.

| System | Archive suffix | Start |
| --- | --- | --- |
| Windows x64 | `-win-x64.zip` | Open `QrTool.Avalonia.exe` |
| Linux x64 | `-linux-x64.zip` | Run `chmod +x QrTool.Avalonia` then `./QrTool.Avalonia` in a graphical session |
| macOS on Apple silicon | `-osx-arm64.zip` | Run the same two commands from Terminal |
| macOS on Intel | `-osx-x64.zip` | Run the same two commands from Terminal |

Linux needs desktop libraries including X11, fontconfig and FreeType. The macOS binaries are unsigned and unnotarized. The system may block them.

The Avalonia app is the default. The classic Windows edition (`-winforms-win-x64.zip`) remains available for compatibility and critical fixes. New interface work targets Avalonia. No removal date is set.

## Create a code

1. Choose text, URL, Wi-Fi, email, phone, SMS, location or vCard. Replace the example with your own details.
2. Choose colors and error correction. Keep the quiet zone enabled for easier scanning. Adding a logo selects level H. The generator checks readability and can shrink or omit the logo.
3. Export a 256, 512, 1024 or 2048 pixel PNG, save a scalable SVG or copy the preview. Scan the final result before printing.

Anyone who scans a Wi-Fi QR code can read the credentials. Share the image with care.

## Read an image

Select **Open reader**. Open an image, drop it into the window or paste it from the clipboard. Copy individual results when an image contains several codes. The reader handles QR codes in images. Camera capture and linear barcodes are outside this release.

![Reader showing a decoded URL](docs/images/avalonia-reader-en.png)

| Shortcut | Action |
| --- | --- |
| Ctrl+Enter / Ctrl+S | Generate / export PNG |
| Ctrl+O / Ctrl+V / Esc | Open, paste or close in the reader |

## Android

Use the camera or open an image. Review the result before opening a link, dialing, composing a message, saving a contact, adding an event, opening maps or requesting Wi-Fi setup. The app reports the Android response to Wi-Fi setup. You can also create eight types of codes and share a PNG.

<img src="fastlane/metadata/android/en-US/images/phoneScreenshots/1.png" width="230" alt="Android QR designer"> <img src="fastlane/metadata/android/en-US/images/phoneScreenshots/2.png" width="230" alt="Android QR reader">

## Build from source

Install the .NET 10 SDK and run these commands from the repository root.

```sh
dotnet run --project src/QrTool.Avalonia -c Release
dotnet test tests/QrTool.Core.Tests -c Release
dotnet test tests/QrTool.Avalonia.Tests -c Release
```

On Windows, `dotnet test QrTool.sln -c Release` covers the full solution. See [contributing](CONTRIBUTING.md), [architecture](docs/ARCHITECTURE.md) and [design decisions](docs/DECISIONS.md).

## Author’s note

> Use this program in a way that pleases God.

Released under the [MIT License](LICENSE) by AMRZueib.
