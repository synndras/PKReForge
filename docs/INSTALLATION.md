# Installing PKForge Nexus

PKForge Nexus 0.0.1 is an experimental Android development pre-release. Install it only from the [v0.0.1 GitHub release](https://github.com/synndras/PKReForge/releases/tag/v0.0.1) after that release is published. Confirm the release asset is named `PKForgeNexus-0.0.1-android.apk` and published by this repository.

1. Download the APK to the Android device.
2. Open the downloaded APK. If Android asks, allow the browser or file manager to install unknown apps, then confirm the install.
3. Launch **PKForge Nexus**. Link a save folder through Android's system folder picker or open a single save file.

Keep the original save and make an independent backup before editing. Close the game or emulator that owns a save before opening or changing it in PKForge. Review the restore-point details before writing changes. PKForge validates saves and creates restore points before its supported writes, but an experimental build has not been fully device-tested.

## Compatibility notes

- The application ID is `org.pkforge.app`. A previously installed build with the same ID can only be upgraded when Android accepts its signing certificate. If the update is rejected, do not uninstall an existing build until its private data has been backed up; uninstalling can erase app data.
- Fulldex scanning recognizes documented `.sav` candidates and validates file contents with the PKForge engine. No real Fulldex device sample was available for this release.
- Linked Valhall Native saves are read-only. ZIP and directory import/export are not implemented.
- Spanish localization and runtime language switching are not implemented. Most interface text is English.
- Responsive changes cover Home, Save Library, and the main Box Editor layout; the whole app has not been audited on physical devices.
- Engine tests have 19 known baseline Generation 7 `Zukan7` debug-assert failures. They reproduce on the clean upstream baseline; see the release notes and implementation audit.

For source builds, see the [repository README](../README.md) and Microsoft’s [MAUI installation instructions](https://learn.microsoft.com/dotnet/maui/get-started/installation/).
