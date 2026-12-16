# QR Tool for Android

<img src="../fastlane/metadata/android/en-US/images/phoneScreenshots/1.png" width="260" alt="Custom logo and PNG output"> <img src="../fastlane/metadata/android/ar/images/phoneScreenshots/2.png" width="260" alt="Arabic reader and editor">

The native Android client works offline on Android 8.0 and newer. It uses Java, CameraX, AndroidX and ZXing Core. No Google Play Services, API keys or .NET workload are required. The older .NET preview in `src/QrTool.Android` is retained for reference.

## Use

- Choose **Scan QR** for live scanning. Camera access is requested on demand. Use **Open image** for saved pictures and multiple codes. Copy or share results explicitly.
- Wi-Fi results show the network name and security type. Tap **Show password** to reveal the password. On Android 11 and later, **Add network in Android** sends the selected configuration to the system for confirmation. Older devices and unsupported security types offer Wi-Fi settings for manual setup.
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
- Unsigned release — `android/app/build/outputs/apk/release/app-release-unsigned.apk` uses `io.github.amrzueib.qrtool`. Do not install or upload the debug build as a production release.

## F-Droid

The [MIT license](../LICENSE) covers the original project sources. CameraX, AndroidX and ZXing Core are distributed under Apache 2.0. Source dependencies resolve through Google Maven and Maven Central. See the [privacy policy](../PRIVACY.md) and [store metadata](../fastlane/metadata/android).

Use Android-specific tags of the form `android-v1.0.0`. Desktop tags use a different namespace. Pin the full source commit in the fdroiddata build recipe, select `android/app` as the subdirectory and use the default Gradle release. The intended distribution channel builds and signs its own APK. No developer certificate, binary download or custom repository is required. Inclusion is subject to F-Droid review.
