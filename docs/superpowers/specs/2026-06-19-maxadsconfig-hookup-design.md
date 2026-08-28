# MaxAdsConfig hookup — design

**Date:** 2026-06-19
**Branch:** `saqlain/sdk-init-extraction`

## Goal

Replace the static `MaxConfig` ad-unit-id holder with the ScriptableObject `MaxAdsConfig`,
completing `MaxAdsConfig` with the remaining ad-id properties and rewiring all consumers to
read ids from a serialized `MaxAdsConfig` instance.

## Background

- `MaxConfig` (`Assets/Features/Monetization/Scripts/MaxConfig.cs`) is a static class exposing
  platform-`#if`'d `const` strings: `REWARDED_AD_ID`, `INTER_AD_ID`, `APPOPEN_AD_ID`, `BANNER_AD_ID`.
- `MaxAdsConfig` (`.../MaxAdsConfig.cs`) is a new, untracked `ScriptableObject` holding the same
  ids as `[SerializeField]` Android/iOS fields, but only exposes one getter so far: `RewardedAdId`.
- Four consumers read `MaxConfig` statically:
  - `UMAds/RewardedAd.cs` → `REWARDED_AD_ID`
  - `UMAds/InterstitialAd.cs` → `INTER_AD_ID`
  - `Monetization/Scripts/AppOpenInterAd.cs` → `APPOPEN_AD_ID`
  - `UMAds/BannerAd.cs` → `BANNER_AD_ID`
- `RewardedAd`, `InterstitialAd`, `AppOpenInterAd` derive from `FullScreenAd` (a `ScriptableObject`)
  and override `protected abstract string AdUnitId()`. `BannerAd` is a standalone `ScriptableObject`
  with `private string AdUnitId => ...`.

## Decisions

1. **Hooking mechanism:** `[SerializeField]` reference (idiomatic to this SO-driven repo), not a
   Resources singleton.
2. **MaxConfig fate:** delete `MaxConfig.cs` (and `.meta`) once consumers are rewired.

## Changes

### 1. `MaxAdsConfig.cs` — add the remaining getters

Mirror the existing `RewardedAdId` pattern for the already-present serialized fields:

```csharp
public string InterAdId    { get { #if UNITY_IOS return IOSInterAdId;    #endif return AndroidInterAdId;    } }
public string AppOpenAdId   { get { #if UNITY_IOS return IOSAppOpenAdId;   #endif return AndroidAppOpenAdId;   } }
public string BannerAdId    { get { #if UNITY_IOS return IOSBannerAdId;    #endif return AndroidBannerAdId;    } }
```

### 2. Rewire consumers

- `FullScreenAd`: add `[SerializeField] protected MaxAdsConfig adsConfig;` under the `Variables` header.
  Requires `using Monetization;`.
- `RewardedAd.AdUnitId()` → `return adsConfig.RewardedAdId;`
- `InterstitialAd.AdUnitId()` → `return adsConfig.InterAdId;`
- `AppOpenInterAd.AdUnitId()` → `return adsConfig.AppOpenAdId;` (inherits `adsConfig` from base)
- `BannerAd`: add `[SerializeField] private MaxAdsConfig adsConfig;`; change
  `private string AdUnitId => adsConfig.BannerAdId;`

### 3. Delete `MaxConfig.cs` + `MaxConfig.cs.meta`

## Editor wiring (out of scope for code; done by user in Unity)

- A `MaxAdsConfig.asset` must be created (Create → Monetization/Max Ads Config). Its default field
  values already equal today's ids, so behavior is preserved.
- Each ad asset (`RewardedAd`, `InterstitialAd`, `AppOpenInterAd`, `BannerAd`) must have its new
  `adsConfig` field assigned to that asset.
- If `adsConfig` is unassigned at runtime, `AdUnitId()` throws `NullReferenceException`. This is the
  expected migration step, not a code defect.

## Testing

No CLI test/build loop exists for this Unity project. Verification is manual in the Unity Editor:
compile cleanly (no references to `MaxConfig` remain), create+wire the `MaxAdsConfig.asset`, and
confirm ads load on a device/editor run. A repo-wide `grep` for `MaxConfig` must return no matches
after the change.
