# SDK Initialization — UPM Package + Prefab Generator

**Date:** 2026-06-18
**Branch:** `saqlain/sdk-init-extraction`
**Status:** Design approved — ready for implementation plan

## Goal

Extract the SDK-initialization code currently staged under
`Assets/Features/Monetization/Scripts/SdkInitializationPackage/`
into a proper embedded **UPM package** (`com.mindstorm.sdksinitialization`), and add an
**editor generator** that creates the `FirebaseInit`, `AdjustInit`, and `SdksInit` prefabs
into `Assets/SdkInitialization/Resources/` in each consuming proto.

This makes SDK init reusable across every prototype derived from this template, consistent
with the existing `com.mindstorm.*` package ecosystem (registry: `packages.mindstormstudios.com`).

## Context / current state

The decoupling work is already partially done on this branch:

- `SdksInit` / `AdjustInit` / `FirebaseInit` (namespace `Mindstorm.SdksInitialization`) are staged
  under `Assets/Features/Monetization/Scripts/SdkInitializationPackage/`.
- `SdksInit` now only orchestrates **MAX + Facebook** and fires a static `OnPostMaxInit` event plus
  `LoadingProgressStartedEvent` / `TimeOutEvent` / `LoadingProgressFinishedEvent` UnityEvents.
- The ad-loading code that depends on `UM.Ads` was deliberately split into
  `AdsInitOnPostMaxInit` (`Assets/Features/Monetization/Scripts/`), which **stays in `Assembly-CSharp`**
  and subscribes to `OnPostMaxInit`. This separation is what makes a standalone package feasible.

### Runtime flow (verified, unchanged by this work)

1. The `SdksInit` prefab is placed in `LoadingScene.unity` (the existing prefab is referenced there today).
2. `SdksInit.Start()` → `InitMax()`; on the MAX init callback → Facebook init + `PostMaxInit()` which fires
   `OnPostMaxInit` and the loading-progress UnityEvents.
3. A static `[RuntimeInitializeOnLoadMethod(AfterSceneLoad)] InitSDK()` does
   `Resources.Load<FirebaseInit>("FirebaseInit")` and `Resources.Load<AdjustInit>("AdjustInit")`,
   instantiates both, and calls `Initialise()` / `InitAdjust()`.
4. `AdsInitOnPostMaxInit` (app-side, `Assembly-CSharp`) subscribes to `OnPostMaxInit` to register ad
   callbacks and load ads.

Because `FirebaseInit`/`AdjustInit` are loaded by name via `Resources.Load`, their prefabs **must** live in
a `Resources/` folder.

## Key feasibility findings (asmdef constraint)

A package asmdef **cannot reference `Assembly-CSharp`**. Every dependency of the three scripts was checked:

| Dependency | Location | Referenceable from package? |
|---|---|---|
| AppLovin MAX (`MaxSdk`, `MaxSdkCallbacks`, …) | `com.applovin.mediation.ads@8.3.1` → `MaxSdk.Scripts.asmdef` | ✅ asmdef |
| Adjust (`AdjustSdk`) | `Assets/Adjust/Scripts/AdjustSdk.Scripts.asmdef` | ✅ asmdef |
| Facebook (`FB`) | `Assets/FacebookSDK/Plugins/Facebook.asmdef` | ✅ asmdef |
| Firebase (`Firebase.*`, `FirebaseAnalytics`) | `com.google.firebase.*` precompiled **DLLs** | ✅ auto-referenced (verify) |
| `Mindstorm.Analytics` (`MA`) | `com.mindstorm.analytics@0.1.15` asmdef | ✅ asmdef |
| `Mindstorm.Variables` (`DBString`, `DBBool`, `Bool`) | `com.mindstorm.variables@0.0.1` asmdef | ✅ asmdef |
| `Mindstorm.RemoteConfig` (`FirebaseRemoteData`) | `com.mindstorm.remoteconfig@0.0.1` asmdef | ✅ asmdef (confirm name) |
| **`AdjustAdId`** (`AdjustInit` calls `AdjustAdId.Initialize`) | `Assets/Features/Analytics/Scripts/AdjustAdID.cs` → **`Assembly-CSharp`** | ❌ **must move into package** |
| **`AudienceNetwork.AdSettings`** (iOS path in `SdksInit`) | `Assets/Features/Monetization/Scripts/AdSettings.cs` → **`Assembly-CSharp`** | ❌ **must move into package** |

Both blocker files are SDK-specific and depend only on package-safe assemblies:

- `AdjustAdId` (namespace `Analytics`) depends only on `AdjustSdk` + `Mindstorm.Variables`. Also consumed by
  `Assets/Features/Settings/Scripts/SettingsAdjustID.cs` (in `Assembly-CSharp`).
- `AudienceNetwork.AdSettings` is a project-local iOS DllImport shim with no external dependencies, used
  **only** by `SdksInit`.

Moving both into the package Runtime resolves the blocker. App→package references are allowed, so
`SettingsAdjustID` keeps compiling **with no edits**, provided the package Runtime asmdef has
`autoReferenced: true` and the namespaces are preserved exactly.

## Design

### 1. Package layout (embedded under `Packages/`)

```
Packages/com.mindstorm.sdksinitialization/
├── package.json
├── Runtime/
│   ├── Mindstorm.SdksInitialization.asmdef        # autoReferenced: true
│   ├── SdksInit.cs        + .meta   (moved — preserve script GUID 02e1507861...)
│   ├── AdjustInit.cs      + .meta   (moved — preserve GUID 60e4a76563...)
│   ├── FirebaseInit.cs    + .meta   (moved — preserve GUID 8759154c8b...)
│   ├── AdjustAdID.cs       + .meta  (moved from Assets/Features/Analytics; namespace `Analytics` KEPT)
│   └── AdSettings.cs       + .meta  (moved from Assets/Features/Monetization; namespace `AudienceNetwork` KEPT)
└── Editor/
    ├── Mindstorm.SdksInitialization.Editor.asmdef  # references the Runtime asmdef
    └── SdkInitializationPrefabGenerator.cs
```

**`package.json`:**
- `name`: `com.mindstorm.sdksinitialization`
- `version`: `0.0.1`
- `displayName`: `Mindstorm SDK Initialization`
- `unity`: `2022.3`
- `dependencies`: `com.mindstorm.analytics`, `com.mindstorm.variables`, `com.mindstorm.remoteconfig`
  (Firebase / MAX / Adjust / Facebook are assumed already present in the consuming proto — document, don't hard-depend, to avoid version pinning conflicts).

**Runtime asmdef `Mindstorm.SdksInitialization`:**
- `autoReferenced: true` (so `Assembly-CSharp` consumers — `SettingsAdjustID` — keep compiling unchanged).
- References: `MaxSdk.Scripts`, `AdjustSdk.Scripts`, `Facebook`, `Mindstorm.Analytics`,
  `Mindstorm.Variables`, `Mindstorm.RemoteConfig` (confirm exact asmdef name at implementation).
- Firebase DLLs are auto-referenced when `overrideReferences: false` (default) — verify a clean compile.

**Editor asmdef `Mindstorm.SdksInitialization.Editor`:**
- `includePlatforms: ["Editor"]`, references the Runtime asmdef.

### 2. Editor prefab generator

`SdkInitializationPrefabGenerator` produces bare prefabs (no SO references wired — the developer wires
them in the Inspector per proto). Behavior:

- **Auto-run on import**, implemented defensively:
  - `[InitializeOnLoadMethod]` entry point that defers all asset work via `EditorApplication.delayCall`
    (never call `AssetDatabase` create/import mid domain-reload).
  - Gate with `SessionState.GetBool(...)` so it runs at most once per editor session.
  - No-op when the target prefabs already exist (never clobber developer wiring).
- Creates `Assets/SdkInitialization/Resources/` if missing (with `AssetDatabase.CreateFolder`).
- For each of `FirebaseInit`, `AdjustInit`, `SdksInit`: if `Assets/SdkInitialization/Resources/<Name>.prefab`
  is absent, create `new GameObject(name)`, `AddComponent<T>()`, `PrefabUtility.SaveAsPrefabAsset(...)`,
  then destroy the temp object. If present, skip.
- Also expose a manual menu item `Mindstorm/SDK Initialization/Generate Prefabs` that calls the same
  idempotent routine (re-runnable on demand without a reload).

`FirebaseInit`/`AdjustInit` go in `Resources/` because `InitSDK()` loads them by name. `SdksInit` does not
require Resources (it is scene-placed) but is generated into the same folder for consistency; the developer
drags it into `LoadingScene`.

### 3. Cleanup & migration

- Move the three staged scripts (with their `.meta` files, to preserve script GUIDs) into the package Runtime.
- Move `AdjustAdID.cs` (+ meta) and `AdSettings.cs` (+ meta) into the package Runtime; delete the originals
  from `Assets/Features/Analytics/Scripts/` and `Assets/Features/Monetization/Scripts/`.
- Delete the staging folder `Assets/Features/Monetization/Scripts/SdkInitializationPackage/` once emptied.
- Delete the old `Assets/Features/Monetization/Prefabs/SdksInit.prefab`: it is wired to the *old* combined
  `SdksInit` (which had `InterstitialSystem`/`InterstitialAd`/… serialized fields the new script no longer
  has) and references `FirebaseInit` as a child component. Use the newly generated prefab in `LoadingScene`
  instead. Update the `LoadingScene` reference accordingly.
- Unity auto-registers embedded packages found under `Packages/`; confirm it appears in the Package Manager
  and that `packages-lock.json` updates as expected.

### Naming (deliberate)

- Package id: `com.mindstorm.sdksinitialization`
- C# namespace: `Mindstorm.SdksInitialization` (existing — unchanged)
- Generated asset folder: `Assets/SdkInitialization/Resources/`

The `SdkInitialization` (folder) vs `SdksInitialization` (namespace) spelling mismatch is intentional and
matches the stated target folder; do not "normalize" it later.

## Out of scope

- Wiring `AdsInitOnPostMaxInit` into a scene (app-side; it is a new, unplaced component).
- Auto-wiring SO references on the generated prefabs (developer wires manually, by decision).
- Publishing the package to `packages.mindstormstudios.com` (embedded-only for now; registry publish is a
  later, separate step).
- Replacing the commented-out `Loading.SdkProgress` calls with the new UnityEvent-driven loading bar wiring
  (tracked separately; the events exist, the scene wiring is app-side).

## Open items to confirm at implementation time

1. Exact asmdef name for `com.mindstorm.remoteconfig` Runtime assembly.
2. Firebase DLLs compile cleanly as auto-referenced precompiled references from the package asmdef.
3. Embedded package is picked up by Package Manager and `Assembly-CSharp` recompiles without errors
   (especially `SettingsAdjustID` resolving `AdjustAdId`).
