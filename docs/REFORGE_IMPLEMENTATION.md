# PKForge Nexus implementation audit

## Baseline

- Audited the `ReForge` branch at `8014a2533e6563fa9c659397c0c7e4ecf5b3960f` (`v3.2.4`). It was clean and matched `origin/ReForge`; no pre-existing user changes were present. Work stays on this branch.
- The existing MAUI solution is split across Domain, Infrastructure, Engine, Chrome (SkiaSharp drawing), and App. The Android app registers SAF document and folder access, `AndroidEmulatorScanner`, the save engine, backup services, and watched-root persistence in `MauiProgram`.
- `EmulatorKind` values are persisted in watched roots. The existing enum explicitly requires append-only numeric values. `DetectedSave` and `IEmulatorDetectionService` are the central scan model and API. Android scanning uses SAF, bounded recursive traversal, an engine parse of candidate bytes, diagnostics, and a cache; `SaveSessionService` and `SafeSaveWriter` provide the current engine validation, backup, restore-point and guarded-write paths.
- SAF save writes use `rwt` (truncate/write) and fail closed when the document provider does not support that mode. Folder file access has a separate non-overwriting `WriteBesideAsync` route. Keep these safeguards when adding providers.
- Tests are split between `PKForge.Domain.Tests` and `PKForge.Engine.Tests`; existing suites cover detection heuristics, scan layouts, identity, save round-trips, write safety, and restore points.

## UI and localization

- UI screens are primarily C#-built MAUI views plus a substantial custom SkiaSharp Chrome and painters. UI text is spread through views, ViewModels, dialogs, and painter strings; there is no `.resx`, centralized localization catalog, or runtime language selector in the audited branch. Translating XAML resources alone would not cover the app.
- `HomePage` owns the current link-source chooser and settings menus. `SavePickerViewModel` scans persisted `WatchedRoot`s and builds the shelf. `SaveLibraryPage` displays save details and filters.
- `MainActivity` now requests `Sensor` so Android can rotate between portrait and landscape. Home destination cards, the save library list/detail pane, and the box/editor side panel respond to measured window dimensions; the box screen exposes a compact `Edit`/`Box` switch in portrait. This does not yet adapt every coordinate-based Skia page, dialog, secondary display, or gamepad path, so phone-wide responsive behavior remains incomplete.
- The manifest does not add broad storage access. Android integrations use SAF grants, which is the right basis for selected launcher folders.

## External source research

- Re-inspected current Valhall Native at `e19d480fd540dc6edc80e31a238319d788921955`, including [`docs/guides/saves.md`](https://github.com/NeeKinG-bot/valhall-native/blob/main/docs/guides/saves.md), `SaveZip.java`, `SaveStore.java`, and `SaveGuard.java`. The default release package ID is `dev.nxnative.android`. A title's save is a directory under `Android/data/<app>/files/saves/<title ID>` plus sibling `<title ID>_device` when present; user-picked folders and shared `save-backups/<title ID>` are also supported. Valhall's ZIP is a tree backup (`<name>/main/**`, optional `device/**`, and `<name>.manifest.tsv`), not one PKHeX byte-array save. Its own importer stages ZIP/folder input, rejects zip-slip paths, limits archives to 100,000 files/4 GiB, validates manifest paths/sizes/SHA-256, locks the title save, refuses while the game runs, and backs up the live save before replacement. This is Valhall's internal flow; there is no documented third-party API. PKForge has no representative Valhall backup fixture or format adapter, so accepting its ZIP as a PKForge save or flattening its tree would be unsafe.
- Re-inspected current [Fulldex README and save guide](https://github.com/mamesj/fulldex). The package ID is `io.github.mamesj.pokemonds`. ROMs in a shared ROM folder normally use its `saves/` child; imported ROMs can use the app's `Android/data/io.github.mamesj.pokemonds/files`; users can choose **Settings → Game List → Saves Folder**, which copies saves without replacing existing destination files. The documented file format is a plain `.sav`, with names such as `black2.sav`, `soulsilver.sav`, `platinum.sav`, and language suffixes such as `black2-es.sav`. The guide says `.dsv` and `.duc` must be converted before use. Accordingly Fulldex scanning now admits `.sav` candidates only and still parses the file bytes with PKForge's existing engine. No genuine Fulldex-generated save sample or device folder is available in this checkout.

## Implementation direction

- Preserve `EmulatorKind` numeric values and `DetectedSave` compatibility. Introduce native/manual sources as appended IDs and keep Android access behind SAF. Fulldex `.sav` files can use the existing byte-validation pipeline; filenames are hints only. Valhall's directory-tree and ZIP backup formats must be parsed only through an explicit import/read path, and writes must remain disabled unless an atomic, verified replacement path is available.
- Add Spanish through a shared runtime catalog that can be called from MAUI, ViewModels, dialogs, and SkiaSharp renderers. Persist the preference while keeping English and system-language fallback. A complete UI-string migration is cross-cutting and should be measured by a string audit rather than a small translated subset.
- Make application branding say PKForge Nexus and version the fork as `0.0.1` without changing the PKForge engine version. Preserve upstream and third-party attribution, GPL files, and existing save data keys.

## Status

The implementation pass on this checkout has appended stable IDs 14–16 for Valhall Native, Fulldex, and manual folders, adapted the existing scanner through a Domain-level source-provider contract, added SAF folder entry points for those sources, and made the catalog's Valhall capability explicitly read-only. Detected saves now carry and show their access mode; Android SAF preflight and the final write both reject a Valhall-linked document, before creating a backup or opening a truncating descriptor. Fulldex `.sav` candidates are filtered before scanning and still validated by the existing engine against their bytes. The app and README now identify this fork as PKForge Nexus `0.0.1` pre-release; Android's version code remains monotonic at 325.

Pass 2 adds responsive breakpoints and UI layouts for the Home navigation, Save Library list/detail flow, and the main box/editor panel. The Save Library now filters by text (title, game, trainer, file, or source), game, generation, source, and access mode, and can sort newest first. This remains a partial screen adaptation: many modal flows, editor subpages, settings, and custom Skia scenes still need phone-specific layout work. The source-selection menu and Save Library retain the existing cartridge-oriented design system; a full Nexus visual redesign is not complete.

The Valhall direct folder scan remains read-only, and SAF write preflight plus write-time checks refuse documents under a linked Valhall tree before a backup or truncating write. It can discover an engine-parseable `main` file or supported raw save in a user-granted folder. ZIP/directory backup import, staged editing of extracted files, compatible ZIP export, device-save preservation, and user workflow instructions are not implemented. Fulldex folder scanning now admits `.sav` candidates only and relies on `ISaveEngine.TryDescribe` to validate bytes; synthetic filename tests cover `black2.sav`, `soulsilver.sav`, `platinum.sav`, and `black2-es.sav`, but no real Fulldex-generated sample or device folder was tested. Existing Save Library copy/write flows use SAF and backup before writes; source-specific permission revocation and provider-level partial-write tests are absent.

Spanish localization is still unimplemented: there is no persistent runtime language selector or complete Spanish resource catalog, and visible UI/Skia text remains largely hardcoded English. The application can rotate, but live device testing, split-screen validation, accessibility/inset review across screens, and screenshot-based visual review remain outstanding.

## Verification (2026-12-13)

- `git diff --check`: passed.
- `dotnet test tests/PKForge.Domain.Tests/PKForge.Domain.Tests.csproj -c Release`: passed, 1,948 tests, 0 failures, 0 skipped (2m29s). The previous Debug run also passed 1,948/1,948.
- `dotnet test tests/PKForge.Engine.Tests/PKForge.Engine.Tests.csproj`: 2,196 passed, 19 failed, 0 skipped. The test host translates `Debug.Fail` into `DebugAssertException` at PKHeX `Zukan7..ctor`; the asserted condition at `external/PKHeX/PKHeX.Core/Saves/Substructures/PokeDex/Zukan7.cs:36` is `!SAV.State.Exportable || ReadUInt32LittleEndian(Data) == MAGIC`, where `MAGIC` is `0x2F120F17`. The traces show test save cloning/reopening constructing `SaveBlockAccessor7SM` or `SaveBlockAccessor7USUM`, then `Zukan7`, then the failing assertion. One representative trace continues through the `SAV7USUM` memory constructor and `MysteryGiftSlotTests.Reload` after a serialized generated blank save. The same test names and common assertion occur in the baseline and current TRX artifacts under `work/iter3-baseline-results/` and `work/iter3-current-results-final/`; those TRX files retain the individual failure messages and stack traces. The failing tests are:

  - `Gen67SaveFeatureTests.FestivalCoinsRankRewardsAndPhrasesRoundTrip`
  - `Gen67SaveFeatureTests.FestivalFacilityTypeClampsColourAndColourRoundTrips`
  - `Gen67SaveFeatureTests.ZygardeCollectAllSunMoonRaisesBothCounters`
  - `Gen67SaveFeatureTests.ZygardeCollectAllUltraKeepsTotalAndSyncsRecord`
  - `Gen67SaveFeatureTests.ZygardeResetPutsCellsBackAsAvailable`
  - `HallOfFameServiceTests.Gen7StoresSpeciesForFirstAndLatestTeams`
  - `MysteryGiftSlotTests.DeletePacksSlotsAndSurvivesReload(version: SN)`
  - `MysteryGiftSlotTests.DeletePacksSlotsAndSurvivesReload(version: US)`
  - `MysteryGiftSlotTests.ReceivedFlagsRoundTrip(version: SN)`
  - `MysteryGiftSlotTests.ReceivedFlagsRoundTrip(version: US)`
  - `MysteryGiftSlotTests.WrittenCardSurvivesSaveAndReload(version: SN)`
  - `MysteryGiftSlotTests.WrittenCardSurvivesSaveAndReload(version: US)`
  - `TrainerCardServiceTests.LastSavedRoundTripsToTheMinute(generation: 7)`
  - `TrainerCardServiceTests.StartAndFameDatesRoundTrip(generation: 7)`
  - `TrainerCardServiceTests.ThreeDsGeoRoundTripsWithNames(generation: 7)`
  - `TrainerCardServiceTests.UltraSunUltraMoonFlyDestinationsRoundTrip`
  - `TrainerStatsTests.CurrencyRoundTripsThroughTheSaveFileAndClamps(version: SN, kind: BP, max: 9999)`
  - `TrainerStatsTests.CurrencyRoundTripsThroughTheSaveFileAndClamps(version: SN, kind: FestaCoins, max: 9999999)`
  - `TrainerStatsTests.CurrencyRoundTripsThroughTheSaveFileAndClamps(version: UM, kind: FestaCoins, max: 9999999)`

- **Baseline comparison:** Created a separate detached worktree at the audited clean baseline `8014a2533e6563fa9c659397c0c7e4ecf5b3960f`, initialized its exact pinned PKHeX and Plugins submodules, and ran the full Engine suite there. Baseline also produced 2,196 passes and exactly these same 19 failed test names. A TRX comparison confirmed the failure sets are identical; `git diff 8014a253 -- src/PKForge.Engine tests/PKForge.Engine.Tests external/PKHeX` is empty. Thirteen unique failing test methods were run individually in the baseline worktree and reproduced the assertion; the same methods also failed individually in the current checkout. This establishes these test failures as pre-existing on the baseline, not regressions from ReForge. The invariant is the Gen 7 Pokédex block magic; the failing cases exercise tests that create synthetic blank saves and then clone or reopen them, yielding a dex block without the expected signature. This is a debug-only assertion path surfaced by the .NET test host, not evidence by itself that serialized retail saves are corrupt. No assertion, test expectation, fixture, or PKHeX source was altered.
- **Release Engine tests:** `dotnet test tests/PKForge.Engine.Tests/PKForge.Engine.Tests.csproj -c Release` passed 2,215/2,215 in the final current run. The clean baseline Release suite also passed 2,215/2,215. One earlier current Release run had a transient `AchievementBankFactsTests` timeout; that case passed when run individually on both checkouts, and the final full current run passed.
- **SDK and Android setup:** The project targets `net10.0-android`, package `Microsoft.Maui.Controls` 10.0.20; there is no `global.json`. The machine started with .NET SDK 10.0.301 and no MAUI/Android manifests. I installed Visual Studio Community 2026 18.13.12503.80 with its .NET/Android components. `dotnet workload restore src/PKForge.App/PKForge.App.csproj` succeeded and installed Android/MAUI 10 and 11 packs; the shell's default SDK is now 11.0.101. Android SDK platforms 34/35/36 and build-tools 36.0.0 are installed, JDK 17 is available, and NuGet.org is enabled.
- **Restore and compilation:** App restore succeeded. The first Debug build found a compile error in the newly added Save Library `SearchBar` initializer (`ClearButtonVisibility` is not supported by MAUI `SearchBar`); that initializer was removed. The next Debug build succeeded with 0 warnings and 0 errors. The signed Release build also completed with 0 warnings and 0 errors.
- **Local APK validation:** `aapt` identified package `org.pkforge.app`, version name `0.0.1`, version code `325`, min SDK 21, target/compile SDK 36, and `arm64-v8a`. `apksigner verify --print-certs` returned success. The generated artifact was 86,418,533 bytes. No Android device or emulator was connected, so installation and smoke testing were not performed.
- **Windows process signature warnings:** The user confirmed that the previously observed `wscript.exe`/`PointOfSaleSync.wsf` and the `MSBuild.exe` processes under `Windows\WebCache\PointOfSaleSync` and `Windows\INetCache\Antlr4Runtime` belong to their development activities. They remain at the same paths and report Authenticode `HashMismatch` with a Microsoft signer; the executable paths were not readable after the processes started. This is recorded as a signature-integrity warning, not classified as malware, and is not blocking this release resumption. No additional compromise evidence has been observed.
- **Release signing:** A fresh PKCS#12 release certificate was generated after the prior candidate and key were deleted. Four repository Actions secrets now contain this new keystore, passwords, and alias. The workflow verifies the new certificate fingerprint. GitHub CLI authentication is active as `synndras`.
- **Fresh Release APK:** `dist/PKForgeNexus-0.0.1-android.apk`, 86,083,787 bytes, SHA-256 `A93B9847CDBF75AB2511C5CFC88A9CE70BF9F44B709C864EFC57D8BA1E38430E`. `apksigner verify --print-certs` succeeded and matched the new workflow fingerprint; `aapt` reported `org.pkforge.app`, version name `0.0.1`, version code `325`, min SDK 21, target/compile SDK 36, and `arm64-v8a`. The Release assembly reports AssemblyVersion/FileVersion `0.0.1.0` and informational version `0.0.1-pre+8014a2533e6563fa9c659397c0c7e4ecf5b3960f`. `adb devices` listed no device, so install/smoke testing was not possible.

## Compatible Windows build setup

On Windows, install Visual Studio using Visual Studio Installer and include the **Mobile development with .NET** workload and Android SDK/API 36 components. This recovery used Visual Studio Community 2026 and `dotnet workload restore`; app restore and both Android configurations compiled. Keep a consistent workload installation source, because MAUI documents workload discovery problems when Visual Studio Installer and CLI installations are mixed. Alternatively, on a Windows .NET 10 SDK installation with official workload manifests available, use:

```powershell
dotnet workload install maui
dotnet workload list
dotnet restore src/PKForge.App/PKForge.App.csproj
dotnet build src/PKForge.App/PKForge.App.csproj -f net10.0-android
```

Microsoft's current [MAUI installation guidance](https://learn.microsoft.com/dotnet/maui/get-started/installation/) specifies `maui` for Windows/macOS and `maui-android` for Linux. Its [troubleshooting page](https://learn.microsoft.com/dotnet/maui/troubleshooting#cant-locate-the-net-maui-workloads) describes the Windows workload discovery issue.

The Release APK has been freshly built and locally verified. Publication will be verified after the tag workflow completes. The Engine Debug suite has 19 confirmed baseline failures. Full localization, app-wide responsive coverage, Valhall archive compatibility, real Fulldex samples/device validation, and physical-device smoke testing remain incomplete. Implementation and audit remain on `ReForge`.

## PKForge Nexus 0.0.2 — portrait adaptation and independent identity

- **Portrait Home library:** Added a two-column vertical `CollectionView` with the existing game artwork, title, trainer/playtime, emulator/access detail, selection, open, and long-press actions. Long titles wrap up to two lines and cards can grow. The landscape horizontal `ScrollView` and original cartridge tile fitting remain on the landscape path.
- **Portrait Box Editor:** The complete existing side panel is visible below the six-column box grid in portrait and scrolls vertically. Empty selections continue to show the idle prompt; non-empty selections show the same full editor. The landscape columns and their original dimensions remain unchanged.
- **Portrait actions and menus:** Home's existing six contextual actions are distributed over two portrait rows. `PadMenuPaint` switches to a height-based, single-column portrait canvas with larger touch rows and wrapped labels. The landscape hint bar and original 1920-unit submenu geometry remain unchanged.
- **Independent Android identity:** `ApplicationId` is `com.synndras.pkforgenexus`, display name `PKForge Nexus`, version `0.0.2`, code `326`; the original `org.pkforge.app` identity remains in historical v0.0.1 notes. Android package-private storage, preferences, secure storage, cache, and database paths resolve under the new application package. Broadcast actions were namespaced to Nexus. SAF grants are Android-package-specific and must be selected again in Nexus; the app's user-selected folder workflows remain available.
- **Identity conflict check:** The target ID did not occur in the application source or repository, and GitHub code search returned no matches at implementation time.
- **Validation:** Release Domain tests passed 1,948/1,948; Release Engine tests passed 2,215/2,215. The signed Release Android build completed with 0 warnings and 0 errors. APK package, version, signature, keystore fingerprint, and SHA-256 were verified. `adb` is unavailable in this environment, so no install/launch/rotation test or coexistence check with the original app was possible.
- **Signing and release:** A new v0.0.2 RSA/PKCS#12 certificate was generated; Actions signing secrets and the workflow fingerprint were updated to this certificate. `v0.0.1` remains unchanged. The v0.0.2 APK will be attached to the public GitHub Pre-release after the reviewed changes are committed and tagged on `ReForge`.

Implementation and audit are confined to the local `ReForge` checkout; no other branch or history was changed.
