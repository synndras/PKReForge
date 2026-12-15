# PKForge Nexus 0.0.2 (pre-release)

PKForge Nexus now installs as a separate Android app alongside the original PKForge application. The original `v0.0.1` release remains unchanged.

## Changes

- Android package ID changed to `com.synndras.pkforgenexus`; display name remains **PKForge Nexus**. MAUI private storage, preferences, secure storage, databases, and caches are scoped to the independent app identity. Android SAF permissions must be granted to Nexus separately.
- The portrait home library uses a vertically scrolling two-column grid. The landscape cartridge carousel and its interaction remain in place.
- The portrait home action hints use two rows; the landscape hint bar remains one row.
- In portrait, the complete existing Pokémon editor appears below the box grid and scrolls vertically. The side-by-side landscape editor remains in place.
- PadMenu submenus use a wider portrait panel, larger touch rows, and wrapped option labels. Landscape menu geometry is unchanged.

## Validation

- Release tests passed: 1,948 Domain tests and 2,215 Engine tests.
- Android Debug and signed Release builds completed with 0 warnings and 0 errors. APK signature verification passed for v1, v2, and v3. The signer SHA-256 fingerprint is `CC:C9:45:02:D1:E1:96:11:A4:18:00:C5:98:CB:91:C8:76:5E:4F:1D:81:2C:C3:58:C5:C8:D3:C4:91:23:3A:B4`.
- APK metadata: `com.synndras.pkforgenexus`, version name `0.0.2`, version code `326`, minimum SDK 21, target/compile SDK 36, architecture `arm64-v8a`.
- APK size: 86,128,843 bytes. SHA-256: `BC23F012A7BF7B6C8FAB71D133AFF8020DCAF111D32E5F3827C4B6BDE161D089`.
- No Android device was connected, so installation beside the original app, rotation behavior, portrait interaction, and device smoke testing could not be verified.
- The 19 Generation 7 `Zukan7` Debug assertion failures are known baseline failures; the Release Engine test suite passed.
