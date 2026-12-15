# QR Code Generator & Reader

[العربية](README.ar.md) · [Releases](https://github.com/AMRZueib/QR-Barcode-generation/releases) · [Changelog](CHANGELOG.md) · [MIT](LICENSE)

Create and read QR codes offline on Windows, Linux and macOS. Choose a content type, edit the details and watch the preview update. Switch between English and Arabic without losing your work.

![QR code generator with a live preview and export controls](docs/images/avalonia-main-en.png)

## Get the desktop app

Choose the ZIP matching your system on the [releases page](https://github.com/AMRZueib/QR-Barcode-generation/releases). If no release is listed yet, [build from source](#build-from-source). The archives include .NET. Extract the ZIP before starting the app.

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
