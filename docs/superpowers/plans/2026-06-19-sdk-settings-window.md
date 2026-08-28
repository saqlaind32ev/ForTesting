# SDK Settings Window Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** A single Unity Editor window (menu `Mindstorm/SDKs Initialization/SDK Settings`) that loads every scattered SDK setting into one dashboard, lets the developer edit them, and on **Apply** writes each value back to its home asset/prefab and saves.

**Architecture:** Three files in `Assets/Features/SdkSettingsTool/Editor/`, split by responsibility — `SdkSettings` (plain data holder), `SdkSettingsRepository` (all asset I/O via `SerializedObject` for ScriptableObjects and `PrefabUtility.LoadPrefabContents`/`SaveAsPrefabAsset` for prefabs), and `SdkSettingsWindow` (`EditorWindow` UI only). Round-trip: load on open, edit, write all on Apply.

**Tech Stack:** Unity 2022.3.62f2 editor scripting (`UnityEditor`), C#. No external libraries.

## Global Constraints

- **Editor-only:** all files live under an `Editor/` folder so they compile into `Assembly-CSharp-Editor` and are stripped from builds. No runtime code changes.
- **No `.asmdef`:** do NOT add an assembly definition. `Assembly-CSharp-Editor` already references `Assembly-CSharp` (for `MaxAdsConfig`) and the auto-referenced Mindstorm/Adjust packages.
- **Namespace:** all three files use `namespace SdkSettingsTool`.
- **No automated test harness exists** in this project (no Unity Test Framework, no CLI build/test loop). Per the spec, the verification gate for every task is: (a) Unity recompiles with **zero** console errors, and (b) the stated manual in-editor check passes. This replaces the normal TDD red/green loop — there is no way to write a runnable failing test here.
- **Commit metas:** Unity generates `.meta` files on import. Always `git add Assets/Features/SdkSettingsTool` (the whole folder) so `.cs` and `.meta` commit together.
- **Exact source field names** (used verbatim by `SerializedObject.FindProperty` and direct field access):
  - `MaxAdsConfig` (private): `AndroidRewardedAdId`, `AndroidInterAdId`, `AndroidAppOpenAdId`, `AndroidBannerAdId`, `IOSRewardedAdId`, `IOSInterAdId`, `IOSAppOpenAdId`, `IOSBannerAdId`
  - `AppLovinSettings`: `sdkKey`
  - `FacebookSettings`: `selectedAppIndex`, `appLabels`, `appIds`, `clientTokens` (parallel arrays)
  - `SdksInit` (public): `EnableVerboseLogging`, `DisableAllLogs`, `TimeOutSeconds`
  - `FirebaseInit` (public): `FirebaseRemoteData`, `IsFirebaseInitialised`
  - `AdjustInit` (public): `UserID`, `CanShowEventLogs`, `AdjustAndroidAppKey`, `AdjustIosAppKey`, `AdjustEnvironment`, `AdjustLogLevel`
- **Prefab paths:** `Assets/SdksInitialization/Resources/{SdksInit,FirebaseInit,AdjustInit}.prefab`

---

### Task 1: `SdkSettings` data holder

**Files:**
- Create: `Assets/Features/SdkSettingsTool/Editor/SdkSettings.cs`

**Interfaces:**
- Consumes: package types `FirebaseRemoteData` (`Mindstorm.RemoteConfig`), `Bool`/`DBString` (`Mindstorm.Variables`), `AdjustEnvironment`/`AdjustLogLevel` (`AdjustSdk`).
- Produces: `SdkSettingsTool.SdkSettings` with the public fields below — every other file reads/writes these exact names.

- [ ] **Step 1: Create the data class**

```csharp
using AdjustSdk;
using Mindstorm.RemoteConfig;
using Mindstorm.Variables;

namespace SdkSettingsTool
{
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

        // --- Max: SdksInit prefab ---
        public bool EnableVerboseLogging;
        public bool DisableAllLogs;
        public float TimeOutSeconds;

        // --- Facebook: FacebookSettings (entry at selectedAppIndex) ---
        public string FacebookAppName;
        public string FacebookAppId;
        public string FacebookClientToken;

        // --- Firebase: FirebaseInit prefab ---
        public FirebaseRemoteData FirebaseRemoteData;
        public Bool IsFirebaseInitialised;

        // --- Adjust: AdjustInit prefab ---
        public DBString AdjustUserId;
        public Bool AdjustCanShowEventLogs;
        public string AdjustAndroidAppKey;
        public string AdjustIosAppKey;
        public AdjustEnvironment AdjustEnvironment;
        public AdjustLogLevel AdjustLogLevel;
    }
}
```

- [ ] **Step 2: Verify it compiles**

Switch to Unity, let it recompile. Expected: **no errors** in the Console. (If `FirebaseRemoteData`/`Bool`/`AdjustEnvironment` fail to resolve, the package references are wrong — stop and fix before continuing.)

- [ ] **Step 3: Commit**

```bash
git add Assets/Features/SdkSettingsTool
git commit -m "feat(sdk-settings): add SdkSettings data holder"
```

---

### Task 2: `SdkSettingsRepository.Load` + locate helpers

**Files:**
- Create: `Assets/Features/SdkSettingsTool/Editor/SdkSettingsRepository.cs`

**Interfaces:**
- Consumes: `SdkSettingsTool.SdkSettings` (Task 1); package components `SdksInit`, `FirebaseInit`, `AdjustInit` (`Mindstorm.SdksInitialization`).
- Produces:
  - `static SdkSettings SdkSettingsRepository.Load(out List<string> warnings)` — reads every asset into a fresh `SdkSettings`; appends a human-readable string to `warnings` for any missing asset; never throws.
  - Private helpers `FindByType`, `ReadStringArrayElem`, `LoadComponent<T>` (Task 4 adds the write-side methods to this same class).

- [ ] **Step 1: Create the repository with Load + helpers**

```csharp
using System.Collections.Generic;
using Mindstorm.SdksInitialization;
using UnityEditor;
using UnityEngine;

namespace SdkSettingsTool
{
    /// <summary>All asset I/O for the SDK Settings window. ScriptableObjects are edited via
    /// SerializedObject (private/vendor fields); prefabs via LoadPrefabContents/SaveAsPrefabAsset.</summary>
    public static class SdkSettingsRepository
    {
        const string SdksInitPrefabPath = "Assets/SdksInitialization/Resources/SdksInit.prefab";
        const string FirebasePrefabPath = "Assets/SdksInitialization/Resources/FirebaseInit.prefab";
        const string AdjustPrefabPath   = "Assets/SdksInitialization/Resources/AdjustInit.prefab";
        const string AppLovinFallback   = "Assets/MaxSdk/Resources/AppLovinSettings.asset";
        const string FacebookFallback   = "Assets/FacebookSDK/SDK/Resources/FacebookSettings.asset";

        public static SdkSettings Load(out List<string> warnings)
        {
            warnings = new List<string>();
            var s = new SdkSettings();

            var maxCfg = FindByType("MaxAdsConfig", null);
            if (maxCfg == null) warnings.Add("MaxAdsConfig asset not found.");
            else
            {
                var so = new SerializedObject(maxCfg);
                s.AndroidRewardedAdId = so.FindProperty("AndroidRewardedAdId").stringValue;
                s.AndroidInterAdId    = so.FindProperty("AndroidInterAdId").stringValue;
                s.AndroidAppOpenAdId  = so.FindProperty("AndroidAppOpenAdId").stringValue;
                s.AndroidBannerAdId   = so.FindProperty("AndroidBannerAdId").stringValue;
                s.IOSRewardedAdId     = so.FindProperty("IOSRewardedAdId").stringValue;
                s.IOSInterAdId        = so.FindProperty("IOSInterAdId").stringValue;
                s.IOSAppOpenAdId      = so.FindProperty("IOSAppOpenAdId").stringValue;
                s.IOSBannerAdId       = so.FindProperty("IOSBannerAdId").stringValue;
            }

            var appLovin = FindByType("AppLovinSettings", AppLovinFallback);
            if (appLovin == null) warnings.Add("AppLovinSettings asset not found.");
            else s.AppLovinSdkKey = new SerializedObject(appLovin).FindProperty("sdkKey").stringValue;

            var fb = FindByType("FacebookSettings", FacebookFallback);
            if (fb == null) warnings.Add("FacebookSettings asset not found.");
            else
            {
                var so = new SerializedObject(fb);
                int idx = so.FindProperty("selectedAppIndex").intValue;
                s.FacebookAppName     = ReadStringArrayElem(so, "appLabels", idx);
                s.FacebookAppId       = ReadStringArrayElem(so, "appIds", idx);
                s.FacebookClientToken = ReadStringArrayElem(so, "clientTokens", idx);
            }

            var sdksInit = LoadComponent<SdksInit>(SdksInitPrefabPath, warnings);
            if (sdksInit != null)
            {
                s.EnableVerboseLogging = sdksInit.EnableVerboseLogging;
                s.DisableAllLogs       = sdksInit.DisableAllLogs;
                s.TimeOutSeconds       = sdksInit.TimeOutSeconds;
            }

            var fbInit = LoadComponent<FirebaseInit>(FirebasePrefabPath, warnings);
            if (fbInit != null)
            {
                s.FirebaseRemoteData    = fbInit.FirebaseRemoteData;
                s.IsFirebaseInitialised = fbInit.IsFirebaseInitialised;
            }

            var adjInit = LoadComponent<AdjustInit>(AdjustPrefabPath, warnings);
            if (adjInit != null)
            {
                s.AdjustUserId           = adjInit.UserID;
                s.AdjustCanShowEventLogs = adjInit.CanShowEventLogs;
                s.AdjustAndroidAppKey    = adjInit.AdjustAndroidAppKey;
                s.AdjustIosAppKey        = adjInit.AdjustIosAppKey;
                s.AdjustEnvironment      = adjInit.AdjustEnvironment;
                s.AdjustLogLevel         = adjInit.AdjustLogLevel;
            }

            return s;
        }

        // ---- helpers ----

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

        static T LoadComponent<T>(string path, List<string> warnings) where T : Component
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (go == null) { warnings.Add($"Prefab not found: {path}"); return null; }
            var c = go.GetComponent<T>();
            if (c == null) warnings.Add($"{typeof(T).Name} component missing on {path}");
            return c;
        }
    }
}
```

- [ ] **Step 2: Verify it compiles**

Switch to Unity, let it recompile. Expected: **no errors** in the Console. (Load is exercised by the window in Task 3; there is no standalone test harness.)

- [ ] **Step 3: Commit**

```bash
git add Assets/Features/SdkSettingsTool
git commit -m "feat(sdk-settings): add repository Load and locate helpers"
```

---

### Task 3: `SdkSettingsWindow` — menu, load, render all four sections

**Files:**
- Create: `Assets/Features/SdkSettingsTool/Editor/SdkSettingsWindow.cs`

**Interfaces:**
- Consumes: `SdkSettings` (Task 1), `SdkSettingsRepository.Load` (Task 2); types `FirebaseRemoteData`, `Bool`, `DBString`, `AdjustEnvironment`, `AdjustLogLevel`.
- Produces: `SdkSettingsWindow : EditorWindow` opened by `[MenuItem("Mindstorm/SDKs Initialization/SDK Settings")]`. Has a private `Reload()` (re-reads from disk) used here and again in Task 4. **No Apply button yet** — that arrives in Task 4.

- [ ] **Step 1: Create the window (read + render only)**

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
        Vector2 _scroll;
        bool _maxFold = true, _fbFold = true, _firebaseFold = true, _adjustFold = true;

        [MenuItem("Mindstorm/SDKs Initialization/SDK Settings")]
        static void Open()
        {
            var w = GetWindow<SdkSettingsWindow>("SDK Settings");
            w.minSize = new Vector2(440, 560);
            w.Reload();
        }

        void OnEnable()
        {
            if (_settings == null) Reload();
        }

        void Reload()
        {
            _settings = SdkSettingsRepository.Load(out _warnings);
            Repaint();
        }

        void OnGUI()
        {
            if (_settings == null) Reload();

            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            foreach (var w in _warnings)
                EditorGUILayout.HelpBox(w, MessageType.Warning);

            DrawMaxSection();
            DrawFacebookSection();
            DrawFirebaseSection();
            DrawAdjustSection();

            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space();
            if (GUILayout.Button("Reload", GUILayout.Height(26))) Reload();
        }

        void DrawMaxSection()
        {
            _maxFold = EditorGUILayout.BeginFoldoutHeaderGroup(_maxFold, "Max Settings");
            if (_maxFold)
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

                EditorGUILayout.Space();
                _settings.AppLovinSdkKey = EditorGUILayout.TextField("AppLovin SDK Key", _settings.AppLovinSdkKey);

                EditorGUILayout.Space();
                EditorGUILayout.LabelField("SdksInit prefab", EditorStyles.boldLabel);
                _settings.EnableVerboseLogging = EditorGUILayout.Toggle("Enable Verbose Logging", _settings.EnableVerboseLogging);
                _settings.DisableAllLogs       = EditorGUILayout.Toggle("Disable All Logs", _settings.DisableAllLogs);
                _settings.TimeOutSeconds       = EditorGUILayout.FloatField("Time Out Seconds", _settings.TimeOutSeconds);
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
            EditorGUILayout.Space();
        }

        void DrawFacebookSection()
        {
            _fbFold = EditorGUILayout.BeginFoldoutHeaderGroup(_fbFold, "Facebook Settings");
            if (_fbFold)
            {
                _settings.FacebookAppName     = EditorGUILayout.TextField("App Name", _settings.FacebookAppName);
                _settings.FacebookAppId       = EditorGUILayout.TextField("Facebook App Id", _settings.FacebookAppId);
                _settings.FacebookClientToken = EditorGUILayout.TextField("Client Token", _settings.FacebookClientToken);
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
            EditorGUILayout.Space();
        }

        void DrawFirebaseSection()
        {
            _firebaseFold = EditorGUILayout.BeginFoldoutHeaderGroup(_firebaseFold, "Firebase Settings");
            if (_firebaseFold)
            {
                _settings.FirebaseRemoteData = (FirebaseRemoteData)EditorGUILayout.ObjectField(
                    "Firebase Remote Data", _settings.FirebaseRemoteData, typeof(FirebaseRemoteData), false);
                _settings.IsFirebaseInitialised = (Bool)EditorGUILayout.ObjectField(
                    "Is Firebase Initialised", _settings.IsFirebaseInitialised, typeof(Bool), false);
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
            EditorGUILayout.Space();
        }

        void DrawAdjustSection()
        {
            _adjustFold = EditorGUILayout.BeginFoldoutHeaderGroup(_adjustFold, "Adjust Settings");
            if (_adjustFold)
            {
                _settings.AdjustUserId = (DBString)EditorGUILayout.ObjectField(
                    "User Id", _settings.AdjustUserId, typeof(DBString), false);
                _settings.AdjustCanShowEventLogs = (Bool)EditorGUILayout.ObjectField(
                    "Can Show Event Logs", _settings.AdjustCanShowEventLogs, typeof(Bool), false);
                _settings.AdjustAndroidAppKey = EditorGUILayout.TextField("Android App Key", _settings.AdjustAndroidAppKey);
                _settings.AdjustIosAppKey     = EditorGUILayout.TextField("iOS App Key", _settings.AdjustIosAppKey);
                _settings.AdjustEnvironment   = (AdjustEnvironment)EditorGUILayout.EnumPopup("Environment", _settings.AdjustEnvironment);
                _settings.AdjustLogLevel      = (AdjustLogLevel)EditorGUILayout.EnumPopup("Log Level", _settings.AdjustLogLevel);
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
            EditorGUILayout.Space();
        }
    }
}
```

- [ ] **Step 2: Verify it compiles and loads correctly**

Switch to Unity, let it recompile (expect **no console errors**). Then:
1. Open `Mindstorm > SDKs Initialization > SDK Settings`.
2. Confirm all four foldout sections render.
3. Cross-check loaded values against the inspectors: select `MaxAdsConfig.asset`, `AppLovinSettings.asset` (sdkKey), `FacebookSettings.asset` (App Name/Id/Client Token at index 0), and the three prefabs in `Assets/SdksInitialization/Resources/` — the window's fields must match each one.
4. Confirm the object-reference fields (Firebase Remote Data, Is Firebase Initialised, Adjust User Id, Can Show Event Logs) show the same assets the prefabs reference.

Expected: every field matches its source asset. (Editing here does nothing yet — Apply is Task 4.)

- [ ] **Step 3: Commit**

```bash
git add Assets/Features/SdkSettingsTool
git commit -m "feat(sdk-settings): add window with load and four editable sections"
```

---

### Task 4: `SdkSettingsRepository.Apply` + wire Apply button

**Files:**
- Modify: `Assets/Features/SdkSettingsTool/Editor/SdkSettingsRepository.cs` (add `Apply` + `WriteStringArrayElem` + `ApplyToPrefab`)
- Modify: `Assets/Features/SdkSettingsTool/Editor/SdkSettingsWindow.cs` (add Apply button + `ApplyClicked` + summary)

**Interfaces:**
- Consumes: everything from Tasks 1–3.
- Produces: `static void SdkSettingsRepository.Apply(SdkSettings s, out List<string> warnings)` — writes every present target back and calls `AssetDatabase.SaveAssets()`/`Refresh()`; warns (does not throw) for missing targets.

- [ ] **Step 1: Add the write-side methods to the repository**

Insert these three methods inside the `SdkSettingsRepository` class (e.g. directly after `Load`):

```csharp
        public static void Apply(SdkSettings s, out List<string> warnings)
        {
            warnings = new List<string>();

            var maxCfg = FindByType("MaxAdsConfig", null);
            if (maxCfg == null) warnings.Add("MaxAdsConfig asset not found — skipped.");
            else
            {
                var so = new SerializedObject(maxCfg);
                so.FindProperty("AndroidRewardedAdId").stringValue = s.AndroidRewardedAdId;
                so.FindProperty("AndroidInterAdId").stringValue    = s.AndroidInterAdId;
                so.FindProperty("AndroidAppOpenAdId").stringValue  = s.AndroidAppOpenAdId;
                so.FindProperty("AndroidBannerAdId").stringValue   = s.AndroidBannerAdId;
                so.FindProperty("IOSRewardedAdId").stringValue     = s.IOSRewardedAdId;
                so.FindProperty("IOSInterAdId").stringValue        = s.IOSInterAdId;
                so.FindProperty("IOSAppOpenAdId").stringValue      = s.IOSAppOpenAdId;
                so.FindProperty("IOSBannerAdId").stringValue       = s.IOSBannerAdId;
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(maxCfg);
            }

            var appLovin = FindByType("AppLovinSettings", AppLovinFallback);
            if (appLovin == null) warnings.Add("AppLovinSettings asset not found — skipped.");
            else
            {
                var so = new SerializedObject(appLovin);
                so.FindProperty("sdkKey").stringValue = s.AppLovinSdkKey;
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(appLovin);
            }

            var fb = FindByType("FacebookSettings", FacebookFallback);
            if (fb == null) warnings.Add("FacebookSettings asset not found — skipped.");
            else
            {
                var so = new SerializedObject(fb);
                int idx = so.FindProperty("selectedAppIndex").intValue;
                WriteStringArrayElem(so, "appLabels", idx, s.FacebookAppName);
                WriteStringArrayElem(so, "appIds", idx, s.FacebookAppId);
                WriteStringArrayElem(so, "clientTokens", idx, s.FacebookClientToken);
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(fb);
            }

            ApplyToPrefab<SdksInit>(SdksInitPrefabPath, warnings, c =>
            {
                c.EnableVerboseLogging = s.EnableVerboseLogging;
                c.DisableAllLogs       = s.DisableAllLogs;
                c.TimeOutSeconds       = s.TimeOutSeconds;
            });
            ApplyToPrefab<FirebaseInit>(FirebasePrefabPath, warnings, c =>
            {
                c.FirebaseRemoteData    = s.FirebaseRemoteData;
                c.IsFirebaseInitialised = s.IsFirebaseInitialised;
            });
            ApplyToPrefab<AdjustInit>(AdjustPrefabPath, warnings, c =>
            {
                c.UserID              = s.AdjustUserId;
                c.CanShowEventLogs    = s.AdjustCanShowEventLogs;
                c.AdjustAndroidAppKey = s.AdjustAndroidAppKey;
                c.AdjustIosAppKey     = s.AdjustIosAppKey;
                c.AdjustEnvironment   = s.AdjustEnvironment;
                c.AdjustLogLevel      = s.AdjustLogLevel;
            });

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        static void WriteStringArrayElem(SerializedObject so, string arrayName, int index, string value)
        {
            var arr = so.FindProperty(arrayName);
            if (arr == null || !arr.isArray || index < 0) return;
            while (arr.arraySize <= index) arr.InsertArrayElementAtIndex(arr.arraySize);
            arr.GetArrayElementAtIndex(index).stringValue = value;
        }

        static void ApplyToPrefab<T>(string path, List<string> warnings, System.Action<T> mutate) where T : Component
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null)
            {
                warnings.Add($"Prefab not found: {path} — skipped.");
                return;
            }

            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var c = root.GetComponent<T>();
                if (c == null)
                {
                    warnings.Add($"{typeof(T).Name} component missing on {path} — skipped.");
                    return;
                }
                mutate(c);
                EditorUtility.SetDirty(c);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
```

- [ ] **Step 2: Wire the Apply button into the window**

In `SdkSettingsWindow`, add a field for the summary and replace the footer button block. First add this field next to the other private fields:

```csharp
        string _lastApplySummary;
```

Then replace the footer in `OnGUI` — change this:

```csharp
            EditorGUILayout.Space();
            if (GUILayout.Button("Reload", GUILayout.Height(26))) Reload();
```

to this:

```csharp
            EditorGUILayout.Space();
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Apply", GUILayout.Height(28))) ApplyClicked();
                if (GUILayout.Button("Reload", GUILayout.Height(28))) { _lastApplySummary = null; Reload(); }
            }
            if (!string.IsNullOrEmpty(_lastApplySummary))
                EditorGUILayout.HelpBox(_lastApplySummary, MessageType.Info);
```

Then add the handler method to the class:

```csharp
        void ApplyClicked()
        {
            SdkSettingsRepository.Apply(_settings, out var applyWarnings);
            _lastApplySummary = applyWarnings.Count == 0
                ? "Applied all SDK settings successfully."
                : "Applied with skips:\n - " + string.Join("\n - ", applyWarnings);
            Reload();
        }
```

- [ ] **Step 3: Verify the round-trip persists**

Switch to Unity (expect **no console errors**). Then:
1. Open the window. Change one field in **each** section (e.g. Android Rewarded Ad Id, AppLovin SDK Key, Time Out Seconds, Facebook Client Token, swap the Firebase Remote Data object, change Adjust Environment).
2. Click **Apply**. Expect the green "Applied all SDK settings successfully." info box.
3. Select each source asset/prefab in the Project window and confirm the new values are present in their inspectors.
4. Run `git status` / `git diff` — confirm `MaxAdsConfig.asset`, `AppLovinSettings.asset`, `FacebookSettings.asset`, and the three `.prefab` files show the expected changes on disk.
5. Edit a field again **without** applying, then click **Reload** — confirm the field reverts to the on-disk value.
6. Robustness: temporarily rename `FirebaseInit.prefab` (e.g. to `FirebaseInit.prefab.bak`), reopen the window — confirm a warning HelpBox appears for it and **Apply still writes the other targets** with a "skipped" line for Firebase. Restore the file afterward.

Expected: all values persist; Reload reverts unsaved edits; a missing prefab degrades to a warning, never an exception.

- [ ] **Step 4: Commit**

```bash
git add Assets/Features/SdkSettingsTool
git commit -m "feat(sdk-settings): apply edits back to assets and prefabs"
```

---

## Self-Review

**1. Spec coverage**
- Max section — MaxAdsConfig 8 IDs + AppLovin sdkKey + SdksInit prefab fields → Tasks 2/3/4. ✓
- Facebook section — App Name/App Id/Client Token at `selectedAppIndex` → Tasks 2/3/4. ✓
- Firebase section — `FirebaseInit` public fields → Tasks 2/3/4. ✓
- Adjust section — `AdjustInit` public fields → Tasks 2/3/4. ✓
- Round-trip load + write-all on Apply → Load (T2), render (T3), Apply (T4). ✓
- Placement `Assets/Features/SdkSettingsTool/Editor/`, menu path, 3-file split → all tasks. ✓
- SerializedObject for SOs, LoadPrefabContents/SaveAsPrefabAsset for prefabs, try/finally → T2/T4. ✓
- Missing-asset warnings, no exceptions, Facebook array growth → T2 (`FindByType`/`LoadComponent`), T4 (`WriteStringArrayElem`/`ApplyToPrefab`). ✓
- Manual verification checklist → T3 step 2, T4 step 3. ✓
- No gaps found.

**2. Placeholder scan:** No TBD/TODO/"handle edge cases"/"similar to Task N". Every code step shows full code. ✓

**3. Type consistency:** `SdkSettings` field names are identical across data class (T1), `Load` reads (T2), window draws (T3), and `Apply` writes (T4). `Reload()`, `ApplyClicked()`, `_lastApplySummary`, `FindByType`, `WriteStringArrayElem`, `ApplyToPrefab` referenced consistently. Source asset field-name strings match the Global Constraints list verbatim. ✓
