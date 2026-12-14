# PKForge Nexus 0.0.1 - Initial Public Development Pre-release

PKForge Nexus is an experimental Android fork of PKForge. This first public pre-release carries the existing PKForge save-editing engine and begins adding launcher discovery and small-screen layout improvements. It is not a stable release.

## Included in this pre-release

- PKForge Nexus branding and Android application ID `org.pkforge.app`.
- Stable source IDs and SAF folder discovery for Valhall Native, Fulldex, and manual folders.
- Engine validation of discovered save-file contents.
- Valhall-linked saves marked read-only with SAF write rejection.
- Home, Save Library, and main Box Editor responsive layout changes.
- Save Library search, game/generation/source/access filters, and recent-first sorting.

## Integration status

- **Valhall Native:** User-selected SAF folders can be scanned. Linked saves remain read-only. Valhall ZIP backup import/export and directory import/export are not implemented; no direct write-back is claimed.
- **Fulldex:** The scanner prefilters documented `.sav` candidates and then validates bytes with the PKForge engine. `.dsv`/`.duc` files are not treated as native Fulldex saves. No real device save sample was available, so real-device compatibility is unverified.
- **Localization:** There is no complete Spanish catalog or runtime language switch. Most UI and Skia-rendered text remains in English.
- **Responsive UI:** Home, Save Library, and the main Box Editor received responsive changes. Other pages, dialogs, custom-drawn scenes, and physical-device breakpoints remain unverified.

## Verification

- Domain Release tests: **1,948 passed, 0 failed, 0 skipped**.
- Engine Debug tests: **2,196 passed, 19 failed, 0 skipped**. The 19 failures are the same tests reproduced on the clean baseline. They surface PKHeX `Zukan7`'s debug assertion when tests clone or reopen generated blank Generation 7 saves. No validation assertion was bypassed.
- Engine Release tests: **2,215 passed, 0 failed, 0 skipped** on both the current checkout and clean baseline.
- The full list of failing tests, common assertion, call path, and baseline comparison are documented in `docs/REFORGE_IMPLEMENTATION.md`. Raw TRX reports are retained in the development workspace and are not included in the release source.
- Static whitespace checks: `git diff --check` and `git diff --cached --check`.
- Debug and signed Release Android builds completed with 0 warnings/errors. The fresh APK is 86,083,787 bytes with SHA-256 `A93B9847CDBF75AB2511C5CFC88A9CE70BF9F44B709C864EFC57D8BA1E38430E`; signature verification passed with the release certificate configured in the tag workflow. Metadata: `org.pkforge.app`, version `0.0.1`, version code `325`, min SDK 21, target SDK 36, architecture `arm64-v8a`. No physical-device smoke test was performed.

## Save safety

Keep independent copies of original saves. Close the owning game or emulator before editing a save. Valhall-linked sources are read-only in this build. Save writes must pass engine validation and create a restore point; retain the original file until the edited save has been verified in its game.

## Install

After publication, download `PKForgeNexus-0.0.1-android.apk` from the [v0.0.1 release page](https://github.com/synndras/PKReForge/releases/tag/v0.0.1), open it on Android, and approve installation when prompted. If Android refuses to update an existing `org.pkforge.app`, preserve its app data and use the previous signed build rather than uninstalling without a backup. See [Installation](INSTALLATION.md) for details.
