# SDK Settings Window — Design

- **Date:** 2026-06-19
- **Branch:** `saqlain/sdk-init-extraction`
- **Status:** Approved design, ready for implementation plan

## Goal

A single Unity Editor tool — opened from a menu item — that gathers every scattered
third-party SDK setting into one **round-trip dashboard**. On open it loads the current
values from each home asset; the developer edits any of them in one place; an **Apply**
button writes every value back to its home asset/prefab and saves. This removes the need
to hunt through six different assets and vendor inspectors when spinning up a new proto.

## Non-goals

- No new runtime behaviour. This is editor-only tooling; nothing ships in a build.
- Does not replace or modify the existing `SdkInitializationPrefabGenerator` (which
  creates the bare prefabs). This tool assumes the prefabs already exist and edits them.
- Does not change the schema of any SDK script or `MaxAdsConfig`.

## Placement & menu

- **Folder:** `Assets/Features/SdkSettingsTool/Editor/` (its own feature folder, matching
  the `Assets/Features/<FeatureName>/` convention; under `Editor/` so it compiles into
  `Assembly-CSharp-Editor` and is stripped from builds).
- **Menu item:** `Mindstorm/SDKs Initialization/SDK Settings` — opens the `EditorWindow`.
  This sits alongside the existing `Mindstorm/SDKs Initialization/Generate Prefabs` item
  (which lives in the UPM package).

## Architecture

Three pieces, split by single responsibility:

### 1. `SdkSettings` (plain data class)
In-memory holder for every editable value (listed under *Data model* below). No Unity or
asset logic — just fields. This is what the window edits and what the repository
reads/writes.

### 2. `SdkSettingsRepository` (static — persistence)
Owns **all** asset access. Two entry points:
- `SdkSettings Load(out List<string> warnings)` — locate each asset, read its current
  values into a fresh `SdkSettings`; record a warning string for any asset that can't be
  found (so the window can surface it). Never throws on a missing asset.
- `void Apply(SdkSettings settings, out List<string> warnings)` — write each field back to
  its home asset/prefab and save. Skips (and warns about) any target that is missing.

All `SerializedObject`, `PrefabUtility`, and `AssetDatabase` detail is confined here.

### 3. `SdkSettingsWindow` (`EditorWindow` — UI only)
- `OnEnable` → `Reload()` (calls `SdkSettingsRepository.Load`, stores the result + warnings).
- `OnGUI` → draws the four foldout sections, per-section `HelpBox` for any warning, and the
  footer buttons.
- Footer buttons: **Apply** (calls `Repository.Apply`, then `Reload` to reflect saved
  state) and **Reload** (re-reads from disk, discarding unsaved edits).
- Knows nothing about how/where assets are stored — only talks to `SdkSettings` and the
  repository.

## Data model (`SdkSettings` fields)

Grouped by section. Types match the source fields exactly.

**Max**
- `androidRewardedAdId`, `androidInterAdId`, `androidAppOpenAdId`, `androidBannerAdId` (string)
- `iosRewardedAdId`, `iosInterAdId`, `iosAppOpenAdId`, `iosBannerAdId` (string)
- `appLovinSdkKey` (string)
- `enableVerboseLogging` (bool), `disableAllLogs` (bool), `timeOutSeconds` (float)

**Facebook**
- `facebookAppName` (string), `facebookAppId` (string), `facebookClientToken` (string)

**Firebase** (object references)
- `firebaseRemoteData` (`Mindstorm.RemoteConfig.FirebaseRemoteData`)
- `isFirebaseInitialised` (`Mindstorm.Variables.Bool`)

**Adjust**
- `adjustUserId` (`Mindstorm.Variables.DBString`), `adjustCanShowEventLogs` (`Mindstorm.Variables.Bool`)
- `adjustAndroidAppKey` (string), `adjustIosAppKey` (string)
- `adjustEnvironment` (`AdjustSdk.AdjustEnvironment`), `adjustLogLevel` (`AdjustSdk.AdjustLogLevel`)

## Asset targets & persistence mechanics

| Target | Locate by | Read/write mechanism | Fields |
|---|---|---|---|
| `MaxAdsConfig.asset` | `AssetDatabase.FindAssets("t:MaxAdsConfig")` | `SerializedObject` + `FindProperty(name)` (fields are private) | the 8 ad-ID strings |
| `AppLovinSettings.asset` | `FindAssets("t:AppLovinSettings")`, fallback path `Assets/MaxSdk/Resources/AppLovinSettings.asset` | `SerializedObject` + `FindProperty("sdkKey")` | `sdkKey` |
| `FacebookSettings.asset` | `FindAssets("t:FacebookSettings")`, fallback path `Assets/FacebookSDK/SDK/Resources/FacebookSettings.asset` | `SerializedObject` over the parallel arrays at `selectedAppIndex` | `appLabels[i]`, `appIds[i]`, `clientTokens[i]` |
| `SdksInit.prefab` | path `Assets/SdksInitialization/Resources/SdksInit.prefab` | `PrefabUtility.LoadPrefabContents` → set public fields on the component → `SaveAsPrefabAsset` → `UnloadPrefabContents` | `EnableVerboseLogging`, `DisableAllLogs`, `TimeOutSeconds` |
| `FirebaseInit.prefab` | path `.../FirebaseInit.prefab` | same `LoadPrefabContents`/`SaveAsPrefabAsset` flow | `FirebaseRemoteData`, `IsFirebaseInitialised` |
| `AdjustInit.prefab` | path `.../AdjustInit.prefab` | same flow | `UserID`, `CanShowEventLogs`, `AdjustAndroidAppKey`, `AdjustIosAppKey`, `AdjustEnvironment`, `AdjustLogLevel` |

Notes:
- **ScriptableObjects** (`MaxAdsConfig`, `AppLovinSettings`, `FacebookSettings`) are edited
  with `SerializedObject` because their target fields are private/vendor-owned; the type
  need not be referenced at compile time (string field paths). After writes:
  `serializedObject.ApplyModifiedProperties()`.
- **Prefabs** are edited with the
  `LoadPrefabContents` → mutate → `SaveAsPrefabAsset` → `UnloadPrefabContents` flow (the
  safe way to edit a prefab asset off-scene). The prefab scripts (`SdksInit`,
  `FirebaseInit`, `AdjustInit`) are strongly typed — the editor assembly references the
  package — so their public fields (including object refs and the Adjust enums) are set
  directly on the component, no string paths needed.
- **Facebook arrays:** edit the element at `selectedAppIndex` (default 0). If an array is
  shorter than that index, grow it to fit before writing so we never index out of range.
- After all writes in `Apply`: `AssetDatabase.SaveAssets()` then `AssetDatabase.Refresh()`,
  and log a one-line summary of what was written / skipped.

## UI / window layout

- Four `EditorGUILayout` foldout groups in order: **Max**, **Facebook**, **Firebase**,
  **Adjust**. Foldout state persisted via `EditorPrefs` (nice-to-have, not required).
- Strings → `EditorGUILayout.TextField`; bools → `Toggle`; float → `FloatField`; enums →
  `EnumPopup`; object refs → `ObjectField` typed to the field's type, `allowSceneObjects:
  false`.
- If a target asset is missing, its section shows a `HelpBox` (e.g. "FirebaseInit.prefab
  not found — run Generate Prefabs") and the affected fields are disabled; Apply still
  works for the present targets.
- Footer: **Apply** and **Reload** buttons. After Apply, show the write/skip summary.

## Error handling

- Missing asset → warning string surfaced in the relevant section's `HelpBox`; never an
  exception. Load and Apply both tolerate any subset of targets being absent.
- Prefab load/save is wrapped so `UnloadPrefabContents` always runs (try/finally), even if
  a write throws — no leaked temporary prefab scenes.
- Apply reports per-target success/skip so the developer knows exactly what changed.

## Testing / verification

This is `EditorWindow` GUI tooling in a project with no automated test loop, so the primary
gate is a **manual in-editor verification checklist**:

1. Open `Mindstorm/SDKs Initialization/SDK Settings`; confirm all four sections populate
   with the current on-disk values (cross-check against each asset's inspector).
2. Edit one field per target, click **Apply**, then select each asset and confirm the new
   value persisted (and the `.asset`/`.prefab` file changed on disk via `git diff`).
3. Click **Reload** after an unsaved edit; confirm fields revert to on-disk values.
4. Temporarily rename/remove a prefab; confirm its section shows the warning HelpBox and
   the other sections still Apply cleanly.

Any pure helper logic that can be isolated (e.g. growing a Facebook array to a given index)
should be written so it *could* be unit-tested; full EditMode tests are optional and only
if the Unity Test Framework is wired up — the asset round-trip itself is verified manually.

## Open questions

None — placement, behaviour (round-trip, writes all), and field mapping are confirmed.
