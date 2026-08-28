# SDK Settings Window Update Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Update the `SdkSettingsTool` editor window so it reads/writes Firebase from the `FirebaseInit` component now living on `SdksInit.prefab`, exposes the new `SdksInit`/`AdjustInit` fields, and lets the two shared variables be assigned once and applied to both components.

**Architecture:** Unchanged three-piece split — `SdkSettings` (plain data), `SdkSettingsRepository` (all asset I/O, static), `SdkSettingsWindow` (`EditorWindow`, UI only). This update rewrites all three files: the data model gains shared + new fields and drops the standalone Firebase target; the repository loads/saves `SdksInit.prefab` as a single GameObject touching both its `SdksInit` and `FirebaseInit` components in one load/save cycle, reaching `SdksInit`'s private serialized fields via `SerializedObject`; the window renders the shared fields in both sections bound to one backing value plus a read-only Firebase-ref indicator.

**Tech Stack:** Unity 2022.3.62f2, C# (`Assembly-CSharp-Editor`), UnityEditor IMGUI, `PrefabUtility`, `SerializedObject`. Types: `Mindstorm.Variables` (`Bool`, `DBBool`, `DBString`, `DBInt`), `Mindstorm.RemoteConfig.FirebaseRemoteData`, `AdjustSdk` (`AdjustEnvironment`, `AdjustLogLevel`), `Mindstorm.SdksInitialization` (`SdksInit`, `FirebaseInit`, `AdjustInit`).

## Global Constraints

- **Editor-only.** All code lives under `Assets/Features/SdkSettingsTool/Editor/`; nothing ships in a build.
- **No package changes.** Do NOT widen the visibility of `SdksInit`'s `[SerializeField] private` fields (`CanShowEventLogs`, `UserAlreadyExist`, `FirebaseInit`). Read/write them via `SerializedObject`.
- **Prefab paths (game project):** `Assets/SdksInitialization/Resources/SdksInit.prefab`, `Assets/SdksInitialization/Resources/AdjustInit.prefab`. The old `FirebaseInit.prefab` no longer exists.
- **`SdksInit.prefab` must be opened (`LoadPrefabContents`) and saved (`SaveAsPrefabAsset`) exactly once per Apply**, even though three logical groups live on its root.
- **Shared variables** are exactly `CanShowEventLogs` (`Bool`) and `UserAlreadyExist` (`DBBool`). Canonical read from the `SdksInit` component; Apply force-writes both `SdksInit` and `AdjustInit`.
- **No automated test harness** exists for editor tooling in this Unity project. Each task is verified by (a) Unity recompiling with zero Console errors and (b) the stated in-Editor check.
- **Menu item stays** `Tools/Sdks Settings` (do not rename).

## File Structure

All three files are full rewrites (existing files, same paths):

- `Assets/Features/SdkSettingsTool/Editor/SdkSettings.cs` — in-memory data model + `SdkTarget` enum. No Unity/asset logic.
- `Assets/Features/SdkSettingsTool/Editor/SdkSettingsRepository.cs` — all `AssetDatabase`/`SerializedObject`/`PrefabUtility` access; `Load` and `Apply`.
- `Assets/Features/SdkSettingsTool/Editor/SdkSettingsWindow.cs` — IMGUI window; talks only to `SdkSettings` + repository.

Task order follows the dependency chain: model → repository → window → end-to-end verification.

---

### Task 1: Update the data model (`SdkSettings` + `SdkTarget`)

**Files:**
- Modify (full rewrite): `Assets/Features/SdkSettingsTool/Editor/SdkSettings.cs`

**Interfaces:**
- Consumes: nothing (leaf data class).
- Produces — fields the repository and window read/write:
  - Max/AppLovin/Facebook string fields (unchanged): `AndroidRewardedAdId`, `AndroidInterAdId`, `AndroidAppOpenAdId`, `AndroidBannerAdId`, `IOSRewardedAdId`, `IOSInterAdId`, `IOSAppOpenAdId`, `IOSBannerAdId`, `AppLovinSdkKey`, `FacebookAppName`, `FacebookAppId`, `FacebookClientToken`.
  - SdksInit public: `bool EnableVerboseLogging`, `bool DisableAllLogs`, `float TimeOutSeconds`.
  - Shared: `Bool SharedCanShowEventLogs`, `DBBool SharedUserAlreadyExist`.
  - Firebase (from SdksInit prefab): `FirebaseRemoteData FirebaseRemoteData`, `Bool IsFirebaseInitialised`, and read-only `bool SdksInitFirebaseRefAssigned`.
  - Adjust: `DBString AdjustUserId`, `DBString AdjustCampaignName`, `DBInt AdjustLevel`, `string AdjustAndroidAppKey`, `string AdjustIosAppKey`, `AdjustEnvironment AdjustEnvironment`, `AdjustLogLevel AdjustLogLevel`.
  - `enum SdkTarget { MaxAdsConfig, AppLovin, Facebook, SdksInit, Adjust }` (no `Firebase`).

- [ ] **Step 1: Rewrite `SdkSettings.cs` with the new field set**

Replace the entire file with:

```csharp
using AdjustSdk;
using Mindstorm.RemoteConfig;
using Mindstorm.Variables;

namespace SdkSettingsTool
{
    /// <summary>The assets/prefabs the window reads & writes. Used to flag which are missing.
    /// Firebase is no longer a separate target — it lives on the SdksInit prefab.</summary>
    public enum SdkTarget
    {
        MaxAdsConfig,
        AppLovin,
        Facebook,
        SdksInit,
        Adjust
    }

    /// <summary>In-memory holder for every editable SDK value. No asset/Unity logic.</summary>
    public class SdkSettings
    {
        // --- Max: MaxAdsConfig (Android) ---
        public string AndroidRewardedAdId;
        public string AndroidInterAdId;
        public string AndroidAppOpenAdId;
        public string AndroidBannerAdId;

        // --- Max: MaxAdsConfig (iOS) ---
        public string IOSRewardedAdId;
        public string IOSInterAdId;
        public string IOSAppOpenAdId;
        public string IOSBannerAdId;

        // --- Max: AppLovinSettings ---
        public string AppLovinSdkKey;

        // --- Max: SdksInit component (public fields) ---
        public bool EnableVerboseLogging;
        public bool DisableAllLogs;
        public float TimeOutSeconds;

        // --- Shared across SdksInit + AdjustInit (single backing value) ---
        public Bool SharedCanShowEventLogs;
        public DBBool SharedUserAlreadyExist;

        // --- Facebook: FacebookSettings (entry at selectedAppIndex) ---
        public string FacebookAppName;
        public string FacebookAppId;
        public string FacebookClientToken;

        // --- Firebase: FirebaseInit component on SdksInit.prefab ---
        public FirebaseRemoteData FirebaseRemoteData;
        public Bool IsFirebaseInitialised;
        /// <summary>Read-only: whether the FirebaseInit reference on the SdksInit component is wired.</summary>
        public bool SdksInitFirebaseRefAssigned;

        // --- Adjust: AdjustInit prefab ---
        public DBString AdjustUserId;
        public DBString AdjustCampaignName;
        public DBInt AdjustLevel;
        public string AdjustAndroidAppKey;
        public string AdjustIosAppKey;
        public AdjustEnvironment AdjustEnvironment;
        public AdjustLogLevel AdjustLogLevel;
    }
}
```

- [ ] **Step 2: Verify Unity recompiles**

Focus the Unity Editor to trigger a domain reload. The `SdkSettingsRepository`/`SdkSettingsWindow` files still reference removed fields (`AdjustCanShowEventLogs`, `SdkTarget.Firebase`), so **expect Console compile errors in those two files only** — that is correct at this stage and is fixed in Tasks 2–3. There must be **no** error inside `SdkSettings.cs` itself.

- [ ] **Step 3: Commit**

```bash
git add Assets/Features/SdkSettingsTool/Editor/SdkSettings.cs
git commit -m "refactor(sdk-settings): update data model for shared vars + FirebaseInit component"
```

---

### Task 2: Update the repository (`SdkSettingsRepository`)

**Files:**
- Modify (full rewrite): `Assets/Features/SdkSettingsTool/Editor/SdkSettingsRepository.cs`

**Interfaces:**
- Consumes: all `SdkSettings` fields from Task 1; `SdksInit`, `FirebaseInit`, `AdjustInit` components.
- Produces (unchanged signatures the window calls):
  - `static SdkSettings Load(out List<string> warnings, out HashSet<SdkTarget> missing)`
  - `static void Apply(SdkSettings s, out List<string> warnings)`

- [ ] **Step 1: Rewrite `SdkSettingsRepository.cs`**

Replace the entire file with:

```csharp
using System.Collections.Generic;
using Mindstorm.SdksInitialization;
using Mindstorm.Variables;
using Mindstorm.RemoteConfig;
using UnityEditor;
using UnityEngine;

namespace SdkSettingsTool
{
    /// <summary>All asset I/O for the SDK Settings window. ScriptableObjects/vendor assets are edited
    /// via SerializedObject; prefabs via LoadPrefabContents/SaveAsPrefabAsset. FirebaseInit now lives on
    /// the SdksInit prefab root (same GameObject as SdksInit), so that prefab is opened/saved once and
    /// both components are touched in the same cycle.</summary>
    public static class SdkSettingsRepository
    {
        const string SdksInitPrefabPath = "Assets/SdksInitialization/Resources/SdksInit.prefab";
        const string AdjustPrefabPath   = "Assets/SdksInitialization/Resources/AdjustInit.prefab";
        const string AppLovinFallback   = "Assets/MaxSdk/Resources/AppLovinSettings.asset";
        const string FacebookFallback   = "Assets/FacebookSDK/SDK/Resources/FacebookSettings.asset";

        public static SdkSettings Load(out List<string> warnings, out HashSet<SdkTarget> missing)
        {
            warnings = new List<string>();
            missing = new HashSet<SdkTarget>();
            var s = new SdkSettings();

            var maxCfg = FindByType("MaxAdsConfig", null);
            if (maxCfg == null) { warnings.Add("MaxAdsConfig asset not found."); missing.Add(SdkTarget.MaxAdsConfig); }
            else
            {
                var so = new SerializedObject(maxCfg);
                s.AndroidRewardedAdId = ReadString(so, "AndroidRewardedAdId");
                s.AndroidInterAdId    = ReadString(so, "AndroidInterAdId");
                s.AndroidAppOpenAdId  = ReadString(so, "AndroidAppOpenAdId");
                s.AndroidBannerAdId   = ReadString(so, "AndroidBannerAdId");
                s.IOSRewardedAdId     = ReadString(so, "IOSRewardedAdId");
                s.IOSInterAdId        = ReadString(so, "IOSInterAdId");
                s.IOSAppOpenAdId      = ReadString(so, "IOSAppOpenAdId");
                s.IOSBannerAdId       = ReadString(so, "IOSBannerAdId");
            }

            var appLovin = FindByType("AppLovinSettings", AppLovinFallback);
            if (appLovin == null) { warnings.Add("AppLovinSettings asset not found."); missing.Add(SdkTarget.AppLovin); }
            else
            {
                var so = new SerializedObject(appLovin);
                s.AppLovinSdkKey = ReadString(so, "sdkKey");
            }

            var fb = FindByType("FacebookSettings", FacebookFallback);
            if (fb == null) { warnings.Add("FacebookSettings asset not found."); missing.Add(SdkTarget.Facebook); }
            else
            {
                var so = new SerializedObject(fb);
                int idx = so.FindProperty("selectedAppIndex")?.intValue ?? 0;
                s.FacebookAppName     = ReadStringArrayElem(so, "appLabels", idx);
                s.FacebookAppId       = ReadStringArrayElem(so, "appIds", idx);
                s.FacebookClientToken = ReadStringArrayElem(so, "clientTokens", idx);
            }

            // --- SdksInit prefab: hosts both SdksInit and FirebaseInit components ---
            var sdksGo = AssetDatabase.LoadAssetAtPath<GameObject>(SdksInitPrefabPath);
            if (sdksGo == null)
            {
                warnings.Add($"Prefab not found: {SdksInitPrefabPath}");
                missing.Add(SdkTarget.SdksInit);
            }
            else
            {
                var sdksInit = sdksGo.GetComponent<SdksInit>();
                if (sdksInit == null)
                {
                    warnings.Add($"SdksInit component missing on {SdksInitPrefabPath}");
                    missing.Add(SdkTarget.SdksInit);
                }
                else
                {
                    s.EnableVerboseLogging = sdksInit.EnableVerboseLogging;
                    s.DisableAllLogs       = sdksInit.DisableAllLogs;
                    s.TimeOutSeconds       = sdksInit.TimeOutSeconds;

                    // Private [SerializeField] fields — reached via SerializedObject (no package changes).
                    var sso = new SerializedObject(sdksInit);
                    s.SharedCanShowEventLogs      = ReadObjectRef(sso, "CanShowEventLogs") as Bool;
                    s.SharedUserAlreadyExist      = ReadObjectRef(sso, "UserAlreadyExist") as DBBool;
                    s.SdksInitFirebaseRefAssigned = ReadObjectRef(sso, "FirebaseInit") != null;
                }

                var fbInit = sdksGo.GetComponent<FirebaseInit>();
                if (fbInit == null)
                {
                    warnings.Add($"FirebaseInit component missing on {SdksInitPrefabPath}");
                    missing.Add(SdkTarget.SdksInit);
                }
                else
                {
                    s.FirebaseRemoteData    = fbInit.FirebaseRemoteData;
                    s.IsFirebaseInitialised = fbInit.IsFirebaseInitialised;
                }
            }

            // --- AdjustInit prefab ---
            var adjGo = AssetDatabase.LoadAssetAtPath<GameObject>(AdjustPrefabPath);
            if (adjGo == null)
            {
                warnings.Add($"Prefab not found: {AdjustPrefabPath}");
                missing.Add(SdkTarget.Adjust);
            }
            else
            {
                var adjInit = adjGo.GetComponent<AdjustInit>();
                if (adjInit == null)
                {
                    warnings.Add($"AdjustInit component missing on {AdjustPrefabPath}");
                    missing.Add(SdkTarget.Adjust);
                }
                else
                {
                    s.AdjustUserId        = adjInit.UserID;
                    s.AdjustCampaignName  = adjInit.CampaignName;
                    s.AdjustLevel         = adjInit.Level;
                    s.AdjustAndroidAppKey = adjInit.AdjustAndroidAppKey;
                    s.AdjustIosAppKey     = adjInit.AdjustIosAppKey;
                    s.AdjustEnvironment   = adjInit.AdjustEnvironment;
                    s.AdjustLogLevel      = adjInit.AdjustLogLevel;

                    // Shared vars are dual-source. Prefer a non-null value (SdksInit is canonical, but
                    // fall back to AdjustInit when SdksInit is unassigned) so Apply never nulls a wired
                    // reference. Warn only on genuine divergence: both sides set and different.
                    if (s.SharedCanShowEventLogs != null && adjInit.CanShowEventLogs != null &&
                        s.SharedCanShowEventLogs != adjInit.CanShowEventLogs)
                        warnings.Add("Shared 'CanShowEventLogs' differs between SdksInit and AdjustInit — the SdksInit value will be used on Apply.");
                    if (s.SharedUserAlreadyExist != null && adjInit.UserAlreadyExist != null &&
                        s.SharedUserAlreadyExist != adjInit.UserAlreadyExist)
                        warnings.Add("Shared 'UserAlreadyExist' differs between SdksInit and AdjustInit — the SdksInit value will be used on Apply.");

                    if (s.SharedCanShowEventLogs == null) s.SharedCanShowEventLogs = adjInit.CanShowEventLogs;
                    if (s.SharedUserAlreadyExist == null) s.SharedUserAlreadyExist = adjInit.UserAlreadyExist;
                }
            }

            return s;
        }

        public static void Apply(SdkSettings s, out List<string> warnings)
        {
            warnings = new List<string>();
            // Local alias: the prefab lambdas below cannot capture the `out` parameter directly
            // (CS1628), but they can capture this local, which references the same list.
            var log = warnings;

            var maxCfg = FindByType("MaxAdsConfig", null);
            if (maxCfg == null) warnings.Add("MaxAdsConfig asset not found — skipped.");
            else
            {
                var so = new SerializedObject(maxCfg);
                WriteString(so, "AndroidRewardedAdId", s.AndroidRewardedAdId, warnings);
                WriteString(so, "AndroidInterAdId", s.AndroidInterAdId, warnings);
                WriteString(so, "AndroidAppOpenAdId", s.AndroidAppOpenAdId, warnings);
                WriteString(so, "AndroidBannerAdId", s.AndroidBannerAdId, warnings);
                WriteString(so, "IOSRewardedAdId", s.IOSRewardedAdId, warnings);
                WriteString(so, "IOSInterAdId", s.IOSInterAdId, warnings);
                WriteString(so, "IOSAppOpenAdId", s.IOSAppOpenAdId, warnings);
                WriteString(so, "IOSBannerAdId", s.IOSBannerAdId, warnings);
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(maxCfg);
            }

            var appLovin = FindByType("AppLovinSettings", AppLovinFallback);
            if (appLovin == null) warnings.Add("AppLovinSettings asset not found — skipped.");
            else
            {
                var so = new SerializedObject(appLovin);
                WriteString(so, "sdkKey", s.AppLovinSdkKey, warnings);
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(appLovin);
            }

            var fb = FindByType("FacebookSettings", FacebookFallback);
            if (fb == null) warnings.Add("FacebookSettings asset not found — skipped.");
            else
            {
                var so = new SerializedObject(fb);
                int idx = so.FindProperty("selectedAppIndex")?.intValue ?? 0;
                WriteStringArrayElem(so, "appLabels", idx, s.FacebookAppName);
                WriteStringArrayElem(so, "appIds", idx, s.FacebookAppId);
                WriteStringArrayElem(so, "clientTokens", idx, s.FacebookClientToken);
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(fb);
            }

            // SdksInit prefab: one load/save cycle, touching SdksInit + FirebaseInit on the root.
            ApplyToPrefabRoot(SdksInitPrefabPath, log, root =>
            {
                var sdks = root.GetComponent<SdksInit>();
                if (sdks == null) log.Add($"SdksInit component missing on {SdksInitPrefabPath} — skipped.");
                else
                {
                    sdks.EnableVerboseLogging = s.EnableVerboseLogging;
                    sdks.DisableAllLogs       = s.DisableAllLogs;
                    sdks.TimeOutSeconds       = s.TimeOutSeconds;

                    var sso = new SerializedObject(sdks);
                    // Data-safe: only write a shared var when it is set, so Apply never nulls a wired
                    // reference (e.g. when SdksInit ships with these unassigned but AdjustInit has them).
                    if (s.SharedCanShowEventLogs != null)
                        WriteObjectRef(sso, "CanShowEventLogs", s.SharedCanShowEventLogs, log);
                    else log.Add("Shared 'CanShowEventLogs' is unset — left existing references intact.");
                    if (s.SharedUserAlreadyExist != null)
                        WriteObjectRef(sso, "UserAlreadyExist", s.SharedUserAlreadyExist, log);
                    else log.Add("Shared 'UserAlreadyExist' is unset — left existing references intact.");
                    sso.ApplyModifiedProperties();
                    EditorUtility.SetDirty(sdks);
                }

                var fbInit = root.GetComponent<FirebaseInit>();
                if (fbInit == null) log.Add($"FirebaseInit component missing on {SdksInitPrefabPath} — skipped.");
                else
                {
                    fbInit.FirebaseRemoteData    = s.FirebaseRemoteData;
                    fbInit.IsFirebaseInitialised = s.IsFirebaseInitialised;
                    EditorUtility.SetDirty(fbInit);
                }
            });

            // AdjustInit prefab: all public fields; shared vars force-written from the single value.
            ApplyToPrefabRoot(AdjustPrefabPath, log, root =>
            {
                var adj = root.GetComponent<AdjustInit>();
                if (adj == null) { log.Add($"AdjustInit component missing on {AdjustPrefabPath} — skipped."); return; }
                adj.UserID              = s.AdjustUserId;
                adj.CampaignName        = s.AdjustCampaignName;
                adj.Level               = s.AdjustLevel;
                if (s.SharedCanShowEventLogs != null) adj.CanShowEventLogs = s.SharedCanShowEventLogs;
                if (s.SharedUserAlreadyExist != null) adj.UserAlreadyExist = s.SharedUserAlreadyExist;
                adj.AdjustAndroidAppKey = s.AdjustAndroidAppKey;
                adj.AdjustIosAppKey     = s.AdjustIosAppKey;
                adj.AdjustEnvironment   = s.AdjustEnvironment;
                adj.AdjustLogLevel      = s.AdjustLogLevel;
                EditorUtility.SetDirty(adj);
            });

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            var summary = warnings.Count == 0
                ? "[SDK Settings] Applied all targets."
                : "[SDK Settings] Applied with skips: " + string.Join("; ", warnings);
            Debug.Log(summary);
        }

        // ---- helpers ----

        /// <summary>Safely read a string property, returning "" if the property is null.</summary>
        static string ReadString(SerializedObject so, string propertyName)
        {
            var prop = so.FindProperty(propertyName);
            return prop != null ? prop.stringValue : "";
        }

        /// <summary>Safely write a string property, adding a warning if the property is null.</summary>
        static void WriteString(SerializedObject so, string propertyName, string value, List<string> warnings)
        {
            var prop = so.FindProperty(propertyName);
            if (prop == null) { warnings.Add($"Property '{propertyName}' not found — skipped."); return; }
            prop.stringValue = value;
        }

        /// <summary>Safely read an object-reference property (SO assets), returning null if absent.</summary>
        static Object ReadObjectRef(SerializedObject so, string propertyName)
        {
            var prop = so.FindProperty(propertyName);
            return prop != null ? prop.objectReferenceValue : null;
        }

        /// <summary>Safely write an object-reference property, adding a warning if the property is null.</summary>
        static void WriteObjectRef(SerializedObject so, string propertyName, Object value, List<string> warnings)
        {
            var prop = so.FindProperty(propertyName);
            if (prop == null) { warnings.Add($"Property '{propertyName}' not found — skipped."); return; }
            prop.objectReferenceValue = value;
        }

        /// <summary>Find the first asset of the given type-name; fall back to a known path.</summary>
        static Object FindByType(string typeName, string fallbackPath)
        {
            foreach (var guid in AssetDatabase.FindAssets("t:" + typeName))
            {
                var obj = AssetDatabase.LoadAssetAtPath<Object>(AssetDatabase.GUIDToAssetPath(guid));
                if (obj != null) return obj;
            }
            return string.IsNullOrEmpty(fallbackPath) ? null : AssetDatabase.LoadAssetAtPath<Object>(fallbackPath);
        }

        static string ReadStringArrayElem(SerializedObject so, string arrayName, int index)
        {
            var arr = so.FindProperty(arrayName);
            if (arr == null || !arr.isArray || index < 0 || index >= arr.arraySize) return "";
            return arr.GetArrayElementAtIndex(index).stringValue;
        }

        static void WriteStringArrayElem(SerializedObject so, string arrayName, int index, string value)
        {
            var arr = so.FindProperty(arrayName);
            if (arr == null || !arr.isArray || index < 0) return;
            // InsertArrayElementAtIndex copies the previous element into the new slot;
            // clear each newly added gap element so we never duplicate a stale string.
            while (arr.arraySize <= index)
            {
                arr.InsertArrayElementAtIndex(arr.arraySize);
                arr.GetArrayElementAtIndex(arr.arraySize - 1).stringValue = "";
            }
            arr.GetArrayElementAtIndex(index).stringValue = value;
        }

        /// <summary>Load a prefab's root GameObject once, run <paramref name="mutate"/> against it
        /// (touching any/all components), then save once. Skips + warns if the prefab is missing.</summary>
        static void ApplyToPrefabRoot(string path, List<string> warnings, System.Action<GameObject> mutate)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null)
            {
                warnings.Add($"Prefab not found: {path} — skipped.");
                return;
            }

            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                mutate(root);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
    }
}
```

- [ ] **Step 2: Verify Unity recompiles**

Focus the Unity Editor. `SdkSettings.cs` and `SdkSettingsRepository.cs` should now compile cleanly. `SdkSettingsWindow.cs` still references removed symbols (`SdkTarget.Firebase`, `AdjustCanShowEventLogs`), so **expect Console errors only in `SdkSettingsWindow.cs`** — fixed in Task 3. Confirm no error originates in `SdkSettingsRepository.cs`.

- [ ] **Step 3: Commit**

```bash
git add Assets/Features/SdkSettingsTool/Editor/SdkSettingsRepository.cs
git commit -m "refactor(sdk-settings): read/write FirebaseInit from SdksInit prefab, single save cycle, shared vars"
```

---

### Task 3: Update the window (`SdkSettingsWindow`)

**Files:**
- Modify (full rewrite): `Assets/Features/SdkSettingsTool/Editor/SdkSettingsWindow.cs`

**Interfaces:**
- Consumes: `SdkSettings` fields (Task 1); `SdkSettingsRepository.Load`/`Apply` (Task 2).
- Produces: the `EditorWindow` UI. No downstream consumers.

- [ ] **Step 1: Rewrite `SdkSettingsWindow.cs`**

Replace the entire file with:

```csharp
using System.Collections.Generic;
using AdjustSdk;
using Mindstorm.RemoteConfig;
using Mindstorm.Variables;
using UnityEditor;
using UnityEngine;

namespace SdkSettingsTool
{
    public class SdkSettingsWindow : EditorWindow
    {
        SdkSettings _settings;
        List<string> _warnings = new List<string>();
        HashSet<SdkTarget> _missing = new HashSet<SdkTarget>();
        Vector2 _scroll;
        bool _maxFold = true, _fbFold = true, _firebaseFold = true, _adjustFold = true;
        string _lastApplySummary;

        [MenuItem("Tools/Sdks Settings")]
        static void Open()
        {
            var w = GetWindow<SdkSettingsWindow>("SDK Settings");
            w.minSize = new Vector2(440, 620);
            w.Reload();
        }

        void OnEnable()
        {
            if (_settings == null) Reload();
        }

        void Reload()
        {
            // Release the focused text editor first. IMGUI's recycled text editor keeps showing
            // its own edit buffer for the focused control and ignores the value we load below,
            // so without this an edited-but-not-applied field would not visually revert on Reload.
            GUIUtility.keyboardControl = 0;
            EditorGUIUtility.editingTextField = false;
            _settings = SdkSettingsRepository.Load(out _warnings, out _missing);
            Repaint();
        }

        void OnGUI()
        {
            if (_settings == null) Reload();

            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            DrawMaxSection();
            DrawFacebookSection();
            DrawFirebaseSection();
            DrawAdjustSection();

            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space();
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Apply", GUILayout.Height(28))) ApplyClicked();
                if (GUILayout.Button("Reload", GUILayout.Height(28))) { _lastApplySummary = null; Reload(); }
            }
            if (!string.IsNullOrEmpty(_lastApplySummary))
                EditorGUILayout.HelpBox(_lastApplySummary, MessageType.Info);
        }

        void DrawMaxSection()
        {
            _maxFold = EditorGUILayout.BeginFoldoutHeaderGroup(_maxFold, "Max Settings");
            if (_maxFold)
            {
                bool adsMissing = _missing.Contains(SdkTarget.MaxAdsConfig);
                if (adsMissing) EditorGUILayout.HelpBox("MaxAdsConfig asset not found — these fields are disabled.", MessageType.Warning);
                using (new EditorGUI.DisabledScope(adsMissing))
                {
                    EditorGUILayout.LabelField("MaxAdsConfig — Android", EditorStyles.boldLabel);
                    _settings.AndroidRewardedAdId = EditorGUILayout.TextField("Rewarded Ad Id", _settings.AndroidRewardedAdId);
                    _settings.AndroidInterAdId    = EditorGUILayout.TextField("Interstitial Ad Id", _settings.AndroidInterAdId);
                    _settings.AndroidAppOpenAdId  = EditorGUILayout.TextField("App Open Ad Id", _settings.AndroidAppOpenAdId);
                    _settings.AndroidBannerAdId   = EditorGUILayout.TextField("Banner Ad Id", _settings.AndroidBannerAdId);

                    EditorGUILayout.LabelField("MaxAdsConfig — iOS", EditorStyles.boldLabel);
                    _settings.IOSRewardedAdId = EditorGUILayout.TextField("Rewarded Ad Id", _settings.IOSRewardedAdId);
                    _settings.IOSInterAdId    = EditorGUILayout.TextField("Interstitial Ad Id", _settings.IOSInterAdId);
                    _settings.IOSAppOpenAdId  = EditorGUILayout.TextField("App Open Ad Id", _settings.IOSAppOpenAdId);
                    _settings.IOSBannerAdId   = EditorGUILayout.TextField("Banner Ad Id", _settings.IOSBannerAdId);
                }

                EditorGUILayout.Space();
                bool appLovinMissing = _missing.Contains(SdkTarget.AppLovin);
                if (appLovinMissing) EditorGUILayout.HelpBox("AppLovinSettings asset not found — SDK key disabled.", MessageType.Warning);
                using (new EditorGUI.DisabledScope(appLovinMissing))
                {
                    _settings.AppLovinSdkKey = EditorGUILayout.TextField("AppLovin SDK Key", _settings.AppLovinSdkKey);
                }

                EditorGUILayout.Space();
                EditorGUILayout.LabelField("SdksInit prefab", EditorStyles.boldLabel);
                bool sdksMissing = _missing.Contains(SdkTarget.SdksInit);
                if (sdksMissing) EditorGUILayout.HelpBox("SdksInit.prefab (or its components) not found — its fields are disabled.", MessageType.Warning);
                using (new EditorGUI.DisabledScope(sdksMissing))
                {
                    _settings.EnableVerboseLogging = EditorGUILayout.Toggle("Enable Verbose Logging", _settings.EnableVerboseLogging);
                    _settings.DisableAllLogs       = EditorGUILayout.Toggle("Disable All Logs", _settings.DisableAllLogs);
                    _settings.TimeOutSeconds       = EditorGUILayout.FloatField("Time Out Seconds", _settings.TimeOutSeconds);
                    DrawSharedVariables(sdksMissing);
                }
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
            EditorGUILayout.Space();
        }

        /// <summary>Shared variables bound to one backing value; rendered in both the SdksInit block and
        /// the Adjust section. Editing either instance updates the other. Disabled arg lets the caller
        /// gate on its own section's missing state.</summary>
        void DrawSharedVariables(bool disabled)
        {
            using (new EditorGUI.DisabledScope(disabled))
            {
                EditorGUILayout.LabelField("Shared (SdksInit + Adjust)", EditorStyles.miniBoldLabel);
                _settings.SharedCanShowEventLogs = (Bool)EditorGUILayout.ObjectField(
                    "Can Show Event Logs", _settings.SharedCanShowEventLogs, typeof(Bool), false);
                _settings.SharedUserAlreadyExist = (DBBool)EditorGUILayout.ObjectField(
                    "User Already Exist", _settings.SharedUserAlreadyExist, typeof(DBBool), false);
            }
        }

        void DrawFacebookSection()
        {
            _fbFold = EditorGUILayout.BeginFoldoutHeaderGroup(_fbFold, "Facebook Settings");
            if (_fbFold)
            {
                bool fbMissing = _missing.Contains(SdkTarget.Facebook);
                if (fbMissing) EditorGUILayout.HelpBox("FacebookSettings asset not found — these fields are disabled.", MessageType.Warning);
                using (new EditorGUI.DisabledScope(fbMissing))
                {
                    _settings.FacebookAppName     = EditorGUILayout.TextField("App Name", _settings.FacebookAppName);
                    _settings.FacebookAppId       = EditorGUILayout.TextField("Facebook App Id", _settings.FacebookAppId);
                    _settings.FacebookClientToken = EditorGUILayout.TextField("Client Token", _settings.FacebookClientToken);
                }
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
            EditorGUILayout.Space();
        }

        void DrawFirebaseSection()
        {
            _firebaseFold = EditorGUILayout.BeginFoldoutHeaderGroup(_firebaseFold, "Firebase Settings");
            if (_firebaseFold)
            {
                // Firebase now lives on the SdksInit prefab; its availability tracks the SdksInit target.
                bool fbInitMissing = _missing.Contains(SdkTarget.SdksInit);
                if (fbInitMissing) EditorGUILayout.HelpBox("FirebaseInit component (on SdksInit.prefab) not found — its fields are disabled.", MessageType.Warning);
                using (new EditorGUI.DisabledScope(fbInitMissing))
                {
                    _settings.FirebaseRemoteData = (FirebaseRemoteData)EditorGUILayout.ObjectField(
                        "Firebase Remote Data", _settings.FirebaseRemoteData, typeof(FirebaseRemoteData), false);
                    _settings.IsFirebaseInitialised = (Bool)EditorGUILayout.ObjectField(
                        "Is Firebase Initialised", _settings.IsFirebaseInitialised, typeof(Bool), false);

                    // Read-only: whether the FirebaseInit reference on the SdksInit component is wired.
                    using (new EditorGUI.DisabledScope(true))
                        EditorGUILayout.Toggle("FirebaseInit Ref Assigned", _settings.SdksInitFirebaseRefAssigned);
                }
                if (!fbInitMissing && !_settings.SdksInitFirebaseRefAssigned)
                    EditorGUILayout.HelpBox("SdksInit's FirebaseInit reference is not assigned. It auto-wires via OnValidate/RequireComponent — open the prefab if it stays empty.", MessageType.Info);
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
            EditorGUILayout.Space();
        }

        void DrawAdjustSection()
        {
            _adjustFold = EditorGUILayout.BeginFoldoutHeaderGroup(_adjustFold, "Adjust Settings");
            if (_adjustFold)
            {
                bool adjMissing = _missing.Contains(SdkTarget.Adjust);
                if (adjMissing) EditorGUILayout.HelpBox("AdjustInit.prefab not found — these fields are disabled.", MessageType.Warning);
                using (new EditorGUI.DisabledScope(adjMissing))
                {
                    _settings.AdjustUserId = (DBString)EditorGUILayout.ObjectField(
                        "User Id", _settings.AdjustUserId, typeof(DBString), false);
                    _settings.AdjustCampaignName = (DBString)EditorGUILayout.ObjectField(
                        "Campaign Name", _settings.AdjustCampaignName, typeof(DBString), false);
                    _settings.AdjustLevel = (DBInt)EditorGUILayout.ObjectField(
                        "Level", _settings.AdjustLevel, typeof(DBInt), false);
                    _settings.AdjustAndroidAppKey = EditorGUILayout.TextField("Android App Key", _settings.AdjustAndroidAppKey);
                    _settings.AdjustIosAppKey     = EditorGUILayout.TextField("iOS App Key", _settings.AdjustIosAppKey);
                    _settings.AdjustEnvironment   = (AdjustEnvironment)EditorGUILayout.EnumPopup("Environment", _settings.AdjustEnvironment);
                    _settings.AdjustLogLevel      = (AdjustLogLevel)EditorGUILayout.EnumPopup("Log Level", _settings.AdjustLogLevel);
                }
                // Shared variables also editable here — same backing value as the SdksInit block.
                DrawSharedVariables(adjMissing);
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
            EditorGUILayout.Space();
        }

        void ApplyClicked()
        {
            SdkSettingsRepository.Apply(_settings, out var applyWarnings);
            _lastApplySummary = applyWarnings.Count == 0
                ? "Applied all SDK settings successfully."
                : "Applied with skips:\n - " + string.Join("\n - ", applyWarnings);
            Reload();
        }
    }
}
```

- [ ] **Step 2: Verify Unity recompiles clean**

Focus the Unity Editor. The Console must show **zero compile errors** across all three files now.

- [ ] **Step 3: Commit**

```bash
git add Assets/Features/SdkSettingsTool/Editor/SdkSettingsWindow.cs
git commit -m "feat(sdk-settings): shared-var fields in both sections, Firebase from SdksInit, new Adjust fields"
```

---

### Task 4: End-to-end editor verification + graph update

**Files:** none (verification + tooling).

- [ ] **Step 1: Open the window and confirm population**

Open **Tools ▸ Sdks Settings**. Expected:
- All sections populate with no spurious warnings (given the current prefabs exist).
- Firebase section shows `Firebase Remote Data` / `Is Firebase Initialised` read from `SdksInit.prefab`, plus the disabled `FirebaseInit Ref Assigned` toggle reflecting the prefab's wiring.
- The two shared fields appear both in the "SdksInit prefab" block and in the Adjust section.

- [ ] **Step 2: Confirm shared-field binding + round-trip**

Assign a `Bool` asset to `Can Show Event Logs` and a `DBBool` to `User Already Exist` in the SdksInit block; confirm the Adjust section's copies update to the same references live. Click **Apply**.

Verify both prefabs got the same references and `SdksInit.prefab` was saved once:

Run:
```bash
cd /Users/saqlainnawaz/Desktop/ProtoStarterTemplate-main
grep -nE "CanShowEventLogs|UserAlreadyExist" Assets/SdksInitialization/Resources/SdksInit.prefab Assets/SdksInitialization/Resources/AdjustInit.prefab
```
Expected: matching non-zero `fileID` guids for `CanShowEventLogs` and `UserAlreadyExist` in both prefabs (no longer `{fileID: 0}`).

- [ ] **Step 3: Confirm new Adjust fields persist**

Assign `Campaign Name` (`DBString`) and `Level` (`DBInt`) in the Adjust section, **Apply**, then **Reload**. Expected: the values remain populated after Reload (proving write + read-back both work).

- [ ] **Step 4: Confirm missing-target resilience (optional but recommended)**

Temporarily rename `AdjustInit.prefab`, click **Reload**. Expected: the Adjust section disables with a warning HelpBox and no exception in the Console. Restore the name afterward.

- [ ] **Step 5: Update the knowledge graph**

Run:
```bash
cd /Users/saqlainnawaz/Desktop/ProtoStarterTemplate-main
graphify update .
```
Expected: completes without error (AST-only, no API cost).

- [ ] **Step 6: Commit any remaining changes**

```bash
cd /Users/saqlainnawaz/Desktop/ProtoStarterTemplate-main
git add -A
git commit -m "chore(sdk-settings): verify tool round-trip + refresh graph" || echo "nothing to commit"
```

---

## Self-Review

**Spec coverage:**
- FirebaseInit-as-component (read + write from SdksInit prefab) → Tasks 2 (Load/Apply via `GetComponent<FirebaseInit>()` on root), 3 (Firebase section sourced from SdksInit). ✓
- `SdkTarget.Firebase` removed, folded into SdksInit check → Tasks 1 (enum), 2 (both component-missing paths add `SdkTarget.SdksInit`). ✓
- Shared vars single-assign, force-write both, canonical read + divergence warning → Tasks 1 (`Shared*` fields), 2 (read canonical + warn, write both), 3 (`DrawSharedVariables` in both sections). ✓
- Private `[SerializeField]` fields via `SerializedObject`/`objectReferenceValue`, no package changes → Task 2 (`ReadObjectRef`/`WriteObjectRef`). ✓
- Single load/save per prefab → Task 2 (`ApplyToPrefabRoot` mutates root once). ✓
- New Adjust fields `CampaignName`, `Level` (+ existing `UserID`), removed standalone `CanShowEventLogs` → Tasks 1, 2, 3. ✓
- FirebaseInit ref: read-only assigned indicator, never written → Tasks 1 (`SdksInitFirebaseRefAssigned`), 2 (read only), 3 (disabled toggle + info HelpBox). ✓
- Menu stays `Tools/Sdks Settings` → Task 3. ✓
- Spec Testing scenarios 1–4 → Task 4 steps 1–4. ✓

**Placeholder scan:** No TBD/TODO; every code step shows complete file contents; commands have expected output. ✓

**Type consistency:** Field names/types identical across tasks — `SharedCanShowEventLogs` (`Bool`), `SharedUserAlreadyExist` (`DBBool`), `AdjustCampaignName` (`DBString`), `AdjustLevel` (`DBInt`), `SdksInitFirebaseRefAssigned` (`bool`); repo signatures `Load(out List<string>, out HashSet<SdkTarget>)` / `Apply(SdkSettings, out List<string>)` match window calls; serialized property names (`CanShowEventLogs`, `UserAlreadyExist`, `FirebaseInit`) match the prefab YAML. ✓
