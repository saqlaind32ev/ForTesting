# Changelog

All notable changes to the **ProtoStarterKit** template are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.0.52] - 2026-08-06

### Added
- **Helio customer support** feature (`Assets/Features/Helio/`) — `HelioCustomerSupport` SO plus `HelioSettings`, initialized from `SplashState` and opened from a new Support button in `SettingsView`. Passes app version, user level, payer status, and coin balance as context, and pauses/resumes background music while the support center is open. Backed by the new `com.mindstorm.helio` package.
- Analytics now subscribes to `ApplicationBase.ApplicationQuitEvent` so `GameQuit` is logged on quit.

### Changed
- Bumped Mindstorm packages: `analytics` 0.1.15 → 0.1.18, `customextensions` 0.0.2 → 0.0.21, `events` 0.0.1 → 0.0.2, `remoteconfig` 0.0.1 → 0.0.2, `screenshottaker` 0.0.1 → 0.0.2, `sdksinitialization` 0.0.20 → 0.0.22, `servertime` 0.0.3 → 0.0.31.
- Updated the iOS MAX ad unit IDs (`MaxAdsConfig`) and set the iOS Adjust app key on `AdjustInit`.
- Moved `GoogleService-Info.plist` from `Assets/StreamingAssets/` to the `Assets/` root and repointed it at a new Firebase project.
- Reassigned script GUID references on `FirebaseRemoteData` and `FirebaseUserProperties` after upstream package script GUIDs changed.
- Updated the MA `TokensData` asset and switched the iOS application identifier to `com.mindstorm.jigpix` for test builds.

### Removed
- Unused `TemperOffsetInMinutes` field from `SplashState`, along with stale serialized references (`GameLevel`, `IsHacker`, `Platform`, `ColorConfig`, `UserProfile`) in `SplashState.asset`.

## [0.0.51] - 2026-07-17

### Added
- Keychain plugin support for external device ID.

### Changed
- Consolidated `GlobalTime` into the ServerTime feature and switched the server-time source from the Hexa URL to Mindstorm's own Lambda endpoint.
- Renamed the serialized `adsConfig` field to `MaxAdsConfig` across `FullScreenAd`, `InterstitialAd`, `RewardedAd`, `AppOpenInterAd`, and `BannerAd`, updating the SO assets so references are preserved by GUID.
- SDK Settings window: `FirebaseInit` is now a component on the `SdksInit` prefab, with shared/new SDK variables wired through the editor tool.
- Updated iOS ad IDs and added the `AdsInitOnPostMaxInit` prefab.

### Removed
- Removed the KeyChain plugin from third-party assets (superseded by the external-device-id integration).
- Removed the `coin party` prefix from the Facebook logger.

## [0.0.5] - 2026-07-10

### Added
- Analytics: `CurrentLevelTotalIAPRevenue` tracking and initialization.
- IAP store: variables for spending, revenue, and user statuses.

### Changed
- Refactored IAP purchase handling.

## [0.0.4] - 2026-06-22

### Added
- **SDK Settings editor window** — load and edit SDK configuration across four sections, apply edits back to assets and prefabs, per-section missing-asset warnings, and null-safe reads/writes.
- `MaxAdsConfig` ScriptableObject wired into the four ad assets, replacing the static `MaxConfig`.
- Mindstorm SDK-initialization package with generated SDK-init prefabs (`SdksInit`, `AdjustInit`, `FirebaseInit`) and rewired `LoadingScene`.
- Graphify knowledge-graph tooling and Superpowers workflow guidance in `CLAUDE.md`.

### Changed
- Made MAX logging configurable and fixed the `AdjustAndroidAppKey` typo.
- Replaced Unity events with actions.

### Removed
- Removed the legacy static `MaxConfig` and obsolete Mindstorm ads files.

## [0.0.3] - 2026-05-14

### Added
- Merged the SandFlow app-flow into the proto template.
- New ad system configuration and store config.

### Changed
- Updated the analytics package and adjusted project settings.

### Removed
- Removed the Mindstorm ads files in favor of the new ad system.

## [0.0.2] - 2026-03-11

### Changed
- Moved the IAP store into assets instead of a package.
- Refactored the IAP store for direct receipt verification.

### Removed
- Removed the standalone IAP verification scripts.

## [0.0.1] - 2026-02-11

### Added
- Initial template: state-machine app flow (`LoadingScene → MainMenuScene → GameScene`), SDK initialization (MAX, Facebook, Adjust, Firebase), monetization/ads stack, in-app store, analytics, server time, settings, loading, main-menu, and game HUD/views.
- ScriptableObject-driven composition with the `Mindstorm.Variables` persistence layer and `Mindstorm.Events` pub/sub.
- Debugger with restart option and folder-structure/namespace conventions.

[0.0.52]: https://github.com/mindstormstudios/ProtoStarterTemplate/compare/v-0.0.51...v-0.0.52
[0.0.51]: https://github.com/mindstormstudios/ProtoStarterTemplate/compare/v-0.0.5...v-0.0.51
[0.0.5]: https://github.com/mindstormstudios/ProtoStarterTemplate/compare/v-0.0.40...v-0.0.5
[0.0.4]: https://github.com/mindstormstudios/ProtoStarterTemplate/compare/v-0.0.3...v-0.0.40
[0.0.3]: https://github.com/mindstormstudios/ProtoStarterTemplate/compare/v-0.0.2...v-0.0.3
[0.0.2]: https://github.com/mindstormstudios/ProtoStarterTemplate/compare/v-0.0.1...v-0.0.2
[0.0.1]: https://github.com/mindstormstudios/ProtoStarterTemplate/releases/tag/v-0.0.1
