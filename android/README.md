# QR Tool for Android

**[Download QR Tool 1.0.0 Stable for Android 8+ (APK)](https://github.com/AMRZueib/QR-Barcode-generation/releases/download/android-stable-1.0.0/QR-Tool-1.0.0.apk)** · [Checksums and release notes](https://github.com/AMRZueib/QR-Barcode-generation/releases/tag/android-stable-1.0.0) · [Send feedback](https://github.com/AMRZueib/QR-Barcode-generation/issues/new?template=android-beta.md)

The [signed stable APK](../CODE_SIGNING.md) installs alongside QR Tool Beta. Stable builds use a separate package and signing certificate. Use sample data when reporting problems on GitHub.

<img src="../fastlane/metadata/android/en-US/images/phoneScreenshots/1.png" width="260" alt="Custom logo and PNG output"> <img src="../fastlane/metadata/android/ar/images/phoneScreenshots/2.png" width="260" alt="Arabic reader and editor">

The native Android client works offline on Android 8.0 and newer. It uses Java, CameraX, AndroidX and ZXing Core. No Google Play Services, API keys or .NET workload are required. The older .NET preview in `src/QrTool.Android` is retained for reference.

## Use

- Choose **Scan QR** for live scanning. Camera access is requested on demand. Use **Open image** for saved pictures and multiple codes. Copy or share results explicitly.
- Scanned links, numbers, SMS, email, coordinates, contact cards and calendar events offer an action after review. Calls open the dialer. Messages open a draft. Contacts and calendar entries open an editor. Copy and share use the original code, including all card fields. Unsupported codes remain text.
- Wi-Fi results show the network name and security type. Tap **Show password** to reveal the password. On Android 11 and later, **Add network in Android** sends the selected configuration to the system for confirmation. Check the result dialog and use Wi-Fi settings to verify connectivity. Older devices and unsupported security types offer Wi-Fi settings for manual setup.
- Select text, URL, Wi-Fi, email, phone, SMS, coordinates or contact. An empty Wi-Fi password represents an open network. Anyone who scans a Wi-Fi code can read its credentials.
- Choose **Colors & logo** for a dark foreground, lighter background and optional logo. The size slider covers 10–24%. The app attempts to decode the finished code and reports any reduction or omission of the logo. Try the exported image on another device before printing.
- Save a 1024 × 1024 PNG through the document picker or choose a destination in the Android share sheet.

## Source build

Use OpenJDK 21, SDK platform 36, build-tools 36.0.0 and Gradle 9.3.1. Set `ANDROID_HOME` to the SDK location. The distribution URL and SHA-256 are pinned in [gradle-wrapper.properties](gradle/wrapper/gradle-wrapper.properties). Use an installed Gradle as in [CI](../.github/workflows/android.yml). No wrapper JAR is required.

From the repository root run

```sh
gradle -p android :app:testDebugUnitTest :app:lintRelease :app:assembleDebug :app:assembleRelease
```

- Local test build — `android/app/build/outputs/apk/debug/app-debug.apk` uses a local debug key and the separate ID `io.github.amrzueib.qrtool.dev`.
- Public beta — `gradle -p android :app:assembleBeta` creates an unsigned, non-debuggable APK under `android/app/build/outputs/apk/beta/`. Sign it separately with the beta key for GitHub distribution.
- Unsigned release — `android/app/build/outputs/apk/release/app-release-unsigned.apk` uses `io.github.amrzueib.qrtool`. Do not install or upload the debug build as a production release.

## Device checks

On an Android 11+ test device, install the debug APK and the matching test APK. The test generates synthetic codes, decodes them, clicks the result buttons and intercepts outgoing intents before dispatch. It runs in the debug app process and replaces the current screen.

```sh
gradle -p android :app:installDebug :app:installDebugAndroidTest
adb shell am instrument -w io.github.amrzueib.qrtool.dev.test/io.github.amrzueib.qrtool.ActionChecks
```

## F-Droid

The [MIT license](../LICENSE) covers the original project sources. CameraX, AndroidX and ZXing Core are distributed under Apache 2.0. Source dependencies resolve through Google Maven and Maven Central. See the [privacy policy](../PRIVACY.md) and [store metadata](../fastlane/metadata/android).

The first stable binary uses `android-stable-1.0.0`. Earlier `android-v*` tags identify source previews. Desktop tags use a different namespace. Pin the full source commit in the fdroiddata build recipe, select `android/app` as the subdirectory and use the default Gradle release. The intended distribution channel builds and signs its own APK. No developer certificate, binary download or custom repository is required. Inclusion is subject to F-Droid review.
