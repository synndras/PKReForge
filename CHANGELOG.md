# Changelog

## PKForge Nexus 0.0.1 Pre-release

This is the initial public development pre-release from the `ReForge` branch. It is experimental, not stable. Android Debug and signed Release builds completed; physical-device smoke testing remains pending.

### Added

- PKForge Nexus identity and `0.0.1 Pre-release` display version (version code 325).
- Stable source IDs for Valhall Native, Fulldex, and user-selected manual folders.
- SAF folder scanning for Fulldex and Valhall Native, with engine validation of save bytes.
- Explicit read-only marking and write rejection for Valhall-linked documents.
- Responsive navigation/layout behavior for Home, the Save Library list/detail view, and the box/editor screen.
- Save Library search, game/generation/source/access filters, and recent-first ordering.
- Domain tests for source IDs, scanner heuristics, read-only write prevention, and representative layout sizes.

### Known gaps before release

- Spanish localization and live language selection are not implemented.
- Responsive adaptation and visual redesign do not cover every app page or Skia-rendered view.
- Valhall ZIP/directory import and compatible ZIP export are not implemented; linked Valhall saves remain read-only.
- Real-device tests have not been run. This release uses a newly generated signing key; preserve its Actions secrets for future signed upgrades.
- The Engine test suite has 19 Gen 7 PKHeX `Zukan7` assertion failures, all reproduced with identical names on the clean baseline. They arise while tests reopen synthetic blank saves and are pre-existing; no PKForge or PKHeX validation was bypassed.

See [the implementation audit](docs/REFORGE_IMPLEMENTATION.md) for verification details and source limitations.
