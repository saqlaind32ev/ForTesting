# SDK Initialization — Publish-Prep & Relocate to Assets/

**Date:** 2026-06-19
**Branch:** `saqlain/sdk-init-extraction`
**Status:** Design approved — executing directly (small, mechanical; user said "go ahead")
**Follow-on to:** `2026-06-18-sdk-initialization-upm-package-design.md`

## Goal

Make the `com.mindstorm.sdksinitialization` package publish-ready for the private Verdaccio
registry (`packages.mindstormstudios.com`, scope `com.mindstorm`), matching the existing
`com.mindstorm.*` convention, and relocate it out of the proto's `Packages/` into `Assets/`.
The user will create the external repo and `npm publish` manually later.

## Decisions (from brainstorming)

- **Relocate**, don't keep embedded: `git mv Packages/com.mindstorm.sdksinitialization/` →
  **`Assets/Sdksinitialization/`** (exact folder name per user).
- **Signing: skipped entirely.** Unity's UPM package-signature verification only exists in
  **Unity 6.3+**; this proto is **2022.3.62f2**, so signing is a no-op for consumers, and no
  existing `com.mindstorm.*` package is signed. Authenticity = registry token auth
  (`.npmrc`/`.upmconfig.toml`), same as the other packages.
- **Three package files** authored to convention: `package.json` (polish), `README.md` (new),
  `CHANGELOG.md` (new).

## Hard constraints

- **GUIDs preserved byte-identical.** Every `.cs`/`.asmdef`/`.json` moves *with its `.meta`*
  (`git mv` the whole directory). The committed `SdksInit.prefab` and `LoadingScene` reference
  scripts by GUID (`SdksInit 02e150786195e4431ad30483405d5848`,
  `AdjustInit 60e4a765634c04e58b5ef960ad15ae65`, `FirebaseInit 8759154c8b11c4edeb3d0c85cdb139ce`,
  `AdjustAdID e5c2a185560624a55b09e22422b7f139`, `AdSettings fca7638013f2428bba7b9f3d735bce51`);
  a regenerated GUID silently breaks the scene/prefab wiring.
- **Relocate from the current committed state** (includes the user's `DBBool→Bool` + configurable
  MAX-logging edits), not the pre-edit versions.
- **Namespaces unchanged:** `Mindstorm.SdksInitialization`, `Analytics`, `AudienceNetwork`.
- Asmdefs behave identically under `Assets/`; `autoReferenced: true` keeps `Assembly-CSharp`
  consumers (`SettingsAdjustID`, `AdsInitOnPostMaxInit`) compiling.

## What moves vs. what stays

- **Moves** (the publishable package root): `package.json` + new `README.md`/`CHANGELOG.md`,
  `Runtime/` (5 scripts + asmdef), `Editor/` (generator + asmdef), with all `.meta`.
- **Stays in the proto:** `Assets/SdkInitialization/Resources/{FirebaseInit,AdjustInit,SdksInit}.prefab`
  — these are per-proto generated assets produced by the package's Editor generator, not part of
  the publishable package.

## package.json (final shape)

Keep current values; add `documentationUrl: ""` and `keywords` to match siblings. No signing fields.

```json
{
  "name": "com.mindstorm.sdksinitialization",
  "displayName": "Mindstorm SDK Initialization",
  "version": "0.0.1",
  "description": "Orchestrates AppLovin MAX + Facebook initialization and Firebase/Adjust SDK setup for Mindstorm prototypes.",
  "documentationUrl": "",
  "keywords": ["sdk", "initialization", "max", "adjust", "firebase", "facebook"],
  "unity": "2022.3",
  "author": { "name": "Mindstorm Studio", "url": "https://mindstormstudios.com" },
  "category": "SDK",
  "publishConfig": { "registry": "https://packages.mindstormstudios.com" },
  "dependencies": {
    "com.mindstorm.analytics": "0.1.15",
    "com.mindstorm.variables": "0.0.1",
    "com.mindstorm.remoteconfig": "0.0.1"
  }
}
```

## Verification (user, in Unity 2022.3.62f2)

1. Reimport: **0 Console errors**; `Assembly-CSharp` and the relocated asmdefs compile.
2. Package Manager **no longer** lists the embedded package; `packages-lock.json` drops the
   `com.mindstorm.sdksinitialization` `"embedded"` entry on reimport.
3. `LoadingScene` still hosts the wired `SdksInit` (no missing-script/reference warnings) — proves
   GUIDs survived the move.
4. Commit the Unity-generated `.meta` for the new folder + `README.md`/`CHANGELOG.md`.

## Out of scope (later, manual)

External repo creation, `npm publish`, and switching the proto to a registry dependency
(delete the `Assets/Sdksinitialization/` copy + add a `manifest.json` dep). Until then the proto
runs off the `Assets/` copy.
```
