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

        [MenuItem("Mindstorm/SDKs Initialization/SDKs Settings")]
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
