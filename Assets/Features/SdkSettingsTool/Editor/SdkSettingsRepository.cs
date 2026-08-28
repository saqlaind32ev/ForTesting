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
