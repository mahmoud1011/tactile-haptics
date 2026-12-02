# Changelog

Changes follow Keep a Changelog and Semantic Versioning.

## [Unreleased]

### Changed
- Use the repository root as the Unity project and embed the reusable package under Packages/com.tactilefoundry.haptics.
- Remove the obsolete Development~ project; retain the fresh Hub-generated root project.

### Added
- 0.1.0 package foundation, seven presets and explicit routing outcomes.
- Android Java bridge, deterministic AAR build and lifecycle cancellation.
- Experimental iOS UIKit bridge and macOS object-compilation workflow.
- Editor simulation diagnostics and optional target-game/preset-panel sample.
- Policy checks, Android mapping tests, Unity integration tests and packaging tools.

### Fixed
- Resolve TMP settings through TMP instead of requiring a Resources-only asset.
- Allow explicit refresh of generated Playground files after pulling sample updates.

### Pending verification
- Unity compilation/import, player builds and sample layout.
- Android physical-device results and dispatch/allocation measurements.
- iOS compilation, Unity linkage and iPhone validation.

0.1.0 has not been published. No release date or verification is implied.
