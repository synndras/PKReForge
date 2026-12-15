# Installing PKForge Nexus

PKForge Nexus 0.0.2 is an experimental Android development pre-release. Install it from the [v0.0.2 GitHub release](https://github.com/synndras/PKReForge/releases/tag/v0.0.2) after that release is published. Confirm the release asset is named `PKForgeNexus-0.0.2-android.apk` and published by this repository.

1. Download the APK to the Android device.
2. Open the downloaded APK. If Android asks, allow the browser or file manager to install unknown apps, then confirm the install.
3. Launch **PKForge Nexus**. Link a save folder through Android's system folder picker or open a single save file.

PKForge Nexus uses the independent application ID `com.synndras.pkforgenexus`. The original PKForge application ID `org.pkforge.app` remains a separate app, and installing Nexus does not replace it. Android keeps preferences, secure storage, databases, caches, and private app files separate by application ID. SAF folder access belongs to each Android app, so choose any emulator or mirror folders again in Nexus; the original app's granted access is not transferred. Intentional folders chosen in Nexus remain user-selected shared locations.

Keep the original save and make an independent backup before editing. Close the game or emulator that owns a save before opening or changing it in PKForge. Review the restore-point details before writing changes. PKForge validates saves and creates restore points before its supported writes, but an experimental build has not been fully device-tested.

## Compatibility notes

- This release is an independent installation. It does not update or uninstall `org.pkforge.app`.
- Fulldex scanning recognizes documented `.sav` candidates and validates file contents with the PKForge engine. No real Fulldex device sample was available for this release.
- Linked Valhall Native saves are read-only. ZIP and directory import/export are not implemented.
- Spanish localization and runtime language switching are not implemented. Most interface text is English.
- The portrait changes cover the home game library, the Box Editor, contextual home controls, and PadMenu submenus. Other custom-rendered screens may still need device-specific adaptation.
- Engine tests have 19 known baseline Generation 7 `Zukan7` Debug assertion failures; Release tests pass. See the release notes and implementation audit.

For source builds, see the [repository README](../README.md) and Microsoft's [MAUI installation instructions](https://learn.microsoft.com/dotnet/maui/get-started/installation/).
