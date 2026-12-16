# QR Tool for Android · Preview

A native .NET 10 Android client for [QrTool.Core](../QrTool.Core). It targets Android 8.0 or newer on arm64 and x86_64. The project is built separately from the desktop solution so desktop developers do not need the Android workload.

<img src="../../docs/images/android-preview-ar.png" width="300" alt="Arabic QR editor and generated code on Android">

The language button switches between English and Arabic. Choose text, URL, Wi-Fi, email, telephone, SMS, coordinates or a contact. Generate a code and save it as a 1024 × 1024 PNG using the system picker. Open an image to read QR codes and copy individual results. A blank Wi-Fi password encodes an open network. Coordinates use a decimal point.

This preview reads saved images. It does not include live camera scanning, logo editing or SVG export. It has no network, camera or broad storage permissions. See the [privacy policy](../../PRIVACY.md).

## Build and test

Install the .NET 10 Android workload, Android SDK platform 36, build tools 36 and JDK 21. From the repository root run

```sh
dotnet publish src/QrTool.Android -c Release -o out/android
```

Use the generated `*-Signed.apk` on a test device. The default build uses a local development key and a separate `.preview` application ID. Do not distribute this build as a production update. A store release requires a stable signing identity and a production package ID.

For a smoke test, create a QR from a sample URL, save it in Downloads, open the saved image with the reader and compare the decoded text to the input. Repeat after changing languages. Confirm that changing a field clears an existing preview.
